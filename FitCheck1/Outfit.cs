using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.Data.SqlClient;

namespace FitCheck1
{
    // Represents a saved outfit and handles the database operations for the
    // Outfits and OutfitItems tables. An outfit is a list of clothing items.
    public class Outfit
    {
        // ---------- Attributes (columns of the Outfits table) ----------
        public int OutfitID;
        public int UserID;              // owner of the outfit
        public string OutfitName;
        public bool IsFavorite;
        public string Occasion;
        public string Style;
        public string Season;

        // ---------- Properties (associations from the class diagram) ----------
        public List<OutfitItem> OutfitItems { get; set; }
    = new List<OutfitItem>();

        public List<FitCheckAnalysis> FitcheckAnalyses { get; set; }
            = new List<FitCheckAnalysis>();

        // IDs of the clothing items in this outfit, in display order
        public List<int> ItemIDs { get; set; } = new List<int>();

        public OutfitItem OutfitItem
        {
            get => default;
            set
            {
            }
        }

        internal FitcheckAnalysis1 FitcheckAnalysis1
        {
            get => default;
            set
            {
            }
        }

        public ClothingItem ClothingItem
        {
            get => default;
            set
            {
            }
        }

        // Saves the changes: updates the outfit details and replaces its items
        // in one transaction (all statements succeed together or are all cancelled).
        // Throws InvalidOperationException if the database operation fails.
        public void EditOutfit()
        {
            try
            {
                DatabaseConnection db = new DatabaseConnection();

                using (SqlConnection con = db.GetConnection())
                {
                    con.Open();

                    using (SqlTransaction transaction = con.BeginTransaction())
                    {
                        try
                        {
                            // 1. Update the outfit details
                            string updateQuery = @"
                    UPDATE Outfits
                    SET OutfitName = @OutfitName,
                        Occasion = @Occasion,
                        Style = @Style,
                        Season = @Season
                    WHERE OutfitID = @OutfitID";

                            using (SqlCommand cmd = new SqlCommand(updateQuery, con, transaction))
                            {
                                cmd.Parameters.AddWithValue("@OutfitName", OutfitName);
                                cmd.Parameters.AddWithValue("@Occasion", Occasion);
                                cmd.Parameters.AddWithValue("@Style", Style);
                                cmd.Parameters.AddWithValue("@Season", Season);
                                cmd.Parameters.AddWithValue("@OutfitID", OutfitID);
                                cmd.ExecuteNonQuery();
                            }

                            // 2. Delete the old items of the outfit
                            string deleteQuery = @"
                    DELETE FROM OutfitItems
                    WHERE OutfitID = @OutfitID";

                            using (SqlCommand cmd = new SqlCommand(deleteQuery, con, transaction))
                            {
                                cmd.Parameters.AddWithValue("@OutfitID", OutfitID);
                                cmd.ExecuteNonQuery();
                            }

                            // 3. Insert the new items; the index is stored as ItemPosition
                            string insertQuery = @"
                    INSERT INTO OutfitItems (OutfitID, ItemID, ItemPosition)
                    VALUES (@OutfitID, @ItemID, @ItemPosition)";

                            for (int i = 0; i < ItemIDs.Count; i++)
                            {
                                using (SqlCommand cmd = new SqlCommand(insertQuery, con, transaction))
                                {
                                    cmd.Parameters.AddWithValue("@OutfitID", OutfitID);
                                    cmd.Parameters.AddWithValue("@ItemID", ItemIDs[i]);
                                    cmd.Parameters.AddWithValue("@ItemPosition", i);
                                    cmd.ExecuteNonQuery();
                                }
                            }

                            // Everything worked: save the changes permanently
                            transaction.Commit();
                        }
                        catch
                        {
                            // Something failed: undo all the changes of this transaction
                            transaction.Rollback();
                            throw;
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new InvalidOperationException("Could not save the changes to the outfit.", ex);
            }
        }

        // Deletes the outfit and its items in one transaction.
        // The items are deleted first because OutfitItems has a foreign key to Outfits.
        // Uses OutfitID and UserID of this object.
        // Throws InvalidOperationException if the database operation fails.
        public void RemoveOutfit()
        {
            try
            {
                DatabaseConnection db = new DatabaseConnection();

                using (SqlConnection con = db.GetConnection())
                {
                    con.Open();

                    using (SqlTransaction transaction = con.BeginTransaction())
                    {
                        try
                        {
                            // 1. Delete the items of the outfit
                            string deleteItems = @"
                    DELETE FROM OutfitItems
                    WHERE OutfitID = @OutfitID";

                            using (SqlCommand cmd = new SqlCommand(deleteItems, con, transaction))
                            {
                                cmd.Parameters.AddWithValue("@OutfitID", OutfitID);
                                cmd.ExecuteNonQuery();
                            }

                            // 2. Delete the outfit itself (only if it belongs to this user)
                            string deleteOutfit = @"
                    DELETE FROM Outfits
                    WHERE OutfitID = @OutfitID
                    AND UserID = @UserID";

                            using (SqlCommand cmd = new SqlCommand(deleteOutfit, con, transaction))
                            {
                                cmd.Parameters.AddWithValue("@OutfitID", OutfitID);
                                cmd.Parameters.AddWithValue("@UserID", UserID);
                                cmd.ExecuteNonQuery();
                            }

                            transaction.Commit();
                        }
                        catch
                        {
                            transaction.Rollback();
                            throw;
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new InvalidOperationException("Could not delete the outfit.", ex);
            }
        }

        // Saves the outfit and its items in one transaction.
        // itemIDs are in the order the user selected them (the index is stored as ItemPosition).
        // Sets OutfitID to the new ID of the outfit.
        // Throws InvalidOperationException if the database operation fails.
        public void SaveOutfit(List<int> itemIDs)
        {
            try
            {
                DatabaseConnection db = new DatabaseConnection();

                using (SqlConnection con = db.GetConnection())
                {
                    con.Open();

                    using (SqlTransaction transaction = con.BeginTransaction())
                    {
                        try
                        {
                            // 1. Insert the outfit and read its new ID (SCOPE_IDENTITY)
                            string outfitQuery = @"
                    INSERT INTO Outfits
                    (OutfitName, IsFavorite, Occasion, Style, Season, UserID)
                    VALUES
                    (@OutfitName, @IsFavorite, @Occasion, @Style, @Season, @UserID);

                    SELECT CAST(SCOPE_IDENTITY() AS INT);";

                            using (SqlCommand cmd = new SqlCommand(outfitQuery, con, transaction))
                            {
                                cmd.Parameters.AddWithValue("@OutfitName", OutfitName);
                                cmd.Parameters.AddWithValue("@IsFavorite", IsFavorite);
                                cmd.Parameters.AddWithValue("@Occasion", Occasion);
                                cmd.Parameters.AddWithValue("@Style", Style);
                                cmd.Parameters.AddWithValue("@Season", Season);
                                cmd.Parameters.AddWithValue("@UserID", UserID);

                                OutfitID = (int)cmd.ExecuteScalar();
                            }

                            // 2. Insert each item with its position in the outfit
                            string itemQuery = @"
                    INSERT INTO OutfitItems (OutfitID, ItemID, ItemPosition)
                    VALUES (@OutfitID, @ItemID, @ItemPosition)";

                            for (int i = 0; i < itemIDs.Count; i++)
                            {
                                using (SqlCommand cmd = new SqlCommand(itemQuery, con, transaction))
                                {
                                    cmd.Parameters.AddWithValue("@OutfitID", OutfitID);
                                    cmd.Parameters.AddWithValue("@ItemID", itemIDs[i]);
                                    cmd.Parameters.AddWithValue("@ItemPosition", i);

                                    cmd.ExecuteNonQuery();
                                }
                            }

                            // Everything worked: save permanently
                            transaction.Commit();
                        }
                        catch
                        {
                            // Something failed: an outfit is never saved without its items
                            transaction.Rollback();
                            throw;
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new InvalidOperationException("Could not save the outfit.", ex);
            }
        }

        // Loads the outfit details by OutfitID into the fields of this object.
        // Returns false if the outfit does not exist.
        // Throws InvalidOperationException if the database operation fails.
        public bool ViewOutfit()
        {
            try
            {
                DatabaseConnection db = new DatabaseConnection();

                using (SqlConnection con = db.GetConnection())
                {
                    string query = @"
            SELECT OutfitName, Style, Occasion, Season
            FROM Outfits
            WHERE OutfitID = @OutfitID";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@OutfitID", OutfitID);

                        con.Open();

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            // No row means the outfit does not exist
                            if (!reader.Read())
                            {
                                return false;
                            }

                            OutfitName = reader["OutfitName"].ToString();
                            Style = reader["Style"].ToString();
                            Occasion = reader["Occasion"].ToString();
                            Season = reader["Season"].ToString();

                            return true;
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new InvalidOperationException("Could not load the outfit.", ex);
            }
        }

        // Sets the favorite status of this outfit (true = favorite, false = not favorite).
        // Throws InvalidOperationException if the database operation fails.
        public void AddToFavorites(bool isFavorite)
        {
            try
            {
                DatabaseConnection db = new DatabaseConnection();

                using (SqlConnection con = db.GetConnection())
                {
                    string query = @"
            UPDATE Outfits
            SET IsFavorite = @IsFavorite
            WHERE OutfitID = @OutfitID
            AND UserID = @UserID";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@IsFavorite", isFavorite);
                        cmd.Parameters.AddWithValue("@OutfitID", OutfitID);
                        cmd.Parameters.AddWithValue("@UserID", UserID);

                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                // Update the object only after the database was updated
                IsFavorite = isFavorite;
            }
            catch (SqlException ex)
            {
                throw new InvalidOperationException("Could not update the favorite status.", ex);
            }
        }

        // Removes the item at the given position (in memory only).
        // Returns false if the index is invalid. The change is saved by EditOutfit().
        public bool RemoveClothingItem(int index)
        {
            if (index < 0 || index >= ItemIDs.Count)
            {
                return false;
            }

            ItemIDs.RemoveAt(index);
            return true;
        }

        // Adds an item to the outfit (in memory only).
        // Returns false if it is already there. The change is saved by EditOutfit().
        public bool AddClothingItem(int itemID)
        {
            if (ItemIDs.Contains(itemID))
            {
                return false;
            }

            ItemIDs.Add(itemID);
            return true;
        }
    }
}