using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Threading.Tasks;
using System.IO;

namespace FitCheck1
{
    // Form that analyses a saved outfit (colour, style, season, completeness),
    // shows the score and tips, and suggests items from the wardrobe.
    public partial class FitCheckAnalysis : Form
    {
        // ---------- Attributes ----------
        private int outfitID;   // the outfit to analyse (0 means none selected)
        private int userID;     // the logged-in user

        public FitCheckAnalysis(int outfitID, int userID)
        {
            InitializeComponent();

            this.outfitID = outfitID;
            this.userID = userID;

            // The result panels are hidden until the analysis is done
            panelProgress.Visible = false;
            panelAnalysis.Visible = false;
            panelSuggested.Visible = false;
            PanelNotifications.Visible = false;
        }

        // Shows the images of the selected outfit (maximum 5)
        private void LoadSelectedOutfitImages()
        {
            try
            {
                Guna.UI2.WinForms.Guna2PictureBox[] pictures =
                {
                    picboxselected1,
                    picboxselected2,
                    picboxselected3,
                    picboxselected4,
                    picboxselected5
                };

                // Clear previous images
                foreach (var picture in pictures)
                {
                    if (picture.Image != null)
                    {
                        picture.Image.Dispose();
                        picture.Image = null;
                    }

                    picture.Visible = false;
                }

                DatabaseConnection db = new DatabaseConnection();

                using (SqlConnection con = db.GetConnection())
                {
                    string query = @"
            SELECT TOP 5 C.ImagePath
            FROM OutfitItems OI
            INNER JOIN ClothingItems C
                ON OI.ItemID = C.ItemID
            WHERE OI.OutfitID = @OutfitID
            ORDER BY OI.ItemPosition ASC";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@OutfitID", outfitID);

                        con.Open();

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            int index = 0;

                            while (reader.Read() && index < 5)
                            {
                                string path = reader["ImagePath"].ToString();

                                // Show the image only if the file still exists
                                if (!string.IsNullOrWhiteSpace(path) &&
                                    File.Exists(path))
                                {
                                    try
                                    {
                                        // Copy into a Bitmap so the file is not locked
                                        using (Image img = Image.FromFile(path))
                                        {
                                            pictures[index].Image = new Bitmap(img);
                                        }

                                        pictures[index].SizeMode =
                                            PictureBoxSizeMode.Zoom;

                                        pictures[index].Visible = true;
                                    }
                                    catch (OutOfMemoryException)
                                    {
                                        // The file is not a valid image: skip it
                                    }
                                }

                                index++;
                            }
                        }
                    }
                }
            }
            catch (SqlException)
            {
                MessageBox.Show("Could not load the outfit images. Please try again.");
            }
        }

        // Shows the name, style and occasion of the selected outfit
        private void LoadSelectedOutfitDetails()
        {
            try
            {
                DatabaseConnection db = new DatabaseConnection();

                using (SqlConnection con = db.GetConnection())
                {
                    // The UserID condition makes sure the outfit belongs to this user
                    string query = @"
            SELECT OutfitName, Style, Occasion
            FROM Outfits
            WHERE OutfitID = @OutfitID
            AND UserID = @UserID";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@OutfitID", outfitID);
                        cmd.Parameters.AddWithValue("@UserID", userID);

                        con.Open();

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                labelName.Text = reader["OutfitName"].ToString();
                                labelStyle.Text = reader["Style"].ToString();
                                labelOccasion.Text = reader["Occasion"].ToString();
                            }
                        }
                    }
                }
            }
            catch (SqlException)
            {
                MessageBox.Show("Could not load the outfit details. Please try again.");
            }
        }

        // Designer handlers (not used) - kept so the designer does not break
        private void panel1_Paint(object sender, PaintEventArgs e)
        {
        }

        private void label28_Click(object sender, EventArgs e)
        {
        }

        // When the form opens: hide the result panels and show the selected outfit (if any)
        private void FitCheckAnalysis_Load(object sender, EventArgs e)
        {
            panelProgress.Visible = false;
            panelAnalysis.Visible = false;
            panelSuggested.Visible = false;

            panelSelected.Visible = true;

            CircleProgressBar.Value = 0;

            // outfitID = 0 means the user opened the page without selecting an outfit
            if (outfitID > 0)
            {
                LoadSelectedOutfitImages();
                LoadSelectedOutfitDetails();
            }
        }

        // Colours a result panel: green when matched, orange when it needs a suggestion
        private void SetPanelStatus(Guna.UI2.WinForms.Guna2Panel panel, bool matched)
        {
            panel.FillColor = matched
                ? Color.FromArgb(220, 245, 225)
                : Color.FromArgb(255, 235, 205);
        }

        // Sets the status text and colour of a label (Matched / Suggestion)
        private void SetStatus(Control label, bool matched)
        {
            label.Text = matched ? "Matched" : "Suggestion";
            label.ForeColor = matched ? Color.ForestGreen : Color.DarkOrange;
        }

        // Reads the style and season of the outfit (out parameters return both values).
        // Throws SqlException if the database fails (caught by the caller).
        private void GetOutfitDetails(out string style, out string season)
        {
            style = "";
            season = "";

            DatabaseConnection db = new DatabaseConnection();

            using (SqlConnection con = db.GetConnection())
            {
                string query = @"SELECT Style, Season
                         FROM Outfits
                         WHERE OutfitID = @OutfitID AND UserID = @UserID";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@OutfitID", outfitID);
                    cmd.Parameters.AddWithValue("@UserID", userID);

                    con.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            style = reader["Style"]?.ToString() ?? "";
                            season = reader["Season"]?.ToString() ?? "";
                        }
                    }
                }
            }
        }

        // Old loading animation (not called anywhere now) - kept as it was
        private async void StartAnalysis()
        {
            panelSelected.Visible = true;
            panelAnalysis.Visible = false;
            panelSuggested.Visible = false;

            panelProgress.Visible = true;
            panelProgress.BringToFront();

            labelAnalyzing.Text = "Analyzing your outfit...";

            CircleProgressBar.Value = 0;
            CircleProgressBar.Animated = true;

            await Task.Delay(2500);

            CircleProgressBar.Animated = false;
            CircleProgressBar.Value = 100;

            panelProgress.Visible = false;

            panelAnalysis.Visible = true;
            panelSuggested.Visible = true;
        }

        // Shows up to 4 suggested items (the user's newest items).
        // Throws InvalidOperationException if the database fails (caught by the caller).
        private void LoadSuggestedItems()
        {
            DataTable dt = FitcheckAnalysis1.SuggestMatchingItems(userID);

            Guna.UI2.WinForms.Guna2Panel[] panels =
            {
                PanelSuggested1, PanelSuggested2,
                PanelSuggested3, PanelSuggested4
            };

            Guna.UI2.WinForms.Guna2PictureBox[] pictures =
            {
                picSuggested1, picSuggested2,
                picSuggested3, picSuggested4
            };

            Label[] labels =
            {
                labelSuggested1, labelSuggested2,
                labelSuggested3, labelSuggested4
            };

            // Hide all suggestion panels and clear old images
            for (int i = 0; i < 4; i++)
            {
                panels[i].Visible = false;

                if (pictures[i].Image != null)
                {
                    pictures[i].Image.Dispose();
                    pictures[i].Image = null;
                }
            }

            // Fill the panels with the suggested items
            for (int i = 0; i < dt.Rows.Count && i < 4; i++)
            {
                panels[i].Visible = true;

                labels[i].Text = dt.Rows[i]["ItemName"].ToString();

                string path = dt.Rows[i]["ImagePath"].ToString();

                if (!string.IsNullOrWhiteSpace(path) && File.Exists(path))
                {
                    try
                    {
                        // Copy into a Bitmap so the file is not locked
                        using (Image img = Image.FromFile(path))
                        {
                            pictures[i].Image = new Bitmap(img);
                        }
                    }
                    catch (OutOfMemoryException)
                    {
                        // The file is not a valid image: show the item without an image
                    }
                }

                pictures[i].SizeMode = PictureBoxSizeMode.Zoom;
            }
        }

        // Runs the analysis: loads the items, analyses them, saves the result and shows it
        private async void btnAnalysis_Click(object sender, EventArgs e)
        {
            // An outfit must be selected first
            if (outfitID <= 0)
            {
                MessageForm msg = new MessageForm(
                    "No Outfit Selected",
                    "Please select an outfit before starting the analysis."
                );

                msg.ShowDialog();
                return;
            }

            // Disable the button so the analysis cannot be started twice
            btnAnalysis.Enabled = false;

            // Show the loading panel
            panelProgress.Visible = true;
            panelProgress.BringToFront();

            panelAnalysis.Visible = false;
            panelSuggested.Visible = false;

            labelAnalyzing.Text = "Analyzing your outfit...";

            CircleProgressBar.Value = 0;
            CircleProgressBar.Animated = true;

            try
            {
                // Suggested items (inside the try because it uses the database)
                LoadSuggestedItems();
                panelSuggested.Visible = true;

                // Short wait to show the loading animation
                await Task.Delay(2500);

                // 1. Read the outfit details and its items
                string outfitStyle, outfitSeason;
                GetOutfitDetails(out outfitStyle, out outfitSeason);

                List<FitcheckAnalysis1.AnalysisItem> items =
                    FitcheckAnalysis1.GetOutfitItems(outfitID, userID);

                // 2. Analyse the outfit with the rules
                FitcheckAnalysis1 analysis = new FitcheckAnalysis1();
                analysis.OutfitID = outfitID;

                FitcheckAnalysis1.AnalysisReport result =
                    analysis.AnalyzeOutfit(items, outfitStyle, outfitSeason);

                // 3. Save the analysis in the database
                analysis.SaveAnalysis();

                // 4. Show the result: panel colours and status labels
                SetPanelStatus(PanelColor, result.ColorMatched);
                SetPanelStatus(PanelStyle, result.StyleMatched);
                SetPanelStatus(PanelSeason, result.SeasonMatched);
                SetPanelStatus(PanelCompleteness, result.IsComplete);

                SetStatus(labelMoSColor, result.ColorMatched);
                SetStatus(labelMoSStyle, result.StyleMatched);
                SetStatus(labelMoSSeason, result.SeasonMatched);
                SetStatus(labelMoSCompleteness, result.IsComplete);

                labelColorresult.Text = result.ColorMessage;
                labelStyleresult.Text = result.StyleMessage;
                labelSeasonresult.Text = result.SeasonMessage;
                labelCompletenessresult.Text = result.CompletenessMessage;
                labelTipresult.Text = result.Tip;

                CircleProgressBar.Value = 100;
                CircleProgressBar.Animated = false;

                panelProgress.Visible = false;
                panelAnalysis.Visible = true;
                panelSuggested.Visible = true;

                // 5. Notification: separate try/catch, because the analysis is already saved
                try
                {
                    NotificationManager.AddNotification(
                        userID,
                        "Analysis Completed",
                        "Your outfit analysis has been completed successfully."
                    );
                }
                catch (Exception)
                {
                    // A notification problem must not look like an analysis problem
                }
            }
            catch (InvalidOperationException ex)
            {
                // Thrown by the FitcheckAnalysis1 methods with a clear message
                CircleProgressBar.Animated = false;
                panelProgress.Visible = false;

                MessageBox.Show(ex.Message);
            }
            catch (SqlException)
            {
                // Thrown by GetOutfitDetails (SQL in this form)
                CircleProgressBar.Animated = false;
                panelProgress.Visible = false;

                MessageBox.Show("Could not read the outfit details. Please try again.");
            }
            catch (Exception ex)
            {
                // Any other unexpected error
                CircleProgressBar.Animated = false;
                panelProgress.Visible = false;

                MessageBox.Show(ex.Message);
            }
            finally
            {
                // Always enable the button again
                btnAnalysis.Enabled = true;
            }
        }

        // Opens the Wardrobe page
        private void btnview_Click(object sender, EventArgs e)
        {
            Wardrobe wardrobe = new Wardrobe(userID);
            wardrobe.Show();

            this.Hide();
        }

        // Opens the Outfit Builder page
        private void btnadd_Click(object sender, EventArgs e)
        {
            Outfit_Builder builder = new Outfit_Builder(userID);
            builder.Show();

            this.Hide();
        }

        // ---------- Navigation buttons ----------

        private void btndashboard_Click(object sender, EventArgs e)
        {
            Dashboard dashboard = new Dashboard(userID);
            dashboard.Show();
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
            // 0 means no outfit is selected yet
            FitCheckAnalysis fitcheck_analysis =
                new FitCheckAnalysis(0, userID);

            fitcheck_analysis.Show();

            this.Hide();
        }

        private void btnsaved_outfit_Click(object sender, EventArgs e)
        {
            SavedOutfits saved_outfit = new SavedOutfits(userID);
            saved_outfit.Show();
            this.Hide();
        }

        private void btnfavorite_outfit_Click(object sender, EventArgs e)
        {
            FavoritOutfit favorit_outfit = new FavoritOutfit(userID);
            favorit_outfit.Show();
            this.Hide();
        }

        private void btnprofile_Click(object sender, EventArgs e)
        {
            Profile profile = new Profile(userID);
            profile.Show();
            this.Hide();
        }

        private void btnsettings_Click(object sender, EventArgs e)
        {
            Settings settings = new Settings(userID);
            settings.Show();
            this.Hide();
        }

        // Asks the user to confirm, then logs out and returns to the Login form
        private void btnlogout_Click(object sender, EventArgs e)
        {
            ConfirmMessageForm msg = new ConfirmMessageForm(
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

        // Loads the user's notifications (newest first) into the notifications panel
        private void LoadNotifications()
        {
            try
            {
                flowNotifications.Controls.Clear();

                DatabaseConnection db = new DatabaseConnection();

                using (SqlConnection con = db.GetConnection())
                {
                    string query = @"
            SELECT Title, Message, CreatedAt
            FROM Notifications
            WHERE UserID = @UserID
            ORDER BY CreatedAt DESC";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@UserID", userID);

                        con.Open();

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            bool hasNotifications = false;

                            while (reader.Read())
                            {
                                hasNotifications = true;

                                // Notification panel
                                Panel itemPanel = new Panel();

                                itemPanel.Width = flowNotifications.ClientSize.Width - 25;
                                itemPanel.Height = 100;
                                itemPanel.Margin = new Padding(5);
                                itemPanel.BackColor = Color.FromArgb(189, 146, 146);

                                // Title
                                Label titleLabel = new Label();

                                titleLabel.Text = reader["Title"].ToString();
                                titleLabel.Location = new Point(10, 8);
                                titleLabel.AutoSize = true;
                                titleLabel.Font = new Font("Georgia", 10, FontStyle.Bold);
                                titleLabel.ForeColor = Color.FromArgb(85, 30, 48);

                                // Message
                                Label messageLabel = new Label();

                                messageLabel.Text = reader["Message"].ToString();
                                messageLabel.Location = new Point(10, 35);
                                messageLabel.Size = new Size(itemPanel.Width - 20, 35);
                                messageLabel.Font = new Font("Georgia", 9);
                                messageLabel.ForeColor = Color.FromArgb(85, 30, 48);

                                // Time
                                Label timeLabel = new Label();

                                DateTime createdAt =
                                    Convert.ToDateTime(reader["CreatedAt"]);

                                timeLabel.Text = createdAt.ToString("dd MMM yyyy, hh:mm tt");
                                timeLabel.Location = new Point(10, 73);
                                timeLabel.AutoSize = true;
                                timeLabel.Font = new Font("Georgia", 8);
                                timeLabel.ForeColor = Color.White;

                                // Add labels to panel
                                itemPanel.Controls.Add(titleLabel);
                                itemPanel.Controls.Add(messageLabel);
                                itemPanel.Controls.Add(timeLabel);

                                // Add notification to FlowLayoutPanel
                                flowNotifications.Controls.Add(itemPanel);
                            }

                            // Show a message if the user has no notifications
                            if (!hasNotifications)
                            {
                                Label emptyLabel = new Label();

                                emptyLabel.Text = "No Notifications Available";
                                emptyLabel.AutoSize = true;
                                emptyLabel.Font = new Font("Georgia", 10, FontStyle.Bold);
                                emptyLabel.ForeColor = Color.FromArgb(85, 30, 48);
                                emptyLabel.Margin = new Padding(10);

                                flowNotifications.Controls.Add(emptyLabel);
                            }
                        }
                    }
                }
            }
            catch (SqlException)
            {
                MessageBox.Show("Could not load the notifications. Please try again.");
            }
        }

        // Opens the Settings window (as a dialog)
        private void btnLan_Click(object sender, EventArgs e)
        {
            Settings settings = new Settings(userID);
            settings.ShowDialog();
        }

        // Shows or hides the notifications panel (bell button)
        private void btnBell_Click(object sender, EventArgs e)
        {
            try
            {
                // If the user turned notifications off, keep the panel hidden
                if (!NotificationManager.AreNotificationsEnabled(userID))
                {
                    PanelNotifications.Visible = false;
                    return;
                }

                PanelNotifications.Visible = !PanelNotifications.Visible;

                // Load the notifications only when the panel is opened
                if (PanelNotifications.Visible)
                {
                    LoadNotifications();
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Could not open the notifications. Please try again.");
            }
        }

        // The "add" buttons of the suggested items open the Outfit Builder
        private void btnadd2_Click(object sender, EventArgs e)
        {
            Outfit_Builder outfit_builder = new Outfit_Builder(userID);
            outfit_builder.Show();
            this.Hide();
        }

        private void btnadd3_Click(object sender, EventArgs e)
        {
            Outfit_Builder outfit_builder = new Outfit_Builder(userID);
            outfit_builder.Show();
            this.Hide();
        }

        private void btnadd4_Click(object sender, EventArgs e)
        {
            Outfit_Builder outfit_builder = new Outfit_Builder(userID);
            outfit_builder.Show();
            this.Hide();
        }
    }
}