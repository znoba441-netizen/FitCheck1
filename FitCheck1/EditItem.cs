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
    // Edit Item page: shows the details of one clothing item,
    // lets the user change them, and saves through the ClothingItem class.
    public partial class EditItem : Form
    {
        private int itemID;                 // the item being edited
        private string imagePath = "";      // current image path of the item

        public EditItem(int itemID)
        {
            InitializeComponent();
            this.itemID = itemID;

            LoadItemData();

            btncancel.Click += btncancel_Click;
        }

        // Loads the item from the database and shows it in the form fields
        private void LoadItemData()
        {
            try
            {
                // The class runs the SELECT and fills its fields
                ClothingItem item = new ClothingItem();
                item.ItemID = itemID;
                item.ViewItemDetails();

                textitem.Text = item.ItemName;
                Combcategory.Text = item.Category;
                textcolor.Text = item.Color;
                Combseason.Text = item.Season;
                Combstyle.Text = item.style;
                Combpattern.Text = item.Pattern;
                textsize.Text = item.Size;
                Combfabrict.Text = item.FabricType;
                textmynote.Text = item.MyNotes;

                imagePath = item.ImagePath ?? "";

                // Show the image only if the file still exists
                if (!string.IsNullOrWhiteSpace(imagePath) && File.Exists(imagePath))
                {
                    // Copy into a Bitmap so the file is not locked by the form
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
            catch (Exception ex)
            {
                // The form still opens, but tell the user the data could not be loaded
                MessageBox.Show("Unable to load the clothing item.\n" + ex.Message);
            }
        }

        // Not used: connected to a control by the designer
        private void guna2Button3_Click(object sender, EventArgs e)
        {
        }

        // Save button: sends the changes to the ClothingItem class
        private void btnsave_Click(object sender, EventArgs e)
        {
            try
            {
                // Create a ClothingItem object and fill it with the form values
                ClothingItem item = new ClothingItem();
                item.ItemID = itemID;
                item.ItemName = textitem.Text;
                item.Category = Combcategory.Text;
                item.Color = textcolor.Text;
                item.Season = Combseason.Text;
                item.style = Combstyle.Text;
                item.Pattern = Combpattern.Text;
                item.Size = textsize.Text;
                item.FabricType = Combfabrict.Text;
                item.MyNotes = textmynote.Text;
                item.ImagePath = imagePath;

                // The class runs the UPDATE statement
                item.EditItem();

                MessageForm success = new MessageForm(
                    "Changes Saved Successfully!!",
                    "Your clothing item has been updated successfully."
                );

                success.ShowDialog();

                // Tell the page that opened this one that the save worked
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                // Nothing was saved: keep the page open so the user can try again
                MessageBox.Show("Unable to save the changes.\n" + ex.Message);
            }
        }

        // Cancel button: closes the page without saving
        private void btncancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // Upload button: lets the user choose a new image and shows a preview
        private void btnuimage_Click(object sender, EventArgs e)
        {
            try
            {
                using (OpenFileDialog openFile = new OpenFileDialog())
                {
                    openFile.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";

                    if (openFile.ShowDialog() == DialogResult.OK)
                    {
                        // Load the preview first: if the file is not a valid image this
                        // throws, and imagePath keeps its old value
                        using (Image img = Image.FromFile(openFile.FileName))
                        {
                            picbox2image.Image = new Bitmap(img);
                        }

                        imagePath = openFile.FileName;

                        picbox2image.SizeMode = PictureBoxSizeMode.Zoom;
                    }
                }
            }
            catch (OutOfMemoryException)
            {
                // Image.FromFile throws this when the file is not a valid image
                MessageBox.Show("The selected file is not a valid image.");
            }
            catch (IOException)
            {
                MessageBox.Show("The image file could not be read.");
            }
        }
    }
}