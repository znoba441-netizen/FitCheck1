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
    // Form that shows the details and the images of one saved outfit.
    // From here the user can also open the Edit form or navigate to other pages.
    public partial class ViewOutfit : Form
    {
        // ---------- Attributes ----------
        private int outfitID;   // the outfit that is displayed
        private int userID;     // the logged-in user

        // Constructor: receives the outfit to show and the current user
        public ViewOutfit(int outfitID, int userID)
        {
            InitializeComponent();

            this.outfitID = outfitID;
            this.userID = userID;

            // The notifications panel starts hidden
            PanelNotifications.Visible = false;
        }

        // Loads the outfit name, style, occasion and season into the labels.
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
                    labeloutfitname.Text = outfit.OutfitName;
                    labelstyle.Text = outfit.Style;
                    labeloccation.Text = outfit.Occasion;
                    labelseason.Text = outfit.Season;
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

        // Loads the images of the outfit items (in their saved order)
        // and shows them on both sides of the form.
        private void LoadOutfitImages()
        {
            try
            {
                List<string> images = new List<string>();

                DatabaseConnection db = new DatabaseConnection();

                // 1. Read the image paths from the database (ordered by position)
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
                                    images.Add(reader["ImagePath"].ToString());
                            }
                        }
                    }
                }

                // 2. Controls that show the images (the form has 5 slots)
                // Left side
                Guna.UI2.WinForms.Guna2PictureBox[] leftPictures =
                {
                    picOutfit1, picOutfit2, picOutfit3,
                    picOutfit4, picOutfit5
                };

                // Right side
                Guna.UI2.WinForms.Guna2Panel[] panels =
                {
                    Panelpic1, Panelpic2, Panelpic3,
                    Panelpic4, Panelpic5
                };

                PictureBox[] rightPictures =
                {
                    picbox1, picbox2, picbox3,
                    picbox4, picbox5
                };

                // 3. Clear BOTH sides before loading (so old images do not stay after Edit)
                for (int i = 0; i < 5; i++)
                {
                    if (leftPictures[i].Image != null)
                    {
                        leftPictures[i].Image.Dispose();
                        leftPictures[i].Image = null;
                    }

                    if (rightPictures[i].Image != null)
                    {
                        rightPictures[i].Image.Dispose();
                        rightPictures[i].Image = null;
                    }

                    leftPictures[i].Visible = false;
                    panels[i].Visible = false;
                }

                // 4. Load the updated outfit images (maximum 5)
                for (int i = 0; i < images.Count && i < 5; i++)
                {
                    // Skip images whose file was moved or deleted
                    if (!File.Exists(images[i]))
                        continue;

                    try
                    {
                        // Copy into a Bitmap so the file is not locked after loading
                        using (Image img = Image.FromFile(images[i]))
                        {
                            leftPictures[i].Image = new Bitmap(img);
                            rightPictures[i].Image = new Bitmap(img);
                        }

                        leftPictures[i].SizeMode = PictureBoxSizeMode.Zoom;
                        rightPictures[i].SizeMode = PictureBoxSizeMode.Zoom;

                        leftPictures[i].Visible = true;
                        panels[i].Visible = true;
                    }
                    catch (OutOfMemoryException)
                    {
                        // The file is not a valid image: skip it and continue with the others
                        continue;
                    }
                }
            }
            catch (SqlException)
            {
                MessageBox.Show("Could not load the outfit images. Please try again.");
            }
        }

        // Designer handler (not used) - kept so the designer does not break
        private void ViewOutfit_Click(object sender, EventArgs e)
        {
        }

        // Closes this form and goes back to the previous one
        private void btnback_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // Opens the Edit form, then refreshes the details and the images
        private void btneditoutfit_Click(object sender, EventArgs e)
        {
            try
            {
                EditOutfit edit = new EditOutfit(outfitID, userID);

                // ShowDialog waits until the Edit form is closed
                edit.ShowDialog();

                // Reload so the user sees the changes that were saved
                LoadOutfitDetails();
                LoadOutfitImages();
            }
            catch (Exception)
            {
                MessageBox.Show("Could not open the edit page. Please try again.");
            }
        }

        // When the form opens, show the outfit details and images
        private void ViewOutfit_Load(object sender, EventArgs e)
        {
            LoadOutfitDetails();
            LoadOutfitImages();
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