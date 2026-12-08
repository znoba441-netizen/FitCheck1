using Microsoft.Data.SqlClient;
using Microsoft.VisualBasic.ApplicationServices;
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
    public partial class SavedOutfits : Form
    {

        private int userID;
        public SavedOutfits(int userID)
        {
            InitializeComponent();

            this.userID = userID;
        }

        private void SavedOutfits_Load(object sender, EventArgs e)
        {
            Paneloutfit.Visible = false;

            flowLayoutPanel1.AutoScroll = true;
            flowLayoutPanel1.FlowDirection = FlowDirection.LeftToRight;
            flowLayoutPanel1.WrapContents = true;

            LoadSavedOutfits();
        }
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

                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        adapter.Fill(dt);
                    }
                }
            }

            return dt;
        }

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
            ORDER BY C.ItemID";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@OutfitID", outfitID);

                    con.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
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

        private void LoadSavedOutfits()
        {
            flowLayoutPanel1.Controls.Clear();

            DataTable outfits = GetSavedOutfits();

            foreach (DataRow row in outfits.Rows)
            {
                int outfitID = Convert.ToInt32(row["OutfitID"]);

                List<string> images = GetOutfitImages(outfitID);

                // Create card
                Guna.UI2.WinForms.Guna2Panel card =
                    new Guna.UI2.WinForms.Guna2Panel();

                card.Size = Paneloutfit.Size;
                card.BorderRadius = Paneloutfit.BorderRadius;
                card.FillColor = Paneloutfit.FillColor;
                card.BackColor = Paneloutfit.BackColor;
                card.ShadowDecoration.Enabled = true;
                card.ShadowDecoration.BorderRadius = 15;
                card.ShadowDecoration.Depth = 10;

                card.Tag = outfitID;

                // Add card content
                AddOutfitCardContent(card, row, images);

                AddOutfitButtons(card, row);

                // Display card
                flowLayoutPanel1.Controls.Add(card);
            }
        }

        private void FavoriteButton_Click(object sender, EventArgs e)
        {
       
            Guna.UI2.WinForms.Guna2Button button =
                (Guna.UI2.WinForms.Guna2Button)sender;

            int outfitID = Convert.ToInt32(button.Tag);

            bool newFavoriteStatus = button.Text != "♥";

            DatabaseConnection db = new DatabaseConnection();

            using (SqlConnection con = db.GetConnection())
            {
                string query = @"
            UPDATE Outfits
            SET IsFavorite = @IsFavorite
            WHERE OutfitID = @OutfitID
            AND UserID = @UserID";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@IsFavorite", newFavoriteStatus);
                    cmd.Parameters.AddWithValue("@OutfitID", outfitID);
                    cmd.Parameters.AddWithValue("@UserID", userID);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }

            // Update the favorite button
            button.Text = newFavoriteStatus ? "♥" : "♡";

            // Show the appropriate message
            if (newFavoriteStatus)
            {
                massage success = new massage(
                    "Added to Favorites",
                    "Your outfit has been added to your favorite outfits successfully"
                );

                success.ShowDialog();
            }
            else
            {
                massage success = new massage(
                    "Removed from Favorites",
                    "Your outfit has been removed from your favorite outfits"
                );

                success.ShowDialog();
            }
        }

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
            nameLabel.Location = labeloutfitname.Location;
            nameLabel.AutoSize = true;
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

            // Add outfit images
            Guna.UI2.WinForms.Guna2PictureBox[] pictureBoxes =
            {
        picbox1, picbox2, picbox3, picbox4, picbox5
    };

            for (int i = 0; i < images.Count && i < 5; i++)
            {
                if (!string.IsNullOrWhiteSpace(images[i]) &&
                    File.Exists(images[i]))
                {
                    Guna.UI2.WinForms.Guna2PictureBox picture =
                        new Guna.UI2.WinForms.Guna2PictureBox();

                    picture.Size = pictureBoxes[i].Size;
                    picture.Location = pictureBoxes[i].Location;
                    picture.SizeMode = pictureBoxes[i].SizeMode;
                    picture.BorderRadius = pictureBoxes[i].BorderRadius;
                    picture.BackColor = Color.Transparent;
                    picture.Image = Image.FromFile(images[i]);

                    card.Controls.Add(picture);
                }
            }
        }

        private void DeleteOutfitButton_Click(object sender, EventArgs e)
        {
      
            Guna.UI2.WinForms.Guna2Button button =
                (Guna.UI2.WinForms.Guna2Button)sender;

            int outfitID = Convert.ToInt32(button.Tag);

            massage2 confirm = new massage2(
                "Delete Outfit",
                "Are you sure you want to delete this outfit from your saved outfits"
            );

            if (confirm.ShowDialog() != DialogResult.Yes)
                return;

            DatabaseConnection db = new DatabaseConnection();

            using (SqlConnection con = db.GetConnection())
            {
                con.Open();

                using (SqlTransaction transaction = con.BeginTransaction())
                {
                    try
                    {
                        string deleteItems = @"
                    DELETE FROM OutfitItems
                    WHERE OutfitID = @OutfitID";

                        using (SqlCommand cmd =
                            new SqlCommand(deleteItems, con, transaction))
                        {
                            cmd.Parameters.AddWithValue("@OutfitID", outfitID);
                            cmd.ExecuteNonQuery();
                        }

                        string deleteOutfit = @"
                    DELETE FROM Outfits
                    WHERE OutfitID = @OutfitID
                    AND UserID = @UserID";

                        using (SqlCommand cmd =
                            new SqlCommand(deleteOutfit, con, transaction))
                        {
                            cmd.Parameters.AddWithValue("@OutfitID", outfitID);
                            cmd.Parameters.AddWithValue("@UserID", userID);
                            cmd.ExecuteNonQuery();
                        }

                        transaction.Commit();
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }

            massage success = new massage(
                "Outfit Deleted Successfully!!",
                "Your outfit has been removed from your saved outfits"
            );

            success.ShowDialog();

            LoadSavedOutfits();
        }

        private void ViewOutfitButton_Click(object sender, EventArgs e)
        {
            Guna.UI2.WinForms.Guna2Button button =
                (Guna.UI2.WinForms.Guna2Button)sender;

            int outfitID = Convert.ToInt32(button.Tag);

            ViewOutfit viewOutfit = new ViewOutfit(outfitID);
            viewOutfit.ShowDialog();
        }

        private void AnalysisButton_Click(object sender, EventArgs e)
        {
            Guna.UI2.WinForms.Guna2Button button =
                (Guna.UI2.WinForms.Guna2Button)sender;

            int outfitID = Convert.ToInt32(button.Tag);

            FitCheckAnalysis analysis = new FitCheckAnalysis(outfitID);
            analysis.ShowDialog();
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
            FavoritOutfit favorit_outfit = new FavoritOutfit(userID);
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
    }
}
