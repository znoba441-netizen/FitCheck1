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
    // Form that shows all outfits saved by the user as cards.
    // Each card has buttons to favorite, view, analyse and delete the outfit.
    public partial class SavedOutfits : Form
    {
        // ---------- Attributes ----------
        private int userID;     // the logged-in user

        public SavedOutfits(int userID)
        {
            InitializeComponent();

            this.userID = userID;
        }

        // Prepares the layout of the cards panel and loads the outfits
        private void SavedOutfits_Load_1(object sender, EventArgs e)
        {
            // Paneloutfit is only a design template for the cards, so it is hidden
            Paneloutfit.Visible = false;

            flowLayoutPanel1.AutoScroll = true;
            flowLayoutPanel1.FlowDirection = FlowDirection.LeftToRight;
            flowLayoutPanel1.WrapContents = true;
            flowLayoutPanel1.Visible = true;
            flowLayoutPanel1.BringToFront();
            PanelNotifications.Visible = false;

            LoadSavedOutfits();
        }

        // Reads all outfits of the user from the database (newest first)
        private DataTable GetSavedOutfits()
        {
            DataTable dt = new DataTable();

            DatabaseConnection db = new DatabaseConnection();

            using (SqlConnection con = db.GetConnection())
            {
                string query = @"
            SELECT OutfitID, OutfitName, IsFavorite, Occasion, Style, Season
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

        // Builds one card for every saved outfit and shows them in the panel
        private void LoadSavedOutfits()
        {
            try
            {
                flowLayoutPanel1.Controls.Clear();

                DataTable outfits = GetSavedOutfits();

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

                    // Add the labels and images, then the buttons
                    AddOutfitCardContent(card, row, images);
                    AddOutfitButtons(card, row);

                    // Display the card
                    flowLayoutPanel1.Controls.Add(card);
                }
            }
            catch (SqlException)
            {
                MessageBox.Show("Could not load your saved outfits. Please try again.");
            }
        }

        // Adds or removes the outfit from favorites when the heart button is clicked
        private void FavoriteButton_Click(object sender, EventArgs e)
        {
            Guna.UI2.WinForms.Guna2Button button =
                (Guna.UI2.WinForms.Guna2Button)sender;

            int outfitID = Convert.ToInt32(button.Tag);

            // The filled heart means "already favorite", so the new status is the opposite
            bool newFavoriteStatus = button.Text != "♥";

            // 1. Update the database through the Outfit class
            try
            {
                Outfit outfit = new Outfit();
                outfit.OutfitID = outfitID;
                outfit.UserID = userID;
                outfit.AddToFavorites(newFavoriteStatus);
            }
            catch (InvalidOperationException)
            {
                // The database update failed: keep the button as it was
                MessageBox.Show("Could not update the favorite status. Please try again.");
                return;
            }

            // 2. Update the favorite button
            button.Text = newFavoriteStatus ? "♥" : "♡";

            // 3. Notification: separate try/catch, because the favorite was already saved
            try
            {
                if (newFavoriteStatus)
                {
                    NotificationManager.AddNotification(
                        userID,
                        "Added to Favorites",
                        "An item has been added to your favorites.");
                }
                else
                {
                    NotificationManager.AddNotification(
                        userID,
                        "Removed from Favorites",
                        "An item has been removed from your favorites.");
                }
            }
            catch (Exception)
            {
                // A notification problem must not look like a save problem
            }

            // 4. Show the appropriate message
            if (newFavoriteStatus)
            {
                MessageForm success = new MessageForm(
                    "Added to Favorites",
                    "Your outfit has been added to your favorite outfits successfully"
                );

                success.ShowDialog();
            }
            else
            {
                MessageForm success = new MessageForm(
                    "Removed from Favorites",
                    "Your outfit has been removed from your favorite outfits"
                );

                success.ShowDialog();
            }
        }

        // Creates the four buttons of a card (favorite, view, analysis, delete).
        // Each button copies the look of the template button and stores the outfit ID in Tag.
        private void AddOutfitButtons(
            Guna.UI2.WinForms.Guna2Panel card,
            DataRow row)
        {
            int outfitID = Convert.ToInt32(row["OutfitID"]);

            // Favorite button
            Guna.UI2.WinForms.Guna2Button favoriteButton =
                new Guna.UI2.WinForms.Guna2Button();

            favoriteButton.Text =
                Convert.ToBoolean(row["IsFavorite"]) ? "♥" : "♡";

            favoriteButton.Font = btnfav.Font;
            favoriteButton.ForeColor = btnfav.ForeColor;
            favoriteButton.FillColor = Color.Transparent;
            favoriteButton.Size = btnfav.Size;
            favoriteButton.Location = btnfav.Location;
            favoriteButton.Tag = outfitID;
            favoriteButton.Click += FavoriteButton_Click;

            // View button
            Guna.UI2.WinForms.Guna2Button viewButton =
                new Guna.UI2.WinForms.Guna2Button();

            viewButton.Text = btnview.Text;
            viewButton.Font = btnview.Font;
            viewButton.ForeColor = btnview.ForeColor;
            viewButton.FillColor = btnview.FillColor;
            viewButton.BorderRadius = btnview.BorderRadius;
            viewButton.Size = btnview.Size;
            viewButton.Location = btnview.Location;
            viewButton.Tag = outfitID;
            viewButton.Click += ViewOutfitButton_Click;

            // Analysis button
            Guna.UI2.WinForms.Guna2Button analysisButton =
                new Guna.UI2.WinForms.Guna2Button();

            analysisButton.Text = btnanalysis.Text;
            analysisButton.Font = btnanalysis.Font;
            analysisButton.ForeColor = btnanalysis.ForeColor;
            analysisButton.FillColor = btnanalysis.FillColor;
            analysisButton.BorderRadius = btnanalysis.BorderRadius;
            analysisButton.Size = btnanalysis.Size;
            analysisButton.Location = btnanalysis.Location;
            analysisButton.Tag = outfitID;
            analysisButton.Click += AnalysisButton_Click;

            // Delete button
            Guna.UI2.WinForms.Guna2Button deleteButton =
                new Guna.UI2.WinForms.Guna2Button();

            deleteButton.Text = btndelete.Text;
            deleteButton.Image = btndelete.Image;
            deleteButton.FillColor = btndelete.FillColor;
            deleteButton.BorderRadius = btndelete.BorderRadius;
            deleteButton.Size = btndelete.Size;
            deleteButton.Location = btndelete.Location;
            deleteButton.Tag = outfitID;
            deleteButton.Click += DeleteOutfitButton_Click;

            card.Controls.Add(favoriteButton);
            card.Controls.Add(viewButton);
            card.Controls.Add(analysisButton);
            card.Controls.Add(deleteButton);
        }

        // Adds the outfit name, style, occasion and images to a card
        private void AddOutfitCardContent(
            Guna.UI2.WinForms.Guna2Panel card,
            DataRow row,
            List<string> images)
        {
            int outfitID = Convert.ToInt32(row["OutfitID"]);

            // Add outfit name
            Label nameLabel = new Label();
            nameLabel.Text = row["OutfitName"].ToString();
            nameLabel.Font = labeloutfitname.Font;
            nameLabel.ForeColor = labeloutfitname.ForeColor;
            nameLabel.BackColor = labeloutfitname.BackColor;

            // Set label size and position to fit the outfit card
            nameLabel.Size = new Size(263, 36);
            nameLabel.Location = new Point(10, 317);

            nameLabel.TextAlign = ContentAlignment.MiddleCenter;
            nameLabel.AutoSize = false;
            nameLabel.AutoEllipsis = true;

            card.Controls.Add(nameLabel);

            // Add style label
            Label styleLabel = new Label();
            styleLabel.Text = row["Style"].ToString();
            styleLabel.Font = labelstyle.Font;
            styleLabel.ForeColor = labelstyle.ForeColor;
            styleLabel.Location = labelstyle.Location;
            styleLabel.AutoSize = true;
            card.Controls.Add(styleLabel);

            // Add occasion label
            Label occasionLabel = new Label();
            occasionLabel.Text = row["Occasion"].ToString();
            occasionLabel.Font = labeloccasion.Font;
            occasionLabel.ForeColor = labeloccasion.ForeColor;
            occasionLabel.Location = labeloccasion.Location;
            occasionLabel.AutoSize = true;
            card.Controls.Add(occasionLabel);

            // Add outfit images (the template has 5 picture boxes)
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

        // Asks for confirmation, then deletes the outfit and refreshes the list
        private void DeleteOutfitButton_Click(object sender, EventArgs e)
        {
            Guna.UI2.WinForms.Guna2Button button =
                (Guna.UI2.WinForms.Guna2Button)sender;

            int outfitID = Convert.ToInt32(button.Tag);

            ConfirmMessageForm confirm = new ConfirmMessageForm(
                "Delete Outfit",
                "Are you sure you want to delete this outfit from your saved outfits"
            );

            // Do nothing if the user did not confirm
            if (confirm.ShowDialog() != DialogResult.Yes)
                return;

            try
            {
                Outfit outfit = new Outfit();
                outfit.OutfitID = outfitID;
                outfit.UserID = userID;
                outfit.RemoveOutfit();
            }
            catch (InvalidOperationException)
            {
                // Thrown by Outfit.RemoveOutfit() when the database fails
                MessageBox.Show("Could not delete the outfit. Please try again.");
                return;
            }

            MessageForm success = new MessageForm(
                "Outfit Deleted Successfully!!",
                "Your outfit has been removed from your saved outfits"
            );

            success.ShowDialog();

            // Refresh the cards
            LoadSavedOutfits();
        }

        // Opens the View form for the selected outfit, then refreshes the list
        private void ViewOutfitButton_Click(object sender, EventArgs e)
        {
            try
            {
                Guna.UI2.WinForms.Guna2Button button =
                        (Guna.UI2.WinForms.Guna2Button)sender;

                int outfitID = Convert.ToInt32(button.Tag);

                ViewOutfit viewOutfit = new ViewOutfit(outfitID, userID);

                viewOutfit.ShowDialog();

                // The outfit may have been edited, so reload the cards
                LoadSavedOutfits();
            }
            catch (Exception)
            {
                MessageBox.Show("Could not open the outfit. Please try again.");
            }
        }

        // Opens the FitCheck Analysis form for the selected outfit
        private void AnalysisButton_Click(object sender, EventArgs e)
        {
            try
            {
                Guna.UI2.WinForms.Guna2Button button =
                    (Guna.UI2.WinForms.Guna2Button)sender;

                int selectedOutfitID = Convert.ToInt32(button.Tag);

                FitCheckAnalysis analysis =
                    new FitCheckAnalysis(selectedOutfitID, userID);

                analysis.ShowDialog();
            }
            catch (Exception)
            {
                MessageBox.Show("Could not open the analysis page. Please try again.");
            }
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

        // Designer handler (not used) - kept so the designer does not break
        private void btnfav_Click(object sender, EventArgs e)
        {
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