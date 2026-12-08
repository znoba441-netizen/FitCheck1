using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;


namespace FitCheck1
{
    public partial class ClothingCard : UserControl
    {
        public ClothingCard()
        {
            InitializeComponent();

            btnview.Click += btnview_Click;
            btnedit.Click += btnedit_Click;

            // Connect the delete button
            CircleButtondelet.Click += CircleButtondelet_Click;
        }
        private int itemID;
        public event Action ItemDeleted;
        public event Action ItemUpdated;
        public void SetClothingData(

    int itemID,
    string itemName,
    string color,
    string category,
    string style,
    string imagePath)
        {
            this.itemID = itemID;

            lablitem_name.Text = itemName;
            lablcolor.Text = color;
            lablcategory.Text = category;
            lablstyle.Text = style;

            if (!string.IsNullOrEmpty(imagePath) && System.IO.File.Exists(imagePath))
            {
                using (Image img = Image.FromFile(imagePath))
                {
                    picbox1.Image = new Bitmap(img);
                }

                picbox1.SizeMode = PictureBoxSizeMode.Zoom;
            }
            else
            {
                picbox1.Image = null;
            }
        }
        private void DeleteClothingItem()
        {
            DatabaseConnection db = new DatabaseConnection();

            using (SqlConnection con = db.GetConnection())
            {
                string query = "DELETE FROM ClothingItems WHERE ItemID = @ItemID";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@ItemID", itemID);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        private void CircleButtondelet_Click(object sender, EventArgs e)
        {

            // Show delete confirmation message
            massage2 confirmMessage = new massage2(
                "Delete Clothing Item",
                "Are you sure you want to delete this clothing item from your wardrobe?"
            );

            if (confirmMessage.ShowDialog() == DialogResult.Yes)
            {
                DeleteClothingItem();

                // Show deletion success message
                massage success = new massage(
                    "Item Deleted Successfully!!",
                    "The clothing item has been removed from your wardrobe."
                );

                success.ShowDialog();

                // Notify Wardrobe to refresh the clothing list
                ItemDeleted?.Invoke();
            }
        }
        private void btnedit_Click(object sender, EventArgs e)
        {

            EditItem editForm = new EditItem(itemID);

            if (editForm.ShowDialog() == DialogResult.OK)
            {
                ItemUpdated?.Invoke();
            }
        }
            private void btnview_Click(object sender, EventArgs e)
        {
            ViewItem viewForm = new ViewItem(itemID);
            viewForm.ShowDialog();
        }
    }
    }
    
    



