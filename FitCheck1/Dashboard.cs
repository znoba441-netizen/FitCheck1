using Guna.UI2.WinForms;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.IO;

namespace FitCheck1
{
    // Main page after login. It shows the number of clothing items and outfits,
    // the 3 most recent outfits, and the navigation menu.
    public partial class Dashboard : Form
    {
        // ---------- Attributes ----------
        private int userID;     // the logged-in user

        public Dashboard(int userID)
        {
            InitializeComponent();
            this.userID = userID;

            LoadWardrobeCount();
            LoadOutfitsCount();
            LoadRecentOutfits();
            PanelNotifications.Visible = false;
        }

        // Reads the 3 most recent outfits of the user from the database
        private DataTable GetRecentOutfits()
        {
            DataTable dt = new DataTable();

            DatabaseConnection db = new DatabaseConnection();

            using (SqlConnection con = db.GetConnection())
            {
                string query = @"
            SELECT TOP 3 OutfitID, OutfitName, Occasion, Style
            FROM Outfits
            WHERE UserID = @UserID
            ORDER BY OutfitID DESC";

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

        // Returns the image paths of the first 5 items of an outfit (in saved order)
        private List<string> GetOutfitImages(int outfitID)
        {
            List<string> imagePaths = new List<string>();

            DatabaseConnection db = new DatabaseConnection();

            using (SqlConnection con = db.GetConnection())
            {
                string query = @"
            SELECT TOP 5 C.ImagePath
            FROM OutfitItems OI
            INNER JOIN ClothingItems C ON OI.ItemID = C.ItemID
            WHERE OI.OutfitID = @OutfitID
            ORDER BY OI.ItemPosition ASC";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@OutfitID", outfitID);

                    con.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            // Skip items that have no image
                            if (reader["ImagePath"] != DBNull.Value)
                            {
                                imagePaths.Add(reader["ImagePath"].ToString());
                            }
                        }
                    }
                }
            }

            return imagePaths;
        }

        // Builds one card for each recent outfit and shows them in the panel
        private void LoadRecentOutfits()
        {
            try
            {
                flowLayoutPanel1.Controls.Clear();

                flowLayoutPanel1.AutoScroll = true;
                flowLayoutPanel1.FlowDirection = FlowDirection.LeftToRight;
                flowLayoutPanel1.WrapContents = true;

                DataTable outfits = GetRecentOutfits();

                foreach (DataRow row in outfits.Rows)
                {
                    int outfitID = Convert.ToInt32(row["OutfitID"]);

                    List<string> images = GetOutfitImages(outfitID);

                    // Create the card using the design template (Paneloutfit)
                    Guna2Panel card = new Guna2Panel();

                    card.Size = Paneloutfit.Size;
                    card.BorderRadius = Paneloutfit.BorderRadius;
                    card.FillColor = Paneloutfit.FillColor;
                    card.BackColor = Paneloutfit.BackColor;

                    card.ShadowDecoration.Enabled = true;
                    card.ShadowDecoration.BorderRadius = 15;
                    card.ShadowDecoration.Depth = 10;

                    // Tag stores the outfit ID so the card can be identified later
                    card.Tag = outfitID;

                    AddOutfitCardContent(card, row, images);
                    AddOutfitButtons(card, outfitID);

                    flowLayoutPanel1.Controls.Add(card);
                }
            }
            catch (SqlException)
            {
                MessageBox.Show("Could not load your recent outfits. Please try again.");
            }
        }

        // Adds the outfit name, style, occasion and images to a card
        private void AddOutfitCardContent(
            Guna2Panel card,
            DataRow row,
            List<string> images)
        {
            Label nameLabel = new Label();

            nameLabel.Text = row["OutfitName"].ToString();
            nameLabel.Font = labeloutfitname.Font;
            nameLabel.ForeColor = labeloutfitname.ForeColor;
            nameLabel.BackColor = labeloutfitname.BackColor;
            nameLabel.Size = new Size(263, 36);
            nameLabel.Location = new Point(10, 317);
            nameLabel.TextAlign = ContentAlignment.MiddleCenter;
            nameLabel.AutoSize = false;
            nameLabel.AutoEllipsis = true;

            card.Controls.Add(nameLabel);

            Label styleLabel = new Label();

            styleLabel.Text = row["Style"].ToString();
            styleLabel.Font = labelstyle.Font;
            styleLabel.ForeColor = labelstyle.ForeColor;
            styleLabel.Location = labelstyle.Location;
            styleLabel.AutoSize = true;

            card.Controls.Add(styleLabel);

            Label occasionLabel = new Label();

            occasionLabel.Text = row["Occasion"].ToString();
            occasionLabel.Font = labeloccasion.Font;
            occasionLabel.ForeColor = labeloccasion.ForeColor;
            occasionLabel.Location = labeloccasion.Location;
            occasionLabel.AutoSize = true;

            card.Controls.Add(occasionLabel);

            // The template has 5 picture boxes
            Guna2PictureBox[] pictureBoxes =
            {
                picbox1, picbox2, picbox3, picbox4, picbox5
            };

            for (int i = 0; i < images.Count && i < 5; i++)
            {
                // Skip empty paths and files that no longer exist
                if (!string.IsNullOrWhiteSpace(images[i]) &&
                    File.Exists(images[i]))
                {
                    try
                    {
                        Guna2PictureBox picture = new Guna2PictureBox();

                        picture.Size = pictureBoxes[i].Size;
                        picture.Location = pictureBoxes[i].Location;
                        picture.SizeMode = pictureBoxes[i].SizeMode;
                        picture.BorderRadius = pictureBoxes[i].BorderRadius;
                        picture.BackColor = Color.Transparent;

                        // Copy into a Bitmap so the image file is not locked
                        using (Image img = Image.FromFile(images[i]))
                        {
                            picture.Image = new Bitmap(img);
                        }

                        card.Controls.Add(picture);
                    }
                    catch (OutOfMemoryException)
                    {
                        // The file is not a valid image: skip it
                        continue;
                    }
                }
            }
        }

        // Creates the View and Delete buttons of a card.
        // Each button copies the look of the template button and stores the outfit ID in Tag.
        private void AddOutfitButtons(Guna2Panel card, int outfitID)
        {
            Guna2Button viewButton = new Guna2Button();

            viewButton.Text = btnview.Text;
            viewButton.Font = btnview.Font;
            viewButton.ForeColor = btnview.ForeColor;
            viewButton.FillColor = btnview.FillColor;
            viewButton.BorderRadius = btnview.BorderRadius;
            viewButton.Size = btnview.Size;
            viewButton.Location = btnview.Location;
            viewButton.Tag = outfitID;
            viewButton.Click += ViewOutfitButton_Click;

            Guna2Button deleteButton = new Guna2Button();

            deleteButton.Text = btndelete.Text;
            deleteButton.Image = btndelete.Image;
            deleteButton.FillColor = btndelete.FillColor;
            deleteButton.BorderRadius = btndelete.BorderRadius;
            deleteButton.Size = btndelete.Size;
            deleteButton.Location = btndelete.Location;
            deleteButton.Tag = outfitID;
            deleteButton.Click += DeleteOutfitButton_Click;

            card.Controls.Add(viewButton);
            card.Controls.Add(deleteButton);
        }

        // Opens the View form for the selected outfit, then refreshes the cards
        private void ViewOutfitButton_Click(object sender, EventArgs e)
        {
            try
            {
                Guna2Button button = (Guna2Button)sender;

                int outfitID = Convert.ToInt32(button.Tag);

                ViewOutfit viewOutfit = new ViewOutfit(outfitID, userID);

                viewOutfit.ShowDialog();

                // The outfit may have been edited, so reload the cards
                LoadRecentOutfits();
            }
            catch (Exception)
            {
                MessageBox.Show("Could not open the outfit. Please try again.");
            }
        }

        // Asks for confirmation, deletes the outfit (through the Outfit class)
        // and refreshes the cards and the outfits count.
        private void DeleteOutfitButton_Click(object sender, EventArgs e)
        {
            Guna2Button button = (Guna2Button)sender;

            int outfitID = Convert.ToInt32(button.Tag);

            ConfirmMessageForm confirm = new ConfirmMessageForm(
                "Delete Outfit",
                "Are you sure you want to delete this outfit?"
            );

            // Do nothing if the user did not confirm
            if (confirm.ShowDialog() != DialogResult.Yes)
                return;

            try
            {
                // The Outfit class deletes the items and the outfit in one transaction
                Outfit outfit = new Outfit();
                outfit.OutfitID = outfitID;
                outfit.UserID = userID;
                outfit.RemoveOutfit();
            }
            catch (InvalidOperationException)
            {
                // Thrown by Outfit.RemoveOutfit() when the database fails
                MessageBox.Show("Unable to delete outfit.");
                return;
            }

            MessageForm success = new MessageForm(
                "Outfit Deleted Successfully!!",
                "Your outfit has been removed from your saved outfits."
            );

            success.ShowDialog();

            // Refresh the cards and the total number of outfits
            LoadRecentOutfits();
            LoadOutfitsCount();
        }

        // Designer handlers (not used) - kept so the designer does not break
        private void label8_Click(object sender, EventArgs e)
        {
        }

        private void guna2CircleButton3_Click(object sender, EventArgs e)
        {
        }

        private void label13_Click(object sender, EventArgs e)
        {
        }

        private void guna2PictureBox6_Click(object sender, EventArgs e)
        {
        }

        // ---------- Navigation buttons ----------

        private void btnwardrobe_Click(object sender, EventArgs e)
        {
            Wardrobe wardrobe = new Wardrobe(userID);
            wardrobe.Show();
            this.Hide();
        }

        private void btndashboard_Click(object sender, EventArgs e)
        {
            Dashboard dashboard = new Dashboard(userID);
            dashboard.Show();
            this.Hide();
        }

        private void btnprofile_Click(object sender, EventArgs e)
        {
            Profile profile = new Profile(userID);
            profile.Show();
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

        private void btnsaved_outfit_Click(object sender, EventArgs e)
        {
            SavedOutfits saved_outfit = new SavedOutfits(userID);
            saved_outfit.Show();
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

        // "Create new outfit" button: opens the Outfit Builder
        private void btncnewout_Click(object sender, EventArgs e)
        {
            Outfit_Builder outfit_builder = new Outfit_Builder(userID);
            outfit_builder.Show();
            this.Hide();
        }

        // Shows the total number of clothing items of the user
        private void LoadWardrobeCount()
        {
            try
            {
                DatabaseConnection db = new DatabaseConnection();

                using (SqlConnection connection = db.GetConnection())
                {
                    connection.Open();

                    string query = "SELECT COUNT(*) FROM ClothingItems WHERE UserID = @UserID";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@UserID", userID);

                        // COUNT(*) returns one number
                        int total = Convert.ToInt32(command.ExecuteScalar());

                        labltotal.Text = total.ToString();
                    }
                }
            }
            catch (SqlException)
            {
                MessageBox.Show("Unable to load wardrobe count.");
            }
        }

        // Shows the total number of outfits of the user
        private void LoadOutfitsCount()
        {
            try
            {
                DatabaseConnection db = new DatabaseConnection();

                using (SqlConnection connection = db.GetConnection())
                {
                    connection.Open();

                    string query = "SELECT COUNT(*) FROM Outfits WHERE UserID = @UserID";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@UserID", userID);

                        int total = Convert.ToInt32(command.ExecuteScalar());

                        labltotal2.Text = total.ToString();
                    }
                }
            }
            catch (SqlException)
            {
                MessageBox.Show("Unable to load outfits count.");
            }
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

        // Prepares the layout of the cards panel and loads the recent outfits
        private void Dashboard_Load(object sender, EventArgs e)
        {
            // Paneloutfit is only a design template for the cards, so it is hidden
            Paneloutfit.Visible = false;

            flowLayoutPanel1.AutoScroll = true;
            flowLayoutPanel1.FlowDirection = FlowDirection.LeftToRight;
            flowLayoutPanel1.WrapContents = true;
            flowLayoutPanel1.Visible = true;
            flowLayoutPanel1.BringToFront();

            LoadRecentOutfits();
        }

        // Opens the Settings window (as a dialog)
        private void btnLan_Click(object sender, EventArgs e)
        {
            Settings settings = new Settings(userID);
            settings.ShowDialog();
        }
    }
}