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
    public partial class ViewOutfit : Form
    {
        private int outfitID;

        private void ViewOutfit_Load(object sender, EventArgs e)
        {
            LoadOutfitDetails();
            LoadOutfitImages();
        }
        public ViewOutfit(int outfitID)
        {
            InitializeComponent();
            this.outfitID = outfitID;
        }
        private void LoadOutfitDetails()
        {
            DatabaseConnection db = new DatabaseConnection();

            using (SqlConnection con = db.GetConnection())
            {
                string query = @"
            SELECT OutfitName, Style, Occasion
            FROM Outfits
            WHERE OutfitID = @OutfitID";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@OutfitID", outfitID);

                    con.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            labeloutfitname.Text =
                                reader["OutfitName"].ToString();

                            labelstyle.Text =
                                reader["Style"].ToString();

                            labeloccation.Text =
                                reader["Occasion"].ToString();
                        }
                    }
                }
            }
        }
        private void LoadOutfitImages()
        {
            List<string> images = new List<string>();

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
                                images.Add(reader["ImagePath"].ToString());
                        }
                    }
                }
            }

            Guna.UI2.WinForms.Guna2PictureBox[] pictureBoxes =
            {
        picOutfit1, picOutfit2, picOutfit3,
        picOutfit4, picOutfit5
    };

            for (int i = 0; i < images.Count && i < 5; i++)
            {
                if (File.Exists(images[i]))
                {
                    using (Image img = Image.FromFile(images[i]))
                    {
                        pictureBoxes[i].Image = new Bitmap(img);
                    }

                    pictureBoxes[i].SizeMode = PictureBoxSizeMode.Zoom;
                }
            }
        }

        private void ViewOutfit_Click(object sender, EventArgs e)
        {

        }

        private void btnback_Click(object sender, EventArgs e)
        {

            this.Close();
        }

        private void btneditoutfit_Click(object sender, EventArgs e)
        {
      
            EditOutfit edit = new EditOutfit(outfitID);
            edit.ShowDialog();
        }
    }
    }


