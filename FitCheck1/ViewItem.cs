using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace FitCheck1
{
    public partial class ViewItem : Form
    {
        private int itemID;

        public ViewItem(int itemID)
        {
            InitializeComponent();

            this.itemID = itemID;
            btnedit.Click += btnedit_Click;
            LoadItemDetails();
            btnback.Click += btnback_Click;
        }
        private void LoadItemDetails()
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
                            labelitemnameresult.Text = reader["ItemName"].ToString();
                            labelcategoryresult.Text = reader["Category"].ToString();
                            labelcolorresult.Text = reader["Color"].ToString();
                            labelautumnresult.Text = reader["Season"].ToString();
                            labelstyleresult.Text = reader["style"].ToString();
                            labelpatternresult.Text = reader["Pattern"].ToString();
                            labelsizeresult.Text = reader["Size"].ToString();
                            labelfabrictyperesult.Text = reader["FabricType"].ToString();
                            labelmynoteresult.Text = reader["MyNotes"].ToString();

                            string imagePath = reader["ImagePath"] == DBNull.Value
                                ? ""
                                : reader["ImagePath"].ToString();

                            if (!string.IsNullOrWhiteSpace(imagePath) &&
                                File.Exists(imagePath))
                            {
                                using (Image img = Image.FromFile(imagePath))
                                {
                                    Picturebox.Image = new Bitmap(img);
                                }

                                Picturebox.SizeMode = PictureBoxSizeMode.Zoom;
                            }
                            else
                            {
                                Picturebox.Image = null;
                            }

                        }
                    }
                }
            }
        }
        private void btnedit_Click(object sender, EventArgs e)
        {
            EditItem editForm = new EditItem(itemID);

            if (editForm.ShowDialog() == DialogResult.OK)
            {
                LoadItemDetails();
            }
        }
       
        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void btnback_Click(object sender, EventArgs e)
        {
            this.Close();

        }
    }
}
