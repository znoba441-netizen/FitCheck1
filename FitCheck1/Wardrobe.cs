using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace FitCheck1
{
    // Wardrobe page: shows the user's clothing items as cards, with search
    // and a button to add a new item.
    public partial class Wardrobe : Form
    {
        // ---------- Attributes ----------
        private int userID;    // the logged-in user

        public Wardrobe(int userID)
        {
            InitializeComponent();
            this.userID = userID;

            LoadClothingItems();
            PanelNotifications.Visible = false;
        }

        // Reads all clothing items of the user from the database
        private DataTable GetClothingItems()
        {
            DataTable dt = new DataTable();

            DatabaseConnection db = new DatabaseConnection();

            using (SqlConnection con = db.GetConnection())
            {
                string query = @"SELECT ItemID, Category, ItemName, style,
                                Color, ImagePath
                         FROM ClothingItems
                         WHERE UserID = @UserID";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@UserID", userID);

                    // The adapter opens and closes the connection by itself
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        adapter.Fill(dt);
                    }
                }
            }

            return dt;
        }

        // Shows one card for every clothing item.
        // If searchText is not empty, only the matching items are shown.
        private void LoadClothingItems(string searchText = "")
        {
            try
            {
                DataTable dt = GetClothingItems();

                // Filter clothing items based on the search text (done by the ClothingItem class)
                dt = ClothingItem.SearchItem(dt, searchText);

                flowLayoutPanel1.Controls.Clear();

                // Show the no matching clothing panel when no items are found
                panelsearch.Visible = dt.Rows.Count == 0;

                foreach (DataRow row in dt.Rows)
                {
                    ClothingCard card = new ClothingCard(userID);

                    card.SetClothingData(
                        Convert.ToInt32(row["ItemID"]),
                        row["ItemName"].ToString(),
                        row["Color"].ToString(),
                        row["Category"].ToString(),
                        row["style"].ToString(),
                        row["ImagePath"].ToString()
                    );

                    // When a card is deleted or edited, refresh the list
                    card.ItemDeleted += RefreshClothingItems;
                    card.ItemUpdated += RefreshClothingItems;

                    flowLayoutPanel1.Controls.Add(card);
                }
            }
            catch (SqlException)
            {
                MessageBox.Show("Could not load your wardrobe. Please try again.");
            }
        }

        // Reloads the cards and keeps the current search text
        private void RefreshClothingItems()
        {
            LoadClothingItems(textboxsearch.Text);
        }

        // Designer handlers (not used) - kept so the designer does not break
        private void Wardrobe_Load(object sender, EventArgs e)
        {
        }

        private void guna2TextBox1_TextChanged(object sender, EventArgs e)
        {
        }

        private void guna2TextBox1_Click(object sender, EventArgs e)
        {
        }

        private void guna2TextBox1_Enter(object sender, EventArgs e)
        {
        }

        private void guna2TextBox1_Leave(object sender, EventArgs e)
        {
        }

        private void button8_Click(object sender, EventArgs e)
        {
        }

        // ---------- Navigation buttons ----------

        private void btndashboard_Click_1(object sender, EventArgs e)
        {
            Dashboard dashboard = new Dashboard(userID);
            dashboard.Show();
            this.Hide();
        }

        private void btnsaved_outfit_Click(object sender, EventArgs e)
        {

        }

        private void btnwardrobe_Click(object sender, EventArgs e)
        {
            Wardrobe wardrobe = new Wardrobe(userID);
            wardrobe.Show();
            this.Hide();
        }

        private void btnoutfit_builder_Click(object sender, EventArgs e)
        {
            Outfit_Builder outfit_builder = new Outfit_Builder(userID);
            outfit_builder.Show();
            this.Hide();
        }

        private void btnfitcheck_analysis_Click(object sender, EventArgs e)
        {
            // 0 means no outfit is selected yet
            FitCheckAnalysis fitcheck_analysis =
                new FitCheckAnalysis(0, userID);

            fitcheck_analysis.Show();

            this.Hide();
        }

        private void btnfavorite_outfit_Click(object sender, EventArgs e)
        {
            FavoritOutfit favorit_outfit = new FavoritOutfit(userID);
            favorit_outfit.Show();
            this.Hide();
        }

        private void btnsettings_Click(object sender, EventArgs e)
        {
            Settings settings = new Settings(userID);
            settings.Show();
            this.Hide();
        }

        // Asks the user to confirm, then logs out and returns to the Login form
        private void btnlogout_Click(object sender, EventArgs e)
        {
            ConfirmMessageForm msg = new ConfirmMessageForm(
                "Logout",
                "Are you sure you want to log out of your account?"
            );

            msg.ShowDialog();

            if (msg.DialogResult == DialogResult.Yes)
            {
                Login login = new Login();
                login.Show();
                this.Close();
            }
        }

        // Designer handlers (not used) - kept so the designer does not break
        private void Wardrobe_Click(object sender, EventArgs e)
        {
        }

        // Opens the Add Item window, then refreshes the list
        private void btnadd_Click(object sender, EventArgs e)
        {
            try
            {
                AddItem addItem = new AddItem(userID);
                addItem.ShowDialog();

                // Refresh clothing items after adding a new item
                LoadClothingItems();
            }
            catch (Exception)
            {
                MessageBox.Show("Could not open the add item page. Please try again.");
            }
        }

        // Designer handlers (not used) - kept so the designer does not break
        private void pneal2category_Paint(object sender, PaintEventArgs e)
        {
        }

        private void CircleButtondelet_Click(object sender, EventArgs e)
        {
        }

        // Search button: shows only the items that match the search text
        private void btnsearch_Click(object sender, EventArgs e)
        {
            LoadClothingItems(textboxsearch.Text.Trim());
        }

        // Opens the Settings window (as a dialog)
        private void btnLan_Click(object sender, EventArgs e)
        {
            Settings settings = new Settings(userID);
            settings.ShowDialog();
        }

        // Loads the user's notifications (newest first) into the notifications panel
        private void LoadNotifications()
        {
            try
            {
                flowNotifications.Controls.Clear();

                DatabaseConnection db = new DatabaseConnection();

                using (SqlConnection con = db.GetConnection())
                {
                    string query = @"
            SELECT Title, Message, CreatedAt
            FROM Notifications
            WHERE UserID = @UserID
            ORDER BY CreatedAt DESC";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@UserID", userID);

                        con.Open();

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            bool hasNotifications = false;

                            while (reader.Read())
                            {
                                hasNotifications = true;

                                // Notification panel
                                Panel itemPanel = new Panel();

                                itemPanel.Width = flowNotifications.ClientSize.Width - 25;
                                itemPanel.Height = 100;
                                itemPanel.Margin = new Padding(5);
                                itemPanel.BackColor = Color.FromArgb(189, 146, 146);

                                // Title
                                Label titleLabel = new Label();

                                titleLabel.Text = reader["Title"].ToString();
                                titleLabel.Location = new Point(10, 8);
                                titleLabel.AutoSize = true;
                                titleLabel.Font = new Font("Georgia", 10, FontStyle.Bold);
                                titleLabel.ForeColor = Color.FromArgb(85, 30, 48);

                                // Message
                                Label messageLabel = new Label();

                                messageLabel.Text = reader["Message"].ToString();
                                messageLabel.Location = new Point(10, 35);
                                messageLabel.Size = new Size(itemPanel.Width - 20, 35);
                                messageLabel.Font = new Font("Georgia", 9);
                                messageLabel.ForeColor = Color.FromArgb(85, 30, 48);

                                // Time
                                Label timeLabel = new Label();

                                DateTime createdAt =
                                    Convert.ToDateTime(reader["CreatedAt"]);

                                timeLabel.Text = createdAt.ToString("dd MMM yyyy, hh:mm tt");
                                timeLabel.Location = new Point(10, 73);
                                timeLabel.AutoSize = true;
                                timeLabel.Font = new Font("Georgia", 8);
                                timeLabel.ForeColor = Color.White;

                                // Add labels to panel
                                itemPanel.Controls.Add(titleLabel);
                                itemPanel.Controls.Add(messageLabel);
                                itemPanel.Controls.Add(timeLabel);

                                // Add notification to FlowLayoutPanel
                                flowNotifications.Controls.Add(itemPanel);
                            }

                            // Show a message if the user has no notifications
                            if (!hasNotifications)
                            {
                                Label emptyLabel = new Label();

                                emptyLabel.Text = "No Notifications Available";
                                emptyLabel.AutoSize = true;
                                emptyLabel.Font = new Font("Georgia", 10, FontStyle.Bold);
                                emptyLabel.ForeColor = Color.FromArgb(85, 30, 48);
                                emptyLabel.Margin = new Padding(10);

                                flowNotifications.Controls.Add(emptyLabel);
                            }
                        }
                    }
                }
            }
            catch (SqlException)
            {
                MessageBox.Show("Could not load the notifications. Please try again.");
            }
        }

        // Shows or hides the notifications panel (bell button)
        private void btnBell_Click(object sender, EventArgs e)
        {
            try
            {
                // If the user turned notifications off, keep the panel hidden
                if (!NotificationManager.AreNotificationsEnabled(userID))
                {
                    PanelNotifications.Visible = false;
                    return;
                }

                PanelNotifications.Visible = !PanelNotifications.Visible;

                // Load the notifications only when the panel is opened
                if (PanelNotifications.Visible)
                {
                    LoadNotifications();
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Could not open the notifications. Please try again.");
            }
        }

        private void btnsaved_outfit_Click_1(object sender, EventArgs e)
        {
            SavedOutfits saved_outfit = new SavedOutfits(userID);
            saved_outfit.Show();
            this.Hide();

        }

        private void btnprofile_Click(object sender, EventArgs e)
        {
            Profile profile = new Profile(userID);
            profile.Show();
            this.Hide();
        }
    }
}