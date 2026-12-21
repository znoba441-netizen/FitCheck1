using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace FitCheck1
{
    // Form that lets the user edit a saved outfit: change its details,
    // remove or add clothing items, and save the changes.
    public partial class EditOutfit : Form
    {
        // ---------- Attributes ----------
        private int outfitID;                                            // the outfit being edited
        private int userID;                                              // the logged-in user
        private List<int> outfitItemIDs = new List<int>();               // items of the outfit (changes stay in memory until Save)

        public EditOutfit(int outfitID, int userID)
        {
            InitializeComponent();

            this.outfitID = outfitID;
            this.userID = userID;

            // Fill the form with the current data of the outfit
            LoadOutfitDetails();
            LoadOutfitImages();
            DisplayOutfitItems();

            PanelNotifications.Visible = false;
        }

        // Loads the outfit name, occasion, style and season into the input fields.
        // The database work is done by Outfit.ViewOutfit().
        private void LoadOutfitDetails()
        {
            try
            {
                Outfit outfit = new Outfit();
                outfit.OutfitID = outfitID;

                // ViewOutfit() returns false if the outfit does not exist
                if (outfit.ViewOutfit())
                {
                    textboxoutfitname.Text = outfit.OutfitName;
                    Comboccasion.Text = outfit.Occasion;
                    Combstyle.Text = outfit.Style;
                    Combseason.Text = outfit.Season;
                }
                else
                {
                    MessageBox.Show("This outfit could not be found.");
                }
            }
            catch (InvalidOperationException)
            {
                // Thrown by Outfit.ViewOutfit() when the database fails
                MessageBox.Show("Could not load the outfit details. Please try again.");
            }
        }

        // Loads the item IDs and images of the outfit (in saved order, maximum 5)
        private void LoadOutfitImages()
        {
            try
            {
                // Small images on the item panels
                PictureBox[] itemPictures =
                {
                    panelpic1, panelpic2, panelpic3,
                    panelpic4, panelpic5
                };

                // Big images in the preview
                PictureBox[] previewPictures =
                {
                    picbox1, picbox2, picbox3,
                    picbox4, picbox5
                };

                Panel[] itemPanels =
                {
                    Panelitem1, Panelitem2, Panelitem3,
                    Panelitem4, Panelitem5
                };

                // Clear old images and hide empty panels
                for (int i = 0; i < 5; i++)
                {
                    itemPictures[i].Image = null;
                    previewPictures[i].Image = null;
                    itemPanels[i].Visible = false;
                }

                outfitItemIDs.Clear();

                DatabaseConnection db = new DatabaseConnection();

                using (SqlConnection con = db.GetConnection())
                {
                    string query = @"
            SELECT C.ItemID, C.ImagePath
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
                            int index = 0;

                            while (reader.Read() && index < 5)
                            {
                                int itemID = Convert.ToInt32(reader["ItemID"]);
                                string imagePath = reader["ImagePath"].ToString();

                                // Remember the item (even if its image is missing)
                                outfitItemIDs.Add(itemID);

                                if (File.Exists(imagePath))
                                {
                                    try
                                    {
                                        // Copy into Bitmaps so the image file is not locked
                                        using (Image img = Image.FromFile(imagePath))
                                        {
                                            itemPictures[index].Image = new Bitmap(img);
                                            previewPictures[index].Image = new Bitmap(img);
                                        }

                                        itemPictures[index].SizeMode =
                                            PictureBoxSizeMode.Zoom;

                                        previewPictures[index].SizeMode =
                                            PictureBoxSizeMode.Zoom;
                                    }
                                    catch (OutOfMemoryException)
                                    {
                                        // The file is not a valid image: show the panel without an image
                                    }
                                }

                                itemPanels[index].Visible = true;

                                index++;
                            }
                        }
                    }
                }
            }
            catch (SqlException)
            {
                MessageBox.Show("Could not load the outfit images. Please try again.");
            }
        }

        // Shows the images of the items currently in outfitItemIDs.
        // Used after the user removes or adds an item (before saving).
        private void DisplayOutfitItems()
        {
            try
            {
                PictureBox[] itemPictures =
                {
                    panelpic1, panelpic2, panelpic3,
                    panelpic4, panelpic5
                };

                PictureBox[] previewPictures =
                {
                    picbox1, picbox2, picbox3,
                    picbox4, picbox5
                };

                Panel[] itemPanels =
                {
                    Panelitem1, Panelitem2, Panelitem3,
                    Panelitem4, Panelitem5
                };

                // Clear previous images
                for (int i = 0; i < 5; i++)
                {
                    itemPictures[i].Image = null;
                    previewPictures[i].Image = null;
                    itemPanels[i].Visible = false;
                }

                DatabaseConnection db = new DatabaseConnection();

                using (SqlConnection con = db.GetConnection())
                {
                    con.Open();

                    for (int i = 0; i < outfitItemIDs.Count && i < 5; i++)
                    {
                        string query = @"
                SELECT ImagePath
                FROM ClothingItems
                WHERE ItemID = @ItemID";

                        using (SqlCommand cmd = new SqlCommand(query, con))
                        {
                            cmd.Parameters.AddWithValue("@ItemID", outfitItemIDs[i]);

                            object result = cmd.ExecuteScalar();

                            if (result != null && result != DBNull.Value)
                            {
                                string imagePath = result.ToString();

                                if (File.Exists(imagePath))
                                {
                                    try
                                    {
                                        using (Image img = Image.FromFile(imagePath))
                                        {
                                            itemPictures[i].Image = new Bitmap(img);
                                            previewPictures[i].Image = new Bitmap(img);
                                        }

                                        itemPictures[i].SizeMode = PictureBoxSizeMode.Zoom;
                                        previewPictures[i].SizeMode = PictureBoxSizeMode.Zoom;
                                    }
                                    catch (OutOfMemoryException)
                                    {
                                        // The file is not a valid image: show the panel without an image
                                    }
                                }

                                itemPanels[i].Visible = true;
                            }
                        }
                    }
                }
            }
            catch (SqlException)
            {
                MessageBox.Show("Could not display the outfit items. Please try again.");
            }
        }

        // Removes the item at the given position after the user confirms.
        // The change is in memory only; it is saved when the user clicks Save.
        private void ClearItem(int index)
        {
            // Ignore clicks on an empty slot
            if (index < 0 || index >= outfitItemIDs.Count)
                return;

            ConfirmMessageForm confirm = new ConfirmMessageForm(
                "Remove Item",
                "Are you sure you want to remove this clothing item from your outfit?"
            );

            DialogResult result = confirm.ShowDialog();

            if (result == DialogResult.Yes)
            {
                // The Outfit class removes the item from the list
                Outfit outfit = new Outfit();
                outfit.ItemIDs = outfitItemIDs;
                outfit.RemoveClothingItem(index);

                // Refresh the images
                DisplayOutfitItems();
            }
            else if (result == DialogResult.No)
            {
                return;
            }
        }

        // Saves the changes through the Outfit class (EditOutfit uses a transaction)
        private void SaveOutfit()
        {
            try
            {
                Outfit outfit = new Outfit();
                outfit.OutfitID = outfitID;
                outfit.OutfitName = textboxoutfitname.Text.Trim();
                outfit.Occasion = Comboccasion.Text;
                outfit.Style = Combstyle.Text;
                outfit.Season = Combseason.Text;
                outfit.ItemIDs = outfitItemIDs;

                outfit.EditOutfit();

                MessageForm msg = new MessageForm("Outfit Updated Successfully!!", "Your outfit changes have been saved successfully");
                msg.ShowDialog();

                // OK tells the calling form that the outfit was saved
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                // Outfit.EditOutfit throws InvalidOperationException with a clear message
                MessageForm msg = new MessageForm("Error", ex.Message);
                msg.ShowDialog();
            }
        }

        // Designer handler (not used) - kept so the designer does not break
        private void guna2ComboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        // The five delete buttons remove the item in slot 1 to 5 (index 0 to 4)
        private void btndelete1_Click(object sender, EventArgs e)
        {
            ClearItem(0);
        }

        private void btndelete2_Click(object sender, EventArgs e)
        {
            ClearItem(1);
        }

        private void btndelete3_Click(object sender, EventArgs e)
        {
            ClearItem(2);
        }

        private void btndelete4_Click(object sender, EventArgs e)
        {
            ClearItem(3);
        }

        private void btndelete5_Click(object sender, EventArgs e)
        {
            ClearItem(4);
        }

        private void btnsave_Click(object sender, EventArgs e)
        {
            SaveOutfit();
        }

        // Opens the item selection window and adds the chosen items to the outfit
        private void btnadd_Click(object sender, EventArgs e)
        {
            try
            {
                SelectClothingItems select = new SelectClothingItems(userID);

                if (select.ShowDialog() == DialogResult.OK)
                {
                    foreach (int itemID in select.SelectedItemIDs)
                    {
                        // AddClothingItem ignores an item that is already in the outfit
                        Outfit outfit = new Outfit();
                        outfit.ItemIDs = outfitItemIDs;
                        outfit.AddClothingItem(itemID);
                    }

                    // Display the updated outfit items
                    DisplayOutfitItems();
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Could not add the selected items. Please try again.");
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

        // Asks the user to confirm, then closes the form without saving
        private void btncancel_Click(object sender, EventArgs e)
        {
            ConfirmMessageForm confirm = new ConfirmMessageForm(
                "Discard Changes",
                "Are you sure you want to cancel editing? Your unsaved changes will be lost."
            );

            DialogResult result = confirm.ShowDialog();

            if (result == DialogResult.Yes)
            {
                this.Close();
            }
            else
            {
                // Stay in EditOutfit
                return;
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
    }
}