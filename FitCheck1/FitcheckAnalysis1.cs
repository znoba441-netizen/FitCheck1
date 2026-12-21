using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace FitCheck1
{
    // Analyses an outfit using simple rules (colour, style, season, completeness),
    // gives a score out of 100 and suggestions, and saves the analysis in the database.
    public class FitcheckAnalysis1
    {
        // ---------- Attributes (columns of the FitcheckAnalyses table) ----------
        public int AnalysisID;
        public int OutfitID;
        public string Suggestions;
        public string AnalysisResult;

        // The outfit that is analysed (association from the class diagram)
        public Outfit Outfit { get; set; }

        // ---------- Constants (no magic numbers) ----------
        private const int PointsPerRule = 25;     // 4 rules x 25 points = 100
        private const int MaxSuggestions = 4;     // number of suggested items shown

        // Colours that go with almost everything
        private static readonly HashSet<string> NeutralColors = new HashSet<string>
        {
            "black", "white", "gray", "grey",
            "beige", "cream", "ivory",
            "brown", "navy", "silver", "gold"
        };

        // One clothing item as seen by the analysis
        public class AnalysisItem
        {
            public int ItemID { get; set; }
            public string Category { get; set; }
            public string Color { get; set; }
            public string Style { get; set; }
            public string Season { get; set; }
        }

        // The outcome of one analysis
        public class AnalysisReport
        {
            public bool ColorMatched { get; set; }
            public bool StyleMatched { get; set; }
            public bool SeasonMatched { get; set; }
            public bool IsComplete { get; set; }

            public string ColorMessage { get; set; }
            public string StyleMessage { get; set; }
            public string SeasonMessage { get; set; }
            public string CompletenessMessage { get; set; }

            public string Tip { get; set; }
            public int Score { get; set; }
        }

        // Makes text comparable: removes spaces, lower case, null becomes empty
        private static string Normalize(string value)
        {
            return (value ?? "").Trim().ToLowerInvariant();
        }

        // True when the colours go together: one colour, all neutral, or at most one non-neutral.
        public static bool CheckColorCoordination(List<string> colors)
        {
            // No colours to check
            if (colors == null)
                return false;

            // Clean the list: normalise, remove empty values and duplicates
            List<string> clean = colors
                .Select(Normalize)
                .Where(c => c != "")
                .Distinct()
                .ToList();

            if (clean.Count == 0)
                return false;

            // A single colour always matches
            if (clean.Count == 1)
                return true;

            // All colours are neutral
            if (clean.All(c => NeutralColors.Contains(c)))
                return true;

            // Only one colour is allowed to be non-neutral
            int nonNeutralCount = clean.Count(c => !NeutralColors.Contains(c));

            return nonNeutralCount <= 1;
        }

        // True when a style is selected and every item has that style.
        public static bool CheckStyleMatching(List<string> styles, string outfitStyle)
        {
            if (styles == null)
                return false;

            string selectedStyle = Normalize(outfitStyle);

            return selectedStyle != "" &&
                   styles.Select(Normalize).Where(s => s != "").All(s => s == selectedStyle);
        }

        // True when a season is selected and every item suits it (empty or "all seasons" always suits).
        public static bool CheckSeasonMatching(List<string> seasons, string outfitSeason)
        {
            if (seasons == null)
                return false;

            string selectedSeason = Normalize(outfitSeason);

            return selectedSeason != "" &&
                   seasons.All(s =>
                       Normalize(s) == "" ||
                       Normalize(s) == "all seasons" ||
                       Normalize(s) == selectedSeason);
        }

        // Runs all the rules, fills AnalysisResult and Suggestions, and returns the report.
        public AnalysisReport AnalyzeOutfit(
            List<AnalysisItem> items,
            string outfitStyle,
            string outfitSeason)
        {
            if (items == null)
                throw new ArgumentNullException(nameof(items));

            AnalysisReport report = new AnalysisReport();

            // 1. Colour
            report.ColorMatched = CheckColorCoordination(items.Select(x => x.Color).ToList());
            report.ColorMessage = report.ColorMatched
                ? "Your colors are well matched!"
                : "Some colors may not coordinate well.";

            // 2. Style
            report.StyleMatched = CheckStyleMatching(items.Select(x => x.Style).ToList(), outfitStyle);
            report.StyleMessage = report.StyleMatched
                ? "The pieces fit your selected style."
                : "Some pieces do not match your selected style.";

            // 3. Season
            report.SeasonMatched = CheckSeasonMatching(items.Select(x => x.Season).ToList(), outfitSeason);
            report.SeasonMessage = report.SeasonMatched
                ? "Perfect for the selected season."
                : "Some pieces may not suit this season.";

            // 4. Completeness: (dress OR top + bottom) AND shoes
            bool hasTop = items.Any(x => Normalize(x.Category) == "tops");
            bool hasBottom = items.Any(x => Normalize(x.Category) == "bottoms");
            bool hasDress = items.Any(x => Normalize(x.Category) == "dresses");
            bool hasShoes = items.Any(x => Normalize(x.Category) == "shoes");

            report.IsComplete = (hasDress || (hasTop && hasBottom)) && hasShoes;

            if (!hasShoes)
                report.CompletenessMessage = "Consider adding shoes for a complete look.";
            else if (!hasDress && !(hasTop && hasBottom))
                report.CompletenessMessage = "Consider adding a top and bottom or a dress.";
            else
                report.CompletenessMessage = "Your outfit has all the essential pieces!";

            // Score: 25 points for every rule that passed
            report.Score =
                (report.ColorMatched ? PointsPerRule : 0) +
                (report.StyleMatched ? PointsPerRule : 0) +
                (report.SeasonMatched ? PointsPerRule : 0) +
                (report.IsComplete ? PointsPerRule : 0);

            // Tip: the most important problem first
            if (!hasShoes)
                report.Tip = "Add a pair of shoes to complete your outfit.";
            else if (!hasDress && !(hasTop && hasBottom))
                report.Tip = "Add the missing clothing pieces.";
            else if (!report.ColorMatched)
                report.Tip = "Try choosing colors that coordinate together.";
            else if (!report.StyleMatched)
                report.Tip = "Try choosing pieces with a matching style.";
            else if (!report.SeasonMatched)
                report.Tip = "Choose pieces suitable for the selected season.";
            else
                report.Tip = "Great job! Your outfit looks well coordinated.";

            // Text that is shown to the user and saved in the database
            AnalysisResult =
                $"Score: {report.Score}/100\n" +
                $"Color: {report.ColorMessage}\n" +
                $"Style: {report.StyleMessage}\n" +
                $"Season: {report.SeasonMessage}\n" +
                $"Completeness: {report.CompletenessMessage}";

            Suggestions = $"{report.CompletenessMessage}\n{report.Tip}";

            return report;
        }

        // Returns the user's most recently added items as suggestions
        // (the newest items, not a smart match).
        // Throws InvalidOperationException if the database operation fails.
        public static DataTable SuggestMatchingItems(int userID)
        {
            try
            {
                DataTable dt = new DataTable();

                DatabaseConnection db = new DatabaseConnection();

                using (SqlConnection con = db.GetConnection())
                {
                    // MaxSuggestions is our own constant, not user input, so it is safe in the query
                    string query = $@"
                    SELECT TOP {MaxSuggestions} ItemName, ImagePath
                    FROM ClothingItems
                    WHERE UserID = @UserID
                    ORDER BY ItemID DESC";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@UserID", userID);

                        // The adapter opens and closes the connection by itself
                        using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                        {
                            adapter.Fill(dt);
                        }
                    }
                }

                return dt;
            }
            catch (SqlException ex)
            {
                throw new InvalidOperationException("Could not load the suggested items.", ex);
            }
        }

        // Loads the items of an outfit (in saved order) for the analysis.
        // The UserID condition makes sure the outfit belongs to this user.
        // Throws InvalidOperationException if the database operation fails.
        public static List<AnalysisItem> GetOutfitItems(int outfitID, int userID)
        {
            try
            {
                List<AnalysisItem> items = new List<AnalysisItem>();

                DatabaseConnection db = new DatabaseConnection();

                using (SqlConnection con = db.GetConnection())
                {
                    string query = @"
                    SELECT C.ItemID, C.Category, C.Color,
                           C.style, C.Season
                    FROM OutfitItems OI
                    INNER JOIN ClothingItems C
                        ON OI.ItemID = C.ItemID
                    INNER JOIN Outfits O
                        ON OI.OutfitID = O.OutfitID
                    WHERE OI.OutfitID = @OutfitID
                    AND O.UserID = @UserID
                    ORDER BY OI.ItemPosition ASC";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@OutfitID", outfitID);
                        cmd.Parameters.AddWithValue("@UserID", userID);

                        con.Open();

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                items.Add(new AnalysisItem
                                {
                                    ItemID = Convert.ToInt32(reader["ItemID"]),
                                    Category = reader["Category"].ToString(),
                                    Color = reader["Color"].ToString(),
                                    Style = reader["style"].ToString(),
                                    Season = reader["Season"].ToString()
                                });
                            }
                        }
                    }
                }

                return items;
            }
            catch (SqlException ex)
            {
                throw new InvalidOperationException("Could not load the outfit items for the analysis.", ex);
            }
        }

        // Saves AnalysisResult and Suggestions for OutfitID (INSERT).
        // Throws InvalidOperationException if the database operation fails.
        public void SaveAnalysis()
        {
            try
            {
                DatabaseConnection db = new DatabaseConnection();

                using (SqlConnection con = db.GetConnection())
                {
                    string query = @"
                    INSERT INTO dbo.FitcheckAnalyses
                    (OutfitID, AnalysisResult, Suggestions)
                    VALUES
                    (@OutfitID, @AnalysisResult, @Suggestions)";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.Add("@OutfitID", SqlDbType.Int).Value = OutfitID;
                        cmd.Parameters.Add("@AnalysisResult", SqlDbType.NVarChar, 500).Value = AnalysisResult;
                        cmd.Parameters.Add("@Suggestions", SqlDbType.NVarChar, 500).Value = Suggestions;

                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new InvalidOperationException("Could not save the analysis.", ex);
            }
        }
    }
}