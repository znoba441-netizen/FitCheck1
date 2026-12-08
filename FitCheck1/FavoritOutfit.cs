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
    public partial class FavoritOutfit : Form
    {

        private int userID;
        public FavoritOutfit(int userID)
        {
            InitializeComponent();

            this.userID = userID;


        }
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
            INNER JOIN ClothingItems C
            ON OI.ItemID = C.ItemID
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

        private void LoadFavoriteOutfits()
        {
            flowLayoutPanel1.Controls.Clear();

            DataTable outfits = GetFavoriteOutfits();

            foreach (DataRow row in outfits.Rows)
            {
                int outfitID = Convert.ToInt32(row["OutfitID"]);

                List<string> images = GetOutfitImages(outfitID);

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

                AddOutfitCardContent(card, row, images);

                AddFavoriteButton(card, row);

                flowLayoutPanel1.Controls.Add(card);
            }
        }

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
            nameLabel.Location = labeloutfitname.Location;
            nameLabel.AutoSize = true;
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

                    using (Image img = Image.FromFile(images[i]))
                    {
                        picture.Image = new Bitmap(img);
                    }

                    card.Controls.Add(picture);
                }
            }
        }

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
            favoriteButton.Tag = Convert.ToInt32(row["OutfitID"]);

            favoriteButton.Click += FavoriteOutfitButton_Click;

            card.Controls.Add(favoriteButton);
        }
        private void FavoriteOutfitButton_Click(object sender, EventArgs e)
        {
            Guna.UI2.WinForms.Guna2Button button =
                sender as Guna.UI2.WinForms.Guna2Button;

            int outfitID = Convert.ToInt32(button.Tag);

            DatabaseConnection db = new DatabaseConnection();

            using (SqlConnection con = db.GetConnection())
            {
                string query = @"
            UPDATE Outfits
            SET IsFavorite = 0
            WHERE OutfitID = @OutfitID
            AND UserID = @UserID";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@OutfitID", outfitID);
                    cmd.Parameters.AddWithValue("@UserID", userID);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }

            massage msg = new massage(
    "Removed from Favorites",
    "This outfit has been removed from your favorites");

            msg.ShowDialog();

            LoadFavoriteOutfits();
        }
        private void FavoritOutfit_Load(object sender, EventArgs e)
        {
            Paneloutfit.Visible = false;

            flowLayoutPanel1.AutoScroll = true;
            flowLayoutPanel1.FlowDirection = FlowDirection.LeftToRight;
            flowLayoutPanel1.WrapContents = true;

            LoadFavoriteOutfits();
        }
    }
        }
    

