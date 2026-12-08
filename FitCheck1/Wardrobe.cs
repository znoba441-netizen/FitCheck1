using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using Microsoft.Data.SqlClient;

namespace FitCheck1
{
    public partial class Wardrobe : Form
    {
        private int userID;

        public Wardrobe(int userID)
        {
            InitializeComponent();
            this.userID = userID;

            LoadClothingItems();
        }



        private DataTable GetClothingItems()
        {
            DataTable dt = new DataTable();

            DatabaseConnection db = new DatabaseConnection();

            using (SqlConnection con = db.GetConnection())
            {
                string query = @"SELECT ItemID, Category, ItemName, style,
                                Color, ImagePath
                         FROM ClothingItems
                         WHERE UserID = @UserID";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@UserID", userID);

                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        adapter.Fill(dt);
                    }
                }
            }

            return dt;
        }


        private void LoadClothingItems(string searchText = "")
        {
            DataTable dt = GetClothingItems();

            // Filter clothing items based on the search text
            if (!string.IsNullOrWhiteSpace(searchText))
            {
                DataRow[] filteredRows = dt.Select(
                    $"ItemName LIKE '%{searchText.Replace("'", "''")}%' OR " +
                    $"Color LIKE '%{searchText.Replace("'", "''")}%' OR " +
                    $"Category LIKE '%{searchText.Replace("'", "''")}%' OR " +
                    $"style LIKE '%{searchText.Replace("'", "''")}%'"
                );

                if (filteredRows.Length > 0)
                {
                    dt = filteredRows.CopyToDataTable();
                }
                else
                {
                    dt = dt.Clone();
                }
            }

            flowLayoutPanel1.Controls.Clear();

            // Show the no matching clothing panel when no items are found
            panelsearch.Visible = dt.Rows.Count == 0;

            foreach (DataRow row in dt.Rows)
            {
                ClothingCard card = new ClothingCard();

                card.SetClothingData(
                    Convert.ToInt32(row["ItemID"]),
                    row["ItemName"].ToString(),
                    row["Color"].ToString(),
                    row["Category"].ToString(),
                    row["style"].ToString(),
                    row["ImagePath"].ToString()
                );

                card.ItemDeleted += RefreshClothingItems;
                card.ItemUpdated += RefreshClothingItems;

                flowLayoutPanel1.Controls.Add(card);
            }
        }
        private void RefreshClothingItems()
        {
            LoadClothingItems(textboxsearch.Text);
        }




        private void Wardrobe_Load(object sender, EventArgs e)
        {

        }

        private void guna2TextBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void guna2TextBox1_Click(object sender, EventArgs e)
        {

        }

        private void guna2TextBox1_Enter(object sender, EventArgs e)
        {


        }

        private void guna2TextBox1_Leave(object sender, EventArgs e)
        {

        }


        private void button8_Click(object sender, EventArgs e)
        {

        }


        private void btndashboard_Click_1(object sender, EventArgs e)
        {

            Dashboard dashboard = new Dashboard(userID);
            dashboard.Show();
            this.Hide();


        }

        private void btnsaved_outfit_Click(object sender, EventArgs e)
        {
            SavedOutfits saved_outfit = new SavedOutfits(userID);
            saved_outfit.Show();
            this.Hide();
        }

        private void btnwardrobe_Click(object sender, EventArgs e)
        {
            Wardrobe wardrobe = new Wardrobe(userID);
            wardrobe.Show();
            this.Hide();
        }

        private void btnoutfit_builder_Click(object sender, EventArgs e)
        {
            Outfit_Builder outfit_builder = new Outfit_Builder(userID);
            outfit_builder.Show();
            this.Hide();
        }

        private void btnfitcheck_analysis_Click(object sender, EventArgs e)
        {
            FitCheckAnalysis fitcheck_analysis = new FitCheckAnalysis();
            fitcheck_analysis.Show();
            this.Hide();

        }

        private void btnfavorite_outfit_Click(object sender, EventArgs e)
        {
            FavoritOutfit favorit_outfit = new FavoritOutfit();
            favorit_outfit.Show();
            this.Hide();
        }

        private void btnsettings_Click(object sender, EventArgs e)
        {
            Settings settings = new Settings();
            settings.Show();
            this.Hide();
        }

        private void btnlogout_Click(object sender, EventArgs e)
        {

            massage2 msg = new massage2(
                "Logout",
                "Are you sure you want to log out of your account?"
            );

            msg.ShowDialog();

            if (msg.DialogResult == DialogResult.Yes)
            {
                Login login = new Login();
                login.Show();
                this.Close();
            }
        }

        private void Wardrobe_Click(object sender, EventArgs e)
        {

        }

        private void btnadd_Click(object sender, EventArgs e)
        {


            AddItem addItem = new AddItem(userID);
            addItem.ShowDialog();

            // Refresh clothing items after adding a new item
            LoadClothingItems();
        }


        private void pneal2category_Paint(object sender, PaintEventArgs e)
        {

        }

        private void CircleButtondelet_Click(object sender, EventArgs e)
        {

        }

        private void btnsearch_Click(object sender, EventArgs e)
        {
            LoadClothingItems(textboxsearch.Text.Trim());
        }
    }
}
