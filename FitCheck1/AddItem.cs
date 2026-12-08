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
    public partial class AddItem : Form
    {
        private int userID;

        public AddItem(int userID)
        {
            InitializeComponent();
            this.userID = userID;
        }
        private string imagePath = "";

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void textitem_Click(object sender, EventArgs e)
        {

        }

        private void Combcategory_Click(object sender, EventArgs e)
        {

        }

        private void textcolor_Click(object sender, EventArgs e)
        {

        }

        private void Combseason_Click(object sender, EventArgs e)
        {

        }

        private void Combstyle_Click(object sender, EventArgs e)
        {

        }

        private void Combpattern_Click(object sender, EventArgs e)
        {

        }

        private void textsize_Click(object sender, EventArgs e)
        {

        }

        private void Combfabrict_Click(object sender, EventArgs e)
        {

        }

        private void textmynote_Click(object sender, EventArgs e)
        {

        }

        private void btncancel_Click(object sender, EventArgs e)
        {
            this.Close();

        }

        private void btnsave_Click(object sender, EventArgs e)
        {
       
            string itemName = textitem.Text.Trim();
            string category = Combcategory.Text.Trim();

            // Check required fields
            if (string.IsNullOrWhiteSpace(itemName) ||
                string.IsNullOrWhiteSpace(category) ||
                string.IsNullOrWhiteSpace(imagePath))
            {
                massage msg = new massage(
                    "Missing Information!!",
                    "Please enter the item name, select a category, and upload an image."
                );
                msg.ShowDialog();
                return;
            }

            try
            {
                DatabaseConnection db = new DatabaseConnection();

                using (SqlConnection connection = db.GetConnection())
                {
                    connection.Open();

                    string query = @"
                INSERT INTO ClothingItems
                (Category, ItemName, style, Color, Size,
                 Pattern, FabricType, Season, ImagePath,
                 MyNotes, UserID)
                VALUES
                (@Category, @ItemName, @Style, @Color, @Size,
                 @Pattern, @FabricType, @Season, @ImagePath,
                 @MyNotes, @UserID)";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Category", category);
                        command.Parameters.AddWithValue("@ItemName", itemName);

                        command.Parameters.AddWithValue("@Style",
                            string.IsNullOrWhiteSpace(Combstyle.Text)
                            ? DBNull.Value : Combstyle.Text.Trim());

                        command.Parameters.AddWithValue("@Color",
                            string.IsNullOrWhiteSpace(textcolor.Text)
                            ? DBNull.Value : textcolor.Text.Trim());

                        command.Parameters.AddWithValue("@Size",
                            string.IsNullOrWhiteSpace(textsize.Text)
                            ? DBNull.Value : textsize.Text.Trim());

                        command.Parameters.AddWithValue("@Pattern",
                            string.IsNullOrWhiteSpace(Combpattern.Text)
                            ? DBNull.Value : Combpattern.Text.Trim());

                        command.Parameters.AddWithValue("@FabricType",
                            string.IsNullOrWhiteSpace(Combfabrict.Text)
                            ? DBNull.Value : Combfabrict.Text.Trim());

                        command.Parameters.AddWithValue("@Season",
                            string.IsNullOrWhiteSpace(Combseason.Text)
                            ? DBNull.Value : Combseason.Text.Trim());

                        command.Parameters.AddWithValue("@ImagePath", imagePath);

                        command.Parameters.AddWithValue("@MyNotes",
                            string.IsNullOrWhiteSpace(textmynote.Text)
                            ? DBNull.Value : textmynote.Text.Trim());

                        command.Parameters.AddWithValue("@UserID", userID);

                        command.ExecuteNonQuery();
                    }
                }

                massage success = new massage(
                    "Item Added Successfully!!",
                    "Your clothing item has been added successfully."
                );

                success.ShowDialog();
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to save the clothing item.\n" + ex.Message);
            }
        }
        

        private void btnuimage_Click(object sender, EventArgs e)
        {
       
            OpenFileDialog openFile = new OpenFileDialog();

            openFile.Filter = "Image Files|*.jpg;*.jpeg;*.png";

            if (openFile.ShowDialog() == DialogResult.OK)
            {
                imagePath = openFile.FileName;

                pibox1.Image = Image.FromFile(imagePath);
                pibox1.SizeMode = PictureBoxSizeMode.Zoom;

                pibox.Visible = false;
                labluclothing.Visible = false;
                lablt.Visible = false;
            }
        }
    }
    }
