using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Linq;
using Microsoft.Data.SqlClient;

namespace FitCheck1
{
    // Form where the user builds an outfit: select clothing items from the
    // wardrobe, preview them (maximum 5), enter the outfit details and save.
    public partial class Outfit_Builder : Form
    {
        // ---------- Attributes ----------
        private int userID;                                          // the logged-in user
        private List<int> selectedItemIDs = new List<int>();         // items chosen for the outfit, in order

        public Outfit_Builder(int userID)
        {
            InitializeComponent();

            this.userID = userID;
            LoadWardrobeItems();
            PanelNotifications.Visible = false;
        }

        // Reads the user's clothing items (ID and image path) from the database
        private DataTable GetClothingItems()
        {
            DataTable dt = new DataTable();

            DatabaseConnection db = new DatabaseConnection();

            using (var con = db.GetConnection())
            {
                string query = @"
            SELECT ItemID, ImagePath
            FROM ClothingItems
            WHERE UserID = @UserID";

                using (var cmd = new Microsoft.Data.SqlClient.SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@UserID", userID);

                    using (var adapter = new Microsoft.Data.SqlClient.SqlDataAdapter(cmd))
                    {
                        adapter.Fill(dt);
                    }
                }
            }

            return dt;
        }

        // Shows every clothing item of the user as a clickable panel with its image
        private void LoadWardrobeItems()
        {
            try
            {
                DataTable dt = GetClothingItems();
                flowLayoutPanel1.Controls.Clear();

                // Remove previously generated clothing panels
                foreach (Control control in Panelwaite.Controls.Cast<Control>().ToList())
                {
                    if (control.Tag != null && control.Tag.ToString() == "ClothingItem")
                    {
                        Panelwaite.Controls.Remove(control);
                        control.Dispose();
                    }
                }

                int x = 10;
                int y = 10;
                int spacing = 10;

                foreach (DataRow row in dt.Rows)
                {
                    // Create the panel using the design template (Panelpic)
                    Guna.UI2.WinForms.Guna2Panel panel =
                        new Guna.UI2.WinForms.Guna2Panel();

                    panel.Size = Panelpic.Size;
                    panel.Location = new Point(x, y);

                    panel.BackColor = Panelpic.BackColor;
                    panel.BorderColor = Panelpic.BorderColor;
                    panel.BorderRadius = Panelpic.BorderRadius;
                    panel.BorderThickness = Panelpic.BorderThickness;

                    panel.CustomBorderColor = Panelpic.CustomBorderColor;
                    panel.CustomBorderThickness = Panelpic.CustomBorderThickness;

                    panel.FillColor = Panelpic.FillColor;

                    // Tag stores the item ID so we know which item was clicked
                    panel.Tag = Convert.ToInt32(row["ItemID"]);

                    PictureBox picture = new PictureBox();

                    picture.Size = picbox.Size;
                    picture.Location = picbox.Location;
                    picture.SizeMode = picbox.SizeMode;
                    picture.BackColor = picbox.BackColor;

                    string imagePath = row["ImagePath"].ToString();

                    // Load the image only if the file still exists
                    if (!string.IsNullOrEmpty(imagePath) && System.IO.File.Exists(imagePath))
                    {
                        try
                        {
                            // Copy into a Bitmap so the image file is not locked
                            using (Image img = Image.FromFile(imagePath))
                            {
                                picture.Image = new Bitmap(img);
                            }
                        }
                        catch (OutOfMemoryException)
                        {
                            // The file is not a valid image: show the panel without an image
                        }
                    }

                    // Add the PictureBox to the panel
                    panel.Controls.Add(picture);

                    // Add click events to the panel and PictureBox
                    panel.Click += ClothingPanel_Click;
                    picture.Click += ClothingPanel_Click;
                    panel.Cursor = Cursors.Hand;

                    x += panel.Width + spacing;

                    if (x + panel.Width > Panelwaite.Width)
                    {
                        x = 10;
                        y += panel.Height + spacing;
                    }

                    Panelwaite.Controls.Add(panel);
                    panel.BringToFront();
                    flowLayoutPanel1.Controls.Add(panel);
                }
            }
            catch (SqlException)
            {
                MessageBox.Show("Could not load your wardrobe items. Please try again.");
            }
        }

        // Returns the 5 preview boxes where the selected items are shown
        private PictureBox[] GetPreviewBoxes()
        {
            return new PictureBox[]
            {
                picbox1,
                picbox2,
                picbox3,
                picbox4,
                picbox5
            };
        }

        // Saves the outfit (through the Outfit class), adds a notification,
        // and opens the Saved Outfits page.
        private void SaveOutfit()
        {
            // 1. Save the outfit and its items
            try
            {
                Outfit outfit = new Outfit();
                outfit.OutfitName = textoutfitname.Text.Trim();
                outfit.IsFavorite = false;
                outfit.Occasion = comboccasion.Text;
                outfit.Style = combstyle.Text;
                outfit.Season = combseason.Text;
                outfit.UserID = userID;

                outfit.SaveOutfit(selectedItemIDs);

                // 2. Notification: separate try/catch, because the outfit is already saved.
                // A notification problem must not look like a save problem.
                try
                {
                    NotificationManager.AddNotification(
                        userID,
                        "Outfit Saved",
                        "Your outfit '" + outfit.OutfitName + "' has been saved successfully."
                    );
                }
                catch (Exception)
                {
                    // Ignore: the outfit was saved
                }

                MessageForm success = new MessageForm(
                    "Outfit Saved Successfully!!",
                    "Your outfit has been saved successfully."
                );

                success.ShowDialog();

                // 3. Go to the Saved Outfits page
                SavedOutfits savedOutfits = new SavedOutfits(userID);
                savedOutfits.Show();

                this.Hide();
            }
            catch (Exception ex)
            {
                // Outfit.SaveOutfit throws InvalidOperationException with a clear message
                MessageForm error = new MessageForm(
                    "Error!!",
                    "Failed to save the outfit. " + ex.Message
                );

                error.ShowDialog();
            }
        }

        // Called when the user clicks a clothing item: shows it in the first
        // empty preview box and remembers its ID.
        private void ClothingPanel_Click(object sender, EventArgs e)
        {
            try
            {
                // Get the clicked control
                Control clickedControl = sender as Control;

                if (clickedControl == null)
                    return;

                // Get the parent panel if the clicked control is a PictureBox
                Guna.UI2.WinForms.Guna2Panel panel =
                    clickedControl as Guna.UI2.WinForms.Guna2Panel
                    ?? clickedControl.Parent as Guna.UI2.WinForms.Guna2Panel;

                if (panel == null)
                    return;

                // Get the selected clothing item ID
                int itemID = Convert.ToInt32(panel.Tag);

                // Prevent selecting the same item more than once
                if (selectedItemIDs.Contains(itemID))
                    return;

                // Get the clothing image from the panel
                PictureBox clothingPicture =
                    panel.Controls.OfType<PictureBox>().FirstOrDefault();

                if (clothingPicture == null || clothingPicture.Image == null)
                    return;

                // Find the first empty preview PictureBox
                PictureBox emptyBox = GetPreviewBoxes()
                    .FirstOrDefault(p => p.Image == null);

                // No empty box means 5 items are already selected
                if (emptyBox == null)
                    return;

                // Display the selected clothing image in the preview
                emptyBox.SizeMode = PictureBoxSizeMode.Zoom;
                emptyBox.Image = new Bitmap(clothingPicture.Image);

                // Add the selected item ID to the list
                selectedItemIDs.Add(itemID);
            }
            catch (Exception)
            {
                MessageBox.Show("Could not select this item. Please try again.");
            }
        }

        // Designer handler (not used) - kept so the designer does not break
        private void label8_Click(object sender, EventArgs e)
        {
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

        // Clears all selected items after the user confirms
        private void btnclear_Click(object sender, EventArgs e)
        {
            // Ask the user to confirm clearing the selected items
            ConfirmMessageForm confirm = new ConfirmMessageForm(
                "Clear Outfit",
                "Are you sure you want to clear all selected items?"
            );

            if (confirm.ShowDialog() == DialogResult.Yes)
            {
                // Clear all preview images
                foreach (PictureBox picture in GetPreviewBoxes())
                {
                    if (picture.Image != null)
                    {
                        picture.Image.Dispose();
                        picture.Image = null;
                    }
                }

                // Clear the selected item IDs
                selectedItemIDs.Clear();
            }
        }

        // Validates the form, then saves the outfit
        private void btnsaveoutfit_Click(object sender, EventArgs e)
        {
            // Check if all required outfit details are entered
            if (string.IsNullOrWhiteSpace(textoutfitname.Text) ||
                string.IsNullOrWhiteSpace(comboccasion.Text) ||
                string.IsNullOrWhiteSpace(combstyle.Text) ||
                string.IsNullOrWhiteSpace(combseason.Text))
            {
                MessageForm msg = new MessageForm(
                    "Missing Information!!",
                    "Please enter the required outfit details before saving."
                );

                msg.ShowDialog();
                return;
            }

            // Check if at least one clothing item is selected
            if (selectedItemIDs.Count == 0)
            {
                MessageForm msg = new MessageForm(
                    "No Items Selected!!",
                    "Please select at least one clothing item to create your outfit."
                );

                msg.ShowDialog();
                return;
            }

            // Save the outfit to the database
            SaveOutfit();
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