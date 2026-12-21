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
    // Add Item page: collects the details of a new clothing item from the user
    // and saves it through the ClothingItem class.
    public partial class AddItem : Form
    {
        private int userID;                 // the logged-in user who owns the new item
        private string imagePath = "";      // path of the image selected by the user

        public AddItem(int userID)
        {
            InitializeComponent();
            this.userID = userID;
        }

        // The empty handlers below are connected to controls by the designer.
        // They are not used, but must stay so the designer file still compiles.
        private void label9_Click(object sender, EventArgs e) { }
        private void textitem_Click(object sender, EventArgs e) { }
        private void Combcategory_Click(object sender, EventArgs e) { }
        private void textcolor_Click(object sender, EventArgs e) { }
        private void Combseason_Click(object sender, EventArgs e) { }
        private void Combstyle_Click(object sender, EventArgs e) { }
        private void Combpattern_Click(object sender, EventArgs e) { }
        private void textsize_Click(object sender, EventArgs e) { }
        private void Combfabrict_Click(object sender, EventArgs e) { }
        private void textmynote_Click(object sender, EventArgs e) { }

        // Cancel button: closes the page without saving
        private void btncancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // Save button: validates the input, then saves the item
        private void btnsave_Click(object sender, EventArgs e)
        {
            string itemName = textitem.Text.Trim();
            string category = Combcategory.Text.Trim();

            // Check required fields: name, category and image
            if (string.IsNullOrWhiteSpace(itemName) ||
                string.IsNullOrWhiteSpace(category) ||
                string.IsNullOrWhiteSpace(imagePath))
            {
                MessageForm msg = new MessageForm(
                    "Missing Information!!",
                    "Please enter the item name, select a category, and upload an image."
                );
                msg.ShowDialog();
                return;
            }

            try
            {
                // Create a ClothingItem object and fill it with the form values
                ClothingItem item = new ClothingItem();
                item.Category = category;
                item.ItemName = itemName;
                item.style = Combstyle.Text;
                item.Color = textcolor.Text;
                item.Size = textsize.Text;
                item.Pattern = Combpattern.Text;
                item.FabricType = Combfabrict.Text;
                item.Season = Combseason.Text;
                item.ImagePath = imagePath;
                item.MyNotes = textmynote.Text;
                item.UserID = userID;

                // The class runs the INSERT statement
                item.AddItem();
            }
            catch (Exception ex)
            {
                // The item was not saved: show the message and stop
                MessageBox.Show("Unable to save the clothing item.\n" + ex.Message);
                return;
            }

            // The item is saved. A notification failure must not look like a save failure.
            try
            {
                NotificationManager.AddNotification(
                    userID,
                    "Item Added",
                    "A new clothing item has been added to your wardrobe."
                );
            }
            catch (Exception)
            {
                // Ignore: the notification is not essential
            }

            MessageForm success = new MessageForm(
                "Item Added Successfully!!",
                "Your clothing item has been added successfully."
            );

            success.ShowDialog();
            this.Close();
        }

        // Upload button: lets the user choose an image and shows a preview
        private void btnuimage_Click(object sender, EventArgs e)
        {
            try
            {
                OpenFileDialog openFile = new OpenFileDialog();

                // Only image files are allowed
                openFile.Filter = "Image Files|*.jpg;*.jpeg;*.png";

                if (openFile.ShowDialog() == DialogResult.OK)
                {
                    // Load the image first: if the file is not a valid image this throws,
                    // and imagePath keeps its old value
                    Image selectedImage = Image.FromFile(openFile.FileName);

                    imagePath = openFile.FileName;

                    pibox1.Image = selectedImage;
                    pibox1.SizeMode = PictureBoxSizeMode.Zoom;

                    // Hide the placeholder icon and texts
                    pibox.Visible = false;
                    labluclothing.Visible = false;
                    lablt.Visible = false;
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