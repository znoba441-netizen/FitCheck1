using Microsoft.Data.SqlClient;
using Microsoft.VisualBasic.ApplicationServices;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace FitCheck1
{
    public partial class EditOutfit : Form
    {
        private int outfitID;
        private int userID;
        private List<int> outfitItemIDs = new List<int>();

        public EditOutfit(int outfitID)
        {
            InitializeComponent();
            this.outfitID = outfitID;
            this.userID = userID;

            {
                LoadOutfitDetails();
                LoadOutfitImages();
            }
        }
        private void LoadOutfitDetails()
        {
            DatabaseConnection db = new DatabaseConnection();

            using (SqlConnection con = db.GetConnection())
            {
                string query = @"
            SELECT OutfitName, Occasion, Style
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
                            textboxoutfitname.Text =
                                reader["OutfitName"].ToString();

                            Comboccasion.Text =
                                reader["Occasion"].ToString();

                            Combstyle.Text =
                                reader["Style"].ToString();
                        }
                    }
                }
            }
        }
        private void LoadOutfitImages()
        {
            DatabaseConnection db = new DatabaseConnection();

            using (SqlConnection con = db.GetConnection())
            {
                string query = @"
            SELECT TOP 5 C.ItemID, C.ImagePath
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

                        int index = 0;
                        outfitItemIDs.Clear();
                        while (reader.Read() && index < 5)
                        {
                            string imagePath = reader["ImagePath"].ToString();
                            outfitItemIDs.Add(Convert.ToInt32(reader["ItemID"]));

                            if (File.Exists(imagePath))
                            {
                                using (Image img = Image.FromFile(imagePath))
                                {
                                    itemPictures[index].Image = new Bitmap(img);
                                    previewPictures[index].Image = new Bitmap(img);
                                }

                                itemPictures[index].SizeMode = PictureBoxSizeMode.Zoom;
                                previewPictures[index].SizeMode = PictureBoxSizeMode.Zoom;
                            }

                            index++;
                        }
                    }
                }
            }
        }

        private void DisplayOutfitItems()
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
                                using (Image img = Image.FromFile(imagePath))
                                {
                                    itemPictures[i].Image = new Bitmap(img);
                                    previewPictures[i].Image = new Bitmap(img);
                                }

                                itemPictures[i].SizeMode = PictureBoxSizeMode.Zoom;
                                previewPictures[i].SizeMode = PictureBoxSizeMode.Zoom;
                            }

                            itemPanels[i].Visible = true;
                        }
                    }
                }
            }
        }

        private void ClearItem(int index)
        { 


            if (index < 0 || index >= outfitItemIDs.Count)
                return;

            // Remove the selected item ID
            outfitItemIDs.RemoveAt(index);

            // Refresh the remaining items
            DisplayOutfitItems();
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
                        string updateQuery = @"
                    UPDATE Outfits
                    SET OutfitName = @OutfitName,
                        Occasion = @Occasion,
                        Style = @Style
                    WHERE OutfitID = @OutfitID";

                        using (SqlCommand cmd = new SqlCommand(updateQuery, con, transaction))
                        {
                            cmd.Parameters.AddWithValue("@OutfitName", textboxoutfitname.Text.Trim());
                            cmd.Parameters.AddWithValue("@Occasion", Comboccasion.Text);
                            cmd.Parameters.AddWithValue("@Style", Combstyle.Text);
                            cmd.Parameters.AddWithValue("@OutfitID", outfitID);

                            cmd.ExecuteNonQuery();
                        }

                        string deleteQuery = @"
                    DELETE FROM OutfitItems
                    WHERE OutfitID = @OutfitID";

                        using (SqlCommand cmd = new SqlCommand(deleteQuery, con, transaction))
                        {
                            cmd.Parameters.AddWithValue("@OutfitID", outfitID);
                            cmd.ExecuteNonQuery();
                        }

                        string insertQuery = @"
                    INSERT INTO OutfitItems (OutfitID, ItemID)
                    VALUES (@OutfitID, @ItemID)";

                        foreach (int itemID in outfitItemIDs)
                        {
                            using (SqlCommand cmd = new SqlCommand(insertQuery, con, transaction))
                            {
                                cmd.Parameters.AddWithValue("@OutfitID", outfitID);
                                cmd.Parameters.AddWithValue("@ItemID", itemID);
                                cmd.ExecuteNonQuery();
                            }
                        }

                        transaction.Commit();

                        massage msg = new massage("Success", "Outfit updated successfully!");
                        msg.ShowDialog();

                        this.Close();
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();

                        massage msg = new massage("Error", ex.Message);
                        msg.ShowDialog();
                    }
                }
            }
        }

        private void guna2ComboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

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

        private void btnadd_Click(object sender, EventArgs e)
        {
        
            SelectClothingItems select = new SelectClothingItems(userID);

            if (select.ShowDialog() == DialogResult.OK)
            {
                foreach (int itemID in select.SelectedItemIDs)
                {
                    if (!outfitItemIDs.Contains(itemID))
                    {
                        outfitItemIDs.Add(itemID);
                    }
                }

                LoadOutfitImages();
            }
        }
    }
    }
