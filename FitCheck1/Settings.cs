using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace FitCheck1
{
    // Settings page: turn notifications on or off, choose the language,
    // change the password and open the privacy policy.
    public partial class Settings : Form
    {
        // ---------- Attributes ----------
        // True while the saved setting is being loaded, so the toggle event
        // does not save the value again
        private bool isLoadingNotificationSetting = false;
        private int userID;     // the logged-in user

        public Settings(int userID)
        {
            InitializeComponent();

            this.userID = userID;

            PanelNotifications.Visible = false;

            // Fill the language list and select the saved language
            ComboLan.Items.Clear();
            ComboLan.Items.Add("English");
            ComboLan.Items.Add("Arabic");

            string savedLanguage = Properties.Settings.Default.AppLanguage;

            ComboLan.SelectedItem = savedLanguage;

            LoadNotificationSetting();
        }

        // Reads the notification setting from the database and shows it on the toggle
        private void LoadNotificationSetting()
        {
            try
            {
                DatabaseConnection db = new DatabaseConnection();

                using (SqlConnection con = db.GetConnection())
                {
                    string query = @"
            SELECT NotificationsEnabled
            FROM Users
            WHERE UserID = @UserID";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@UserID", userID);

                        con.Open();

                        bool enabled = Convert.ToBoolean(cmd.ExecuteScalar());

                        // Changing Checked must not save the value again
                        isLoadingNotificationSetting = true;

                        guna2ToggleSwitch1.Checked = enabled;

                        btnBell.Enabled = enabled;
                        PanelNotifications.Visible = false;

                        isLoadingNotificationSetting = false;
                    }
                }
            }
            catch (SqlException)
            {
                isLoadingNotificationSetting = false;
                MessageBox.Show("Could not load your notification settings. Please try again.");
            }
        }

        // Designer handlers (not used) - kept so the designer does not break
        private void guna2Panel1_Paint(object sender, PaintEventArgs e)
        {
        }

        private void guna2Panel2_Paint(object sender, PaintEventArgs e)
        {
        }

        private void label15_Click(object sender, EventArgs e)
        {
        }

        private void label22_Click(object sender, EventArgs e)
        {
        }

        private void ComboLan_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        // Opens the Change Password window
        private void btnChangePass_Click(object sender, EventArgs e)
        {
            try
            {
                ChangePassword changePassword = new ChangePassword(userID);

                changePassword.ShowDialog();
            }
            catch (Exception)
            {
                MessageBox.Show("Could not open the change password page. Please try again.");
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

        // Saves the notification setting (UPDATE) when the user clicks the toggle
        private void guna2ToggleSwitch1_Click(object sender, EventArgs e)
        {
            // Ignore the event while the saved setting is being loaded
            if (isLoadingNotificationSetting)
                return;

            bool enabled = guna2ToggleSwitch1.Checked;

            try
            {
                DatabaseConnection db = new DatabaseConnection();

                using (SqlConnection con = db.GetConnection())
                {
                    string query = @"
            UPDATE Users
            SET NotificationsEnabled = @Enabled
            WHERE UserID = @UserID";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@Enabled", enabled);
                        cmd.Parameters.AddWithValue("@UserID", userID);

                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                // The bell button works only when notifications are on
                btnBell.Enabled = enabled;

                if (!enabled)
                {
                    PanelNotifications.Visible = false;
                }
            }
            catch (SqlException)
            {
                // Saving failed: put the toggle back to its old state,
                // without triggering the save again
                isLoadingNotificationSetting = true;
                guna2ToggleSwitch1.Checked = !enabled;
                isLoadingNotificationSetting = false;

                MessageBox.Show("Could not save your notification setting. Please try again.");
            }
        }

        // Designer handler (not used) - kept so the designer does not break
        private void ComboLan_Click(object sender, EventArgs e)
        {
        }

        // Saves the chosen language in the application settings (not in the database)
        private void ComboLan_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            try
            {
                Properties.Settings.Default.AppLanguage = ComboLan.Text;
                Properties.Settings.Default.Save();
            }
            catch (Exception)
            {
                MessageBox.Show("Could not save the language setting. Please try again.");
            }
        }

        // Opens the privacy policy window
        private void btnPrivacy_Click(object sender, EventArgs e)
        {
            Privacy_Policy PrivacyPolicy = new Privacy_Policy();
            PrivacyPolicy.ShowDialog();
        }

        // Asks the user to confirm, then logs out and returns to the Login form
        private void btnLogout_Click(object sender, EventArgs e)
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

        // Designer handlers (not used) - kept so the designer does not break
        private void button1_Click(object sender, EventArgs e)
        {
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
        }

        // Second logout button: same behaviour as btnLogout_Click
        private void btnlogout1_Click(object sender, EventArgs e)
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

        private void btnBell_Click_1(object sender, EventArgs e)
        {
            // Do nothing if notifications are turned off
            if (!guna2ToggleSwitch1.Checked)
                return;

            PanelNotifications.Visible = !PanelNotifications.Visible;

            // Load the notifications only when the panel is opened
            if (PanelNotifications.Visible)
            {
                LoadNotifications();
            }
        }
    }
}