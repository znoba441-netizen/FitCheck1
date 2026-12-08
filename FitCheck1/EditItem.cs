using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using System.IO;

namespace FitCheck1
{
    public partial class EditItem : Form
    {
        private int itemID;
        private string imagePath = "";

        public EditItem(int itemID)
        {
            InitializeComponent();
            this.itemID = itemID;

            LoadItemData();

            btncancel.Click += btncancel_Click;
           
        }
        private void LoadItemData()
        {
            DatabaseConnection db = new DatabaseConnection();

            using (SqlConnection con = db.GetConnection())
            {
                string query = @"SELECT ItemName, Category, Color, Season,
                                style, Pattern, Size, FabricType,
                                MyNotes, ImagePath
                         FROM ClothingItems
                         WHERE ItemID = @ItemID";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@ItemID", itemID);

                    con.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            textitem.Text = reader["ItemName"].ToString();
                            Combcategory.Text = reader["Category"].ToString();
                            textcolor.Text = reader["Color"].ToString();
                            Combseason.Text = reader["Season"].ToString();
                            Combstyle.Text = reader["style"].ToString();
                            Combpattern.Text = reader["Pattern"].ToString();
                            textsize.Text = reader["Size"].ToString();
                            Combfabrict.Text = reader["FabricType"].ToString();
                            textmynote.Text = reader["MyNotes"].ToString();


                            imagePath = reader["ImagePath"] == DBNull.Value
                           ? ""
                         : reader["ImagePath"].ToString();

                            if (!string.IsNullOrWhiteSpace(imagePath) && File.Exists(imagePath))
                            {
                                using (Image img = Image.FromFile(imagePath))
                                {
                                    picbox2image.Image = new Bitmap(img);
                                }

                                picbox2image.SizeMode = PictureBoxSizeMode.Zoom;
                            }
                            else
                            {
                                picbox2image.Image = null;
                            }
                        }
                    }
                }
            }
        }

        private void guna2Button3_Click(object sender, EventArgs e)
        {


        }

        private void btnsave_Click(object sender, EventArgs e)
        {

            DatabaseConnection db = new DatabaseConnection();

            using (SqlConnection con = db.GetConnection())
            {
                string query = @"UPDATE ClothingItems
                         SET ItemName = @ItemName,
                             Category = @Category,
                             Color = @Color,
                             Season = @Season,
                             style = @Style,
                             Pattern = @Pattern,
                             Size = @Size,
                             FabricType = @FabricType,
                             MyNotes = @MyNotes,
                             ImagePath = @ImagePath
                         WHERE ItemID = @ItemID";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@ItemName", textitem.Text);
                    cmd.Parameters.AddWithValue("@Category", Combcategory.Text);
                    cmd.Parameters.AddWithValue("@Color", textcolor.Text);
                    cmd.Parameters.AddWithValue("@Season", Combseason.Text);
                    cmd.Parameters.AddWithValue("@Style", Combstyle.Text);
                    cmd.Parameters.AddWithValue("@Pattern", Combpattern.Text);
                    cmd.Parameters.AddWithValue("@Size", textsize.Text);
                    cmd.Parameters.AddWithValue("@FabricType", Combfabrict.Text);
                    cmd.Parameters.AddWithValue("@MyNotes", textmynote.Text);
                    cmd.Parameters.AddWithValue("@ImagePath",
                        string.IsNullOrWhiteSpace(imagePath) ? (object)DBNull.Value : imagePath);
                    cmd.Parameters.AddWithValue("@ItemID", itemID);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }

            massage success = new massage(
                "Changes Saved Successfully!!",
                "Your clothing item has been updated successfully."
            );

            success.ShowDialog();

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btncancel_Click(object sender, EventArgs e)
        {
            this.Close();

        }

        private void btnuimage_Click(object sender, EventArgs e)
        {
      
            using (OpenFileDialog openFile = new OpenFileDialog())
            {
                openFile.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";

                if (openFile.ShowDialog() == DialogResult.OK)
                {
                    imagePath = openFile.FileName;

                    using (Image img = Image.FromFile(imagePath))
                    {
                        picbox2image.Image = new Bitmap(img);
                    }

                    picbox2image.SizeMode = PictureBoxSizeMode.Zoom;
                }
            }
        }
    }
    }


