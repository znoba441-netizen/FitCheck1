using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace FitCheck1
{
    // View Item page: shows the details of one clothing item (read only).
    // The data is loaded through the ClothingItem class.
    public partial class ViewItem : Form
    {
        private int itemID;     // the item being viewed

        public ViewItem(int itemID)
        {
            InitializeComponent();

            this.itemID = itemID;
            btnedit.Click += btnedit_Click;
            LoadItemDetails();
            btnback.Click += btnback_Click;
        }

        // Loads the item from the database and shows it on the page
        private void LoadItemDetails()
        {
            try
            {
                // The class runs the SELECT and fills its fields
                ClothingItem item = new ClothingItem();
                item.ItemID = itemID;
                item.ViewItemDetails();

                labelitemnameresult.Text = item.ItemName;
                labelcategoryresult.Text = item.Category;
                labelcolorresult.Text = item.Color;
                labelautumnresult.Text = item.Season;
                labelstyleresult.Text = item.style;
                labelpatternresult.Text = item.Pattern;
                labelsizeresult.Text = item.Size;
                labelfabrictyperesult.Text = item.FabricType;
                labelmynoteresult.Text = item.MyNotes;

                string imagePath = item.ImagePath;

                // Show the image only if the file still exists
                if (!string.IsNullOrWhiteSpace(imagePath) && File.Exists(imagePath))
                {
                    // Copy into a Bitmap so the file is not locked by the form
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
            catch (Exception ex)
            {
                // The page still opens, but tell the user the data could not be loaded
                MessageBox.Show("Unable to load the clothing item.\n" + ex.Message);
            }
        }

        // Edit button: opens the Edit Item page and refreshes this page if the user saved
        private void btnedit_Click(object sender, EventArgs e)
        {
            EditItem editForm = new EditItem(itemID);

            if (editForm.ShowDialog() == DialogResult.OK)
            {
                LoadItemDetails();
            }
        }

        // Not used: connected to labels by the designer
        private void label3_Click(object sender, EventArgs e)
        {
        }

        private void label6_Click(object sender, EventArgs e)
        {
        }

        // Back button: closes this page
        private void btnback_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}