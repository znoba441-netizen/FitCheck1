using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.Data.SqlClient;

namespace FitCheck1
{
    // Represents the link between one outfit and one clothing item
    // (one row of the OutfitItems table).
    public class OutfitItem
    {
        // ---------- Attributes (columns of the OutfitItems table) ----------
        public int OutfitID;    // foreign key to Outfits
        public int ItemID;      // foreign key to ClothingItems

        // Links this item to its outfit. ItemPosition is the order of the item in the outfit.
        // Throws InvalidOperationException if the database operation fails.
        public void AddItem(int itemPosition)
        {
            try
            {
                DatabaseConnection db = new DatabaseConnection();

                using (SqlConnection con = db.GetConnection())
                {
                    string query = @"
            INSERT INTO OutfitItems (OutfitID, ItemID, ItemPosition)
            VALUES (@OutfitID, @ItemID, @ItemPosition)";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@OutfitID", OutfitID);
                        cmd.Parameters.AddWithValue("@ItemID", ItemID);
                        cmd.Parameters.AddWithValue("@ItemPosition", itemPosition);

                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new InvalidOperationException("Could not add the item to the outfit.", ex);
            }
        }

        // Removes the link between this item and its outfit
        // (the clothing item itself is not deleted).
        // Throws InvalidOperationException if the database operation fails.
        public void RemoveItem()
        {
            try
            {
                DatabaseConnection db = new DatabaseConnection();

                using (SqlConnection con = db.GetConnection())
                {
                    string query = @"
            DELETE FROM OutfitItems
            WHERE OutfitID = @OutfitID
            AND ItemID = @ItemID";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@OutfitID", OutfitID);
                        cmd.Parameters.AddWithValue("@ItemID", ItemID);

                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new InvalidOperationException("Could not remove the item from the outfit.", ex);
            }
        }

        // Returns the image path of the clothing item, or an empty string if not found.
        // Throws InvalidOperationException if the database operation fails.
        public string GetItemDetails()
        {
            try
            {
                DatabaseConnection db = new DatabaseConnection();

                using (SqlConnection con = db.GetConnection())
                {
                    string query = @"
            SELECT ImagePath
            FROM ClothingItems
            WHERE ItemID = @ItemID";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@ItemID", ItemID);

                        con.Open();

                        // ExecuteScalar returns the first column of the first row (or null)
                        object result = cmd.ExecuteScalar();

                        return result == null || result == DBNull.Value
                            ? ""
                            : result.ToString();
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new InvalidOperationException("Could not load the item details.", ex);
            }
        }
    }
}