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
    // A window that shows the user's clothing items with check boxes.
    // The calling form (EditOutfit) reads the chosen items from SelectedItemIDs.
    public partial class SelectClothingItems : Form
    {
        // IDs of the items the user selected.
        // The calling form can read it, but only this form can change it (private set).
        public List<int> SelectedItemIDs { get; private set; } = new List<int>();

        // ---------- Attributes ----------
        private int userID;     // the logged-in user

        public SelectClothingItems(int userID)
        {
            InitializeComponent();

            this.userID = userID;
        }

        // Collects the checked items and closes the window with DialogResult.OK
        private void btnaddselected_Click_1(object sender, EventArgs e)
        {
            SelectedItemIDs.Clear();

            // Go through every card and its controls to find the checked check boxes
            foreach (Control card in flowLayoutPanel1.Controls)
            {
                foreach (Control control in card.Controls)
                {
                    if (control is Guna.UI2.WinForms.Guna2CheckBox checkBox
                        && checkBox.Checked
                        && checkBox.Tag != null)
                    {
                        // Tag stores the item ID
                        SelectedItemIDs.Add(Convert.ToInt32(checkBox.Tag));
                    }
                }
            }

            // Check if any item was selected
            if (SelectedItemIDs.Count == 0)
            {
                MessageForm error = new MessageForm(
                    "No Items Selected!!",
                    "Please select at least one clothing item for your outfit"
                );

                error.ShowDialog();
                return;
            }

            // Show success message
            MessageForm success = new MessageForm(
                "Item Added Successfully!!",
                "The clothing item has been added to your outfit successfully"
            );

            success.ShowDialog();

            // OK tells the calling form that items were selected
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        // Reads the user's clothing items from the database
        private DataTable GetClothingItems()
        {
            DatabaseConnection db = new DatabaseConnection();

            using (SqlConnection con = db.GetConnection())
            {
                string query = @"
            SELECT ItemID, ItemName, Color, Category, style, ImagePath
            FROM ClothingItems
            WHERE UserID = @UserID";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@UserID", userID);

                    // The adapter opens and closes the connection by itself
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        return dt;
                    }
                }
            }
        }

        // Builds one card for every clothing item (image, details and a check box)
        private void LoadClothingItems()
        {
            try
            {
                flowLayoutPanel1.Controls.Clear();

                DataTable dt = GetClothingItems();

                foreach (DataRow row in dt.Rows)
                {
                    int itemID = Convert.ToInt32(row["ItemID"]);

                    // Create the card using the design template (Panelmain)
                    Guna.UI2.WinForms.Guna2Panel card =
                        new Guna.UI2.WinForms.Guna2Panel();

                    card.Size = Panelmain.Size;
                    card.BorderRadius = Panelmain.BorderRadius;
                    card.FillColor = Panelmain.FillColor;
                    card.Margin = Panelmain.Margin;

                    // Create the image panel
                    Guna.UI2.WinForms.Guna2Panel imagePanel =
                        new Guna.UI2.WinForms.Guna2Panel();

                    imagePanel.Size = Panelpic.Size;
                    imagePanel.Location = Panelpic.Location;
                    imagePanel.BorderRadius = Panelpic.BorderRadius;
                    imagePanel.FillColor = Panelpic.FillColor;

                    // Create the picture box
                    Guna.UI2.WinForms.Guna2PictureBox picture =
                        new Guna.UI2.WinForms.Guna2PictureBox();

                    picture.Size = picbox.Size;
                    picture.Location = picbox.Location;
                    picture.SizeMode = picbox.SizeMode;

                    // Load the clothing image only if the file still exists
                    string imagePath = row["ImagePath"].ToString();

                    if (!string.IsNullOrWhiteSpace(imagePath) && File.Exists(imagePath))
                    {
                        try
                        {
                            // Copy into a Bitmap so the image file is not locked
                            using (Image img = Image.FromFile(imagePath))
                            {
                                picture.Image = new Bitmap(img);
                            }
                        }
                        catch (OutOfMemoryException)
                        {
                            // The file is not a valid image: show the card without an image
                        }
                    }

                    imagePanel.Controls.Add(picture);
                    card.Controls.Add(imagePanel);

                    // Create the item name label
                    Label nameLabel = new Label();
                    nameLabel.Text = row["ItemName"].ToString();
                    nameLabel.Location = labelnameitem.Location;
                    nameLabel.Size = labelnameitem.Size;
                    nameLabel.Font = labelnameitem.Font;
                    nameLabel.ForeColor = labelnameitem.ForeColor;

                    card.Controls.Add(nameLabel);

                    // Create the color label
                    Label colorLabel = new Label();
                    colorLabel.Text = row["Color"].ToString();
                    colorLabel.Location = Panelcolor.Location;
                    colorLabel.Size = Panelcolor.Size;
                    colorLabel.Font = labelcolor.Font;
                    colorLabel.ForeColor = labelcolor.ForeColor;

                    card.Controls.Add(colorLabel);

                    // Create the category label
                    Label categoryLabel = new Label();
                    categoryLabel.Text = row["Category"].ToString();
                    categoryLabel.Location = Panelcategory.Location;
                    categoryLabel.Size = Panelcategory.Size;
                    categoryLabel.Font = labelcategory.Font;
                    categoryLabel.ForeColor = labelcategory.ForeColor;

                    card.Controls.Add(categoryLabel);

                    // Create the style label
                    Label styleLabel = new Label();
                    styleLabel.Text = row["style"].ToString();
                    styleLabel.Location = Panelstyle.Location;
                    styleLabel.Size = Panelstyle.Size;
                    styleLabel.Font = labelstyle.Font;
                    styleLabel.ForeColor = labelstyle.ForeColor;

                    card.Controls.Add(styleLabel);

                    // Create the CheckBox (Tag stores the item ID)
                    Guna.UI2.WinForms.Guna2CheckBox checkBox =
                        new Guna.UI2.WinForms.Guna2CheckBox();

                    checkBox.Text = CheckBox1.Text;
                    checkBox.Location = CheckBox1.Location;
                    checkBox.Size = CheckBox1.Size;
                    checkBox.CheckedState = CheckBox1.CheckedState;
                    checkBox.UncheckedState = CheckBox1.UncheckedState;
                    checkBox.Tag = itemID;

                    card.Controls.Add(checkBox);

                    // Add the card to the FlowLayoutPanel
                    flowLayoutPanel1.Controls.Add(card);
                }
            }
            catch (SqlException)
            {
                MessageBox.Show("Could not load your clothing items. Please try again.");
            }
        }

        // Prepares the layout and loads the items when the window opens
        private void SelectClothingItems_Load(object sender, EventArgs e)
        {
            // Panelmain is only a design template for the cards, so it is hidden
            Panelmain.Visible = false;

            flowLayoutPanel1.Visible = true;
            flowLayoutPanel1.AutoScroll = true;
            flowLayoutPanel1.WrapContents = true;
            flowLayoutPanel1.BringToFront();

            LoadClothingItems();
        }

        // Cancel button: closes the window without selecting anything
        private void btncancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}