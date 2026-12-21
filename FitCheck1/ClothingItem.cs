using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;

namespace FitCheck1
{
    // Represents one item in a user's wardrobe and handles
    // all database operations for the ClothingItems table.
    public class ClothingItem
    {
        // Attributes (one per column in the ClothingItems table)
        public int ItemID;
        public int UserID;          // owner of the item
        public string Category;
        public string ItemName;
        public string style;
        public string Color;
        public string Size;
        public string Pattern;
        public string FabricType;
        public string Season;
        public string ImagePath;
        public string MyNotes;

        // Association with OutfitItem (one item can appear in many outfits)
        public List<OutfitItem> OutfitItems { get; set; }
        = new List<OutfitItem>();

        public OutfitItem OutfitItem
        {
            get => default;
            set
            {
            }
        }

        // Inserts this item into the database (INSERT).
        // Throws InvalidOperationException if the database operation fails.
        public void AddItem()
        {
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
                        // Values are passed as parameters to prevent SQL injection
                        command.Parameters.AddWithValue("@Category", Category);
                        command.Parameters.AddWithValue("@ItemName", ItemName);
                        command.Parameters.AddWithValue("@Style", ToDbValue(style));
                        command.Parameters.AddWithValue("@Color", ToDbValue(Color));
                        command.Parameters.AddWithValue("@Size", ToDbValue(Size));
                        command.Parameters.AddWithValue("@Pattern", ToDbValue(Pattern));
                        command.Parameters.AddWithValue("@FabricType", ToDbValue(FabricType));
                        command.Parameters.AddWithValue("@Season", ToDbValue(Season));
                        command.Parameters.AddWithValue("@ImagePath", ImagePath);
                        command.Parameters.AddWithValue("@MyNotes", ToDbValue(MyNotes));
                        command.Parameters.AddWithValue("@UserID", UserID);

                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (SqlException ex)
            {
                // Wrap the database error so the form can show a clear message
                throw new InvalidOperationException("Could not add the clothing item.", ex);
            }
        }

        // Returns DBNull for empty text, otherwise the trimmed text
        private static object ToDbValue(string value)
        {
            return string.IsNullOrWhiteSpace(value) ? DBNull.Value : value.Trim();
        }

        // Updates this item in the database (UPDATE), matched by ItemID.
        // Throws InvalidOperationException if the database operation fails.
        public void EditItem()
        {
            try
            {
                DatabaseConnection db = new DatabaseConnection();

                using (SqlConnection con = db.GetConnection())
                {
                    string query = @"UPDATE ClothingItems
                         SET ItemName = @ItemName,
                             Category = @Category,
                             Color = @Color,
                             Season = @Season,
                             style = @Style,
                             Pattern = @Pattern,
                             Size = @Size,
                             FabricType = @FabricType,
                             MyNotes = @MyNotes,
                             ImagePath = @ImagePath
                         WHERE ItemID = @ItemID";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@ItemName", ItemName);
                        cmd.Parameters.AddWithValue("@Category", Category);
                        cmd.Parameters.AddWithValue("@Color", Color);
                        cmd.Parameters.AddWithValue("@Season", Season);
                        cmd.Parameters.AddWithValue("@Style", style);
                        cmd.Parameters.AddWithValue("@Pattern", Pattern);
                        cmd.Parameters.AddWithValue("@Size", Size);
                        cmd.Parameters.AddWithValue("@FabricType", FabricType);
                        cmd.Parameters.AddWithValue("@MyNotes", MyNotes);

                        // An empty image path is stored as NULL
                        cmd.Parameters.AddWithValue("@ImagePath",
                            string.IsNullOrWhiteSpace(ImagePath) ? (object)DBNull.Value : ImagePath);
                        cmd.Parameters.AddWithValue("@ItemID", ItemID);

                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new InvalidOperationException("Could not update the clothing item.", ex);
            }
        }

        // Deletes this item from the database (DELETE), matched by ItemID.
        // Call IsUsedInOutfit() first: an item that belongs to a saved outfit cannot be deleted.
        // Throws InvalidOperationException if the database operation fails.
        public void DeleteItem()
        {
            try
            {
                DatabaseConnection db = new DatabaseConnection();

                using (SqlConnection con = db.GetConnection())
                {
                    string query = "DELETE FROM ClothingItems WHERE ItemID = @ItemID";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@ItemID", ItemID);

                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new InvalidOperationException("Could not delete the clothing item.", ex);
            }
        }

        // Returns true if this item is part of at least one saved outfit.
        // Throws InvalidOperationException if the database operation fails.
        public bool IsUsedInOutfit()
        {
            try
            {
                DatabaseConnection db = new DatabaseConnection();

                using (SqlConnection con = db.GetConnection())
                {
                    string query = @"
            SELECT COUNT(*)
            FROM OutfitItems
            WHERE ItemID = @ItemID";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@ItemID", ItemID);

                        con.Open();

                        // COUNT(*) returns how many outfit rows use this item
                        int count = Convert.ToInt32(cmd.ExecuteScalar());

                        return count > 0;
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new InvalidOperationException("Could not check whether the item is used in an outfit.", ex);
            }
        }

        // Loads the details of this item from the database (SELECT)
        // and copies them into the fields of this object.
        // Throws InvalidOperationException if the database operation fails.
        public void ViewItemDetails()
        {
            try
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
                        cmd.Parameters.AddWithValue("@ItemID", ItemID);

                        con.Open();

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            // Read() is true when a row with this ItemID was found
                            if (reader.Read())
                            {
                                ItemName = reader["ItemName"].ToString();
                                Category = reader["Category"].ToString();
                                Color = reader["Color"].ToString();
                                Season = reader["Season"].ToString();
                                style = reader["style"].ToString();
                                Pattern = reader["Pattern"].ToString();
                                Size = reader["Size"].ToString();
                                FabricType = reader["FabricType"].ToString();
                                MyNotes = reader["MyNotes"].ToString();

                                // ImagePath can be NULL in the database
                                ImagePath = reader["ImagePath"] == DBNull.Value
                                    ? ""
                                    : reader["ImagePath"].ToString();
                            }
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new InvalidOperationException("Could not load the clothing item details.", ex);
            }
        }

        // Filters a table of items by the search text (name, colour, category or style).
        // Works in memory, so it does not use the database.
        // Empty text returns all items; no match returns an empty table with the same columns.
        public static DataTable SearchItem(DataTable items, string searchText)
        {
            // No search text: return all items
            if (string.IsNullOrWhiteSpace(searchText))
            {
                return items;
            }

            try
            {
                // Escape single quotes so the filter expression stays valid
                string safeText = searchText.Replace("'", "''");

                DataRow[] filteredRows = items.Select(
                    $"ItemName LIKE '%{safeText}%' OR " +
                    $"Color LIKE '%{safeText}%' OR " +
                    $"Category LIKE '%{safeText}%' OR " +
                    $"style LIKE '%{safeText}%'"
                );

                if (filteredRows.Length > 0)
                {
                    return filteredRows.CopyToDataTable();
                }
            }
            catch (EvaluateException)
            {
                // The search text contains characters the filter cannot use: treat as no match
            }
            catch (SyntaxErrorException)
            {
                // Same case: invalid filter expression, treat as no match
            }

            // No match: return an empty table with the same columns
            return items.Clone();
        }
    }
}