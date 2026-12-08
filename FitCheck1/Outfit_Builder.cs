using Microsoft.VisualBasic.ApplicationServices;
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
    public partial class Outfit_Builder : Form
    {
        private int userID;
        private List<int> selectedItemIDs = new List<int>();

        public Outfit_Builder(int userID)
        {
            InitializeComponent();

            this.userID = userID;
            LoadWardrobeItems();
            
        }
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
        private void LoadWardrobeItems()
        {
            DataTable dt = GetClothingItems();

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

                panel.Tag = Convert.ToInt32(row["ItemID"]);

                PictureBox picture = new PictureBox();

                picture.Size = picbox.Size;
                picture.Location = picbox.Location;
                picture.SizeMode = picbox.SizeMode;
                picture.BackColor = picbox.BackColor;

                string imagePath = row["ImagePath"].ToString();

                if (!string.IsNullOrEmpty(imagePath) && System.IO.File.Exists(imagePath))
                {
                    picture.Image = Image.FromFile(imagePath);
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
            }
        }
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
        private void SaveOutfit()
        {
            DatabaseConnection db = new DatabaseConnection();

            using (SqlConnection con = db.GetConnection())
            {
                con.Open();

                using (SqlTransaction transaction = con.BeginTransaction())
                {
                    try
                    {
                        // Insert the outfit details
                        string outfitQuery = @"
                    INSERT INTO Outfits
                    (OutfitName, IsFavorite, Occasion, Style, Season, UserID)
                    VALUES
                    (@OutfitName, @IsFavorite, @Occasion, @Style, @Season, @UserID);

                    SELECT CAST(SCOPE_IDENTITY() AS INT);";

                        int outfitID;

                        using (SqlCommand cmd = new SqlCommand(outfitQuery, con, transaction))
                        {
                            cmd.Parameters.AddWithValue("@OutfitName", textoutfitname.Text.Trim());
                            cmd.Parameters.AddWithValue("@IsFavorite", false);
                            cmd.Parameters.AddWithValue("@Occasion", comboccasion.Text);
                            cmd.Parameters.AddWithValue("@Style", combstyle.Text);
                            cmd.Parameters.AddWithValue("@Season", combseason.Text);
                            cmd.Parameters.AddWithValue("@UserID", userID);

                            outfitID = (int)cmd.ExecuteScalar();
                        }

                        // Insert the selected clothing items
                        string itemQuery = @"
                    INSERT INTO OutfitItems (OutfitID, ItemID)
                    VALUES (@OutfitID, @ItemID)";

                        foreach (int itemID in selectedItemIDs)
                        {
                            using (SqlCommand cmd = new SqlCommand(itemQuery, con, transaction))
                            {
                                cmd.Parameters.AddWithValue("@OutfitID", outfitID);
                                cmd.Parameters.AddWithValue("@ItemID", itemID);
                                cmd.ExecuteNonQuery();
                            }
                        }

                        // Commit the transaction
                        transaction.Commit();

                        massage success = new massage(
                            "Outfit Saved Successfully!!",
                            "Your outfit has been saved successfully."
                        );

                        success.ShowDialog();
                    }
                    catch (Exception ex)
                    {
                        // Roll back changes if an error occurs
                        transaction.Rollback();

                        massage error = new massage(
                            "Error!!",
                            "Failed to save the outfit. " + ex.Message
                        );

                        error.ShowDialog();
                       
                        
                    }
                }
            }
        }
        private void ClothingPanel_Click(object sender, EventArgs e)
        {
            // Get the clicked control
            Control clickedControl = sender as Control;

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

            if (emptyBox == null)
                return;

            // Display the selected clothing image in the preview
            emptyBox.SizeMode = PictureBoxSizeMode.Zoom;
            emptyBox.Image = new Bitmap(clothingPicture.Image);

            // Add the selected item ID to the list
            selectedItemIDs.Add(itemID);
        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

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
            FitCheckAnalysis fitcheck_analysis = new FitCheckAnalysis();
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
            FavoritOutfit favorit_outfit = new FavoritOutfit();
            favorit_outfit.Show();
            this.Hide();
        }

        private void btnprofile_Click(object sender, EventArgs e)
        {
            Profile profile = new Profile();
            profile.Show();
            this.Hide();
        }

        private void btnsettings_Click(object sender, EventArgs e)
        {
            Settings settings = new Settings();
            settings.Show();
            this.Hide();
        }

        private void btnlogout_Click(object sender, EventArgs e)
        {
            massage2 msg = new massage2(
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

        private void btnclear_Click(object sender, EventArgs e)
        {

            // Ask the user to confirm clearing the selected items
            massage2 confirm = new massage2(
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

        private void btnsaveoutfit_Click(object sender, EventArgs e)
        {
       
            // Check if all required outfit details are entered
            if (string.IsNullOrWhiteSpace(textoutfitname.Text) ||
                string.IsNullOrWhiteSpace(comboccasion.Text) ||
                string.IsNullOrWhiteSpace(combstyle.Text) ||
                string.IsNullOrWhiteSpace(combseason.Text))
            {
                massage msg = new massage(
                    "Missing Information!!",
                    "Please enter the required outfit details before saving."
                );

                msg.ShowDialog();
                return;
            }

            // Check if at least one clothing item is selected
            if (selectedItemIDs.Count == 0)
            {
                massage msg = new massage(
                    "No Items Selected!!",
                    "Please select at least one clothing item to create your outfit."
                );


                msg.ShowDialog();
                return;
            }
            // Save the outfit to the database
            SaveOutfit();
        }
    
    }
}
