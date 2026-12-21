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
    // A reusable card (UserControl) that shows one clothing item in the wardrobe.
    // It has buttons to view, edit and delete the item. It tells the Wardrobe
    // form about changes through the events ItemDeleted and ItemUpdated.
    public partial class ClothingCard : UserControl
    {
        // ---------- Attributes ----------
        private int userID;     // the logged-in user
        private int itemID;     // the clothing item shown on this card

        // ---------- Events (signals sent to the Wardrobe form) ----------
        public event Action ItemDeleted;    // raised after the item is deleted
        public event Action ItemUpdated;    // raised after the item is edited

        public ClothingCard(int userID)
        {
            InitializeComponent();
            this.userID = userID;

            // Connect the buttons to their click handlers
            btnview.Click += btnview_Click;
            btnedit.Click += btnedit_Click;

            // Connect the delete button
            CircleButtondelet_Click_Connect();
        }

        // Connects the delete button (kept as a small method so the constructor stays clear)
        private void CircleButtondelet_Click_Connect()
        {
            CircleButtondelet.Click += CircleButtondelet_Click;
        }

        // Fills the card with the data of one clothing item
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

            // Show the image only if the file still exists
            if (!string.IsNullOrEmpty(imagePath) && System.IO.File.Exists(imagePath))
            {
                try
                {
                    // Copy into a Bitmap so the image file is not locked
                    using (Image img = Image.FromFile(imagePath))
                    {
                        picbox1.Image = new Bitmap(img);
                    }

                    picbox1.SizeMode = PictureBoxSizeMode.Zoom;
                }
                catch (OutOfMemoryException)
                {
                    // The file is not a valid image: show the card without an image
                    picbox1.Image = null;
                }
            }
            else
            {
                picbox1.Image = null;
            }
        }

        // Deletes the item after checking that it is not used in an outfit
        // and after the user confirms.
        private void CircleButtondelet_Click(object sender, EventArgs e)
        {
            ClothingItem item = new ClothingItem();
            item.ItemID = itemID;

            // 1. Check whether the item is used in a saved outfit
            try
            {
                if (item.IsUsedInOutfit())
                {
                    MessageForm msg = new MessageForm(
                        "Cannot Delete Item!!",
                        "This clothing item is used in a saved outfit. Please remove it from the outfit first."
                    );

                    msg.ShowDialog();
                    return;
                }
            }
            catch (InvalidOperationException)
            {
                // Thrown by ClothingItem.IsUsedInOutfit() when the database fails
                MessageBox.Show("Could not check the clothing item. Please try again.");
                return;
            }

            // 2. Show delete confirmation message
            ConfirmMessageForm confirmMessage = new ConfirmMessageForm(
                "Delete Clothing Item",
                "Are you sure you want to delete this clothing item from your wardrobe?"
            );

            if (confirmMessage.ShowDialog() == DialogResult.Yes)
            {
                // 3. Delete the item
                try
                {
                    item.DeleteItem();
                }
                catch (InvalidOperationException)
                {
                    // Thrown by ClothingItem.DeleteItem() when the database fails
                    MessageBox.Show("Could not delete the clothing item. Please try again.");
                    return;
                }

                // 4. Add notification only after successful deletion.
                // Separate try/catch: the item is already deleted, so a notification
                // problem must not look like a delete problem.
                try
                {
                    NotificationManager.AddNotification(
                        userID,
                        "Item Deleted",
                        "A clothing item has been removed from your wardrobe."
                    );
                }
                catch (Exception)
                {
                    // Ignore: the item was deleted
                }

                MessageForm success = new MessageForm(
                    "Item Deleted Successfully!!",
                    "The clothing item has been removed from your wardrobe."
                );

                success.ShowDialog();

                // 5. Tell the Wardrobe form to refresh its list
                ItemDeleted?.Invoke();
            }
        }

        // Opens the Edit form; if the item was saved, tells the Wardrobe to refresh
        private void btnedit_Click(object sender, EventArgs e)
        {
            try
            {
                EditItem editForm = new EditItem(itemID);

                if (editForm.ShowDialog() == DialogResult.OK)
                {
                    ItemUpdated?.Invoke();
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Could not open the edit page. Please try again.");
            }
        }

        // Opens the View form that shows all the details of the item
        private void btnview_Click(object sender, EventArgs e)
        {
            try
            {
                ViewItem viewForm = new ViewItem(itemID);
                viewForm.ShowDialog();
            }
            catch (Exception)
            {
                MessageBox.Show("Could not open the item details. Please try again.");
            }
        }
    }
}