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
    // Form that shows only the outfits the user marked as favorite.
    // The heart button on each card removes the outfit from the favorites.
    public partial class FavoritOutfit : Form
    {
        // ---------- Attributes ----------
        private int userID;     // the logged-in user

        public FavoritOutfit(int userID)
        {
            InitializeComponent();

            this.userID = userID;

            PanelNotifications.Visible = false;
        }

        // Reads the favorite outfits of the user from the database (newest first)
        private DataTable GetFavoriteOutfits()
        {
            DataTable dt = new DataTable();

            DatabaseConnection db = new DatabaseConnection();

            using (SqlConnection con = db.GetConnection())
            {
                string query = @"
            SELECT OutfitID, OutfitName, IsFavorite,
                   Occasion, Style, Season
            FROM Outfits
            WHERE UserID = @UserID
            AND IsFavorite = 1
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

        // Returns the image paths of the items of an outfit (in saved order)
        private List<string> GetOutfitImages(int outfitID)
        {
            List<string> imagePaths = new List<string>();

            DatabaseConnection db = new DatabaseConnection();

            using (SqlConnection con = db.GetConnection())
            {
                string query = @"
            SELECT C.ImagePath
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
                                imagePaths.Add(
                                    reader["ImagePath"].ToString()
                                );
                            }
                        }
                    }
                }
            }

            return imagePaths;
        }

        // Builds one card for every favorite outfit and shows them in the panel
        private void LoadFavoriteOutfits()
        {
            try
            {
                flowLayoutPanel1.Controls.Clear();

                DataTable outfits = GetFavoriteOutfits();

                foreach (DataRow row in outfits.Rows)
                {
                    int outfitID = Convert.ToInt32(row["OutfitID"]);

                    List<string> images = GetOutfitImages(outfitID);

                    // Create the card using the design template (Paneloutfit)
                    Guna.UI2.WinForms.Guna2Panel card =
                        new Guna.UI2.WinForms.Guna2Panel();

                    card.Size = Paneloutfit.Size;

                    card.BorderRadius = Paneloutfit.BorderRadius;
                    card.FillColor = Paneloutfit.FillColor;
                    card.BackColor = Paneloutfit.BackColor;

                    card.ShadowDecoration.Enabled = true;
                    card.ShadowDecoration.BorderRadius = 15;
                    card.ShadowDecoration.Depth = 10;

                    // Tag stores the outfit ID so the card can be identified later
                    card.Tag = outfitID;

                    // Add the labels and images, then the favorite button
                    AddOutfitCardContent(card, row, images);
                    AddFavoriteButton(card, row);

                    flowLayoutPanel1.Controls.Add(card);
                }
            }
            catch (SqlException)
            {
                MessageBox.Show("Could not load your favorite outfits. Please try again.");
            }
        }

        // Adds the outfit name, style, occasion and images to a card
        private void AddOutfitCardContent(
            Guna.UI2.WinForms.Guna2Panel card,
            DataRow row,
            List<string> images)
        {
            // Outfit name
            Label nameLabel = new Label();
            nameLabel.Text = row["OutfitName"].ToString();
            nameLabel.Font = labeloutfitname.Font;
            nameLabel.ForeColor = labeloutfitname.ForeColor;
            nameLabel.BackColor = labeloutfitname.BackColor;
            nameLabel.Location = labeloutfitname.Location;
            nameLabel.Size = labeloutfitname.Size;
            nameLabel.TextAlign = labeloutfitname.TextAlign;
            nameLabel.AutoSize = labeloutfitname.AutoSize;

            card.Controls.Add(nameLabel);

            // Outfit style
            Label styleLabel = new Label();
            styleLabel.Text = row["Style"].ToString();
            styleLabel.Font = labelstyle.Font;
            styleLabel.ForeColor = labelstyle.ForeColor;
            styleLabel.Location = labelstyle.Location;
            styleLabel.AutoSize = true;
            card.Controls.Add(styleLabel);

            // Outfit occasion
            Label occasionLabel = new Label();
            occasionLabel.Text = row["Occasion"].ToString();
            occasionLabel.Font = labeloccasion.Font;
            occasionLabel.ForeColor = labeloccasion.ForeColor;
            occasionLabel.Location = labeloccasion.Location;
            occasionLabel.AutoSize = true;
            card.Controls.Add(occasionLabel);

            // The template has 5 picture boxes
            Guna.UI2.WinForms.Guna2PictureBox[] pictureBoxes =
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
                        Guna.UI2.WinForms.Guna2PictureBox picture =
                            new Guna.UI2.WinForms.Guna2PictureBox();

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

        // Adds the heart button to a card (all outfits here are favorites, so it is filled)
        private void AddFavoriteButton(
            Guna.UI2.WinForms.Guna2Panel card,
            DataRow row)
        {
            Guna.UI2.WinForms.Guna2Button favoriteButton =
                new Guna.UI2.WinForms.Guna2Button();

            favoriteButton.Size = btnfav.Size;
            favoriteButton.Location = btnfav.Location;
            favoriteButton.Font = btnfav.Font;
            favoriteButton.ForeColor = btnfav.ForeColor;
            favoriteButton.FillColor = Color.Transparent;
            favoriteButton.Text = "♥";

            // Tag stores the outfit ID so we know which outfit was clicked
            favoriteButton.Tag = Convert.ToInt32(row["OutfitID"]);

            favoriteButton.Click += FavoriteOutfitButton_Click;

            card.Controls.Add(favoriteButton);
        }

        // Removes the clicked outfit from the favorites and refreshes the list
        private void FavoriteOutfitButton_Click(object sender, EventArgs e)
        {
            Guna.UI2.WinForms.Guna2Button button =
                sender as Guna.UI2.WinForms.Guna2Button;

            if (button == null)
                return;

            int outfitID = Convert.ToInt32(button.Tag);

            try
            {
                // The database update is done by the Outfit class (false = not favorite)
                Outfit outfit = new Outfit();
                outfit.OutfitID = outfitID;
                outfit.UserID = userID;
                outfit.AddToFavorites(false);
            }
            catch (InvalidOperationException)
            {
                // Thrown by Outfit.AddToFavorites() when the database fails
                MessageBox.Show("Could not update the favorite status. Please try again.");
                return;
            }

            MessageForm msg = new MessageForm(
                "Removed from Favorites",
                "This outfit has been removed from your favorites");

            msg.ShowDialog();

            // Refresh the cards (the removed outfit disappears)
            LoadFavoriteOutfits();
        }

        // Prepares the layout of the cards panel and loads the favorite outfits
        private void FavoritOutfit_Load_1(object sender, EventArgs e)
        {
            // Paneloutfit is only a design template for the cards, so it is hidden
            Paneloutfit.Visible = false;

            flowLayoutPanel1.AutoScroll = true;
            flowLayoutPanel1.FlowDirection = FlowDirection.LeftToRight;
            flowLayoutPanel1.WrapContents = true;

            flowLayoutPanel1.Visible = true;
            flowLayoutPanel1.BringToFront();

            LoadFavoriteOutfits();
        }

        // ---------- Navigation buttons ----------

        private void btndashboard_Click(object sender, EventArgs e)
        {
            Dashboard dashboard = new Dashboard(userID);
            dashboard.Show();
            this.Hide();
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

        private void btnprofile_Click(object sender, EventArgs e)
        {
            Profile profile = new Profile(userID);
            profile.Show();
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

        // Opens the Settings window (as a dialog)
        private void btnLan_Click(object sender, EventArgs e)
        {
            Settings settings = new Settings(userID);
            settings.ShowDialog();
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
    }
}