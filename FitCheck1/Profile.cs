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
    // Profile page: shows the user's details, lets the user edit them
    // (name, email, age, gender) and change the profile photo.
    public partial class Profile : Form
    {
        // ---------- Attributes ----------
        private string profileImagePath = "";   // path of the profile photo
        private int userID;                     // the logged-in user

        public Profile(int userID)
        {
            InitializeComponent();

            this.userID = userID;

            SetViewMode();
            LoadProfileData();
            LoadProfileImage();
            PanelNotifications.Visible = false;
        }

        // View mode: the fields are locked and only the Edit button is shown
        private void SetViewMode()
        {
            textboxName.ReadOnly = true;
            textboxEmail.ReadOnly = true;
            textboxAge.ReadOnly = true;

            ComboGender.Enabled = false;

            btnsave.Visible = false;
            btnEditprofile.Visible = true;
        }

        // Loads the name, email, age and gender of the user into the form
        private void LoadProfileData()
        {
            try
            {
                DatabaseConnection db = new DatabaseConnection();

                using (SqlConnection con = db.GetConnection())
                {
                    string query = @"
            SELECT Name, Email, Age, Gender
            FROM Users
            WHERE UserID = @UserID";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@UserID", userID);

                        con.Open();

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                textboxName.Text = reader["Name"].ToString();
                                textboxEmail.Text = reader["Email"].ToString();

                                labelProfileName.Text = reader["Name"].ToString();
                                labelProfileEmail.Text = reader["Email"].ToString();

                                // Age and Gender can be NULL in the database
                                textboxAge.Text =
                                    reader["Age"] == DBNull.Value
                                    ? ""
                                    : reader["Age"].ToString();

                                ComboGender.Text =
                                    reader["Gender"] == DBNull.Value
                                    ? ""
                                    : reader["Gender"].ToString();
                            }
                        }
                    }
                }
            }
            catch (SqlException)
            {
                MessageBox.Show("Could not load your profile. Please try again.");
            }
        }

        // Designer handlers (not used) - kept so the designer does not break
        private void guna2ComboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        private void Profile_Load(object sender, EventArgs e)
        {
        }

        // Edit mode: unlocks the fields and shows the Save button
        private void btnEditprofile_Click(object sender, EventArgs e)
        {
            textboxName.ReadOnly = false;
            textboxEmail.ReadOnly = false;
            textboxAge.ReadOnly = false;

            ComboGender.Enabled = true;

            btnsave.Visible = true;
            btnEditprofile.Visible = false;
        }

        // Validates the input and saves the profile changes through the User class
        private void btnsave_Click(object sender, EventArgs e)
        {
            string name = textboxName.Text.Trim();
            string email = textboxEmail.Text.Trim();
            string gender = ComboGender.Text;

            // 1. Name and email are required
            if (string.IsNullOrWhiteSpace(name) ||
                string.IsNullOrWhiteSpace(email))
            {
                MessageBox.Show("Please enter your name and email.");
                return;
            }

            // 2. The email must have a valid format
            if (!User.IsValidEmail(email))
            {
                MessageBox.Show("Please enter a valid email address.");
                return;
            }

            // 3. Age is optional, but if it is entered it must be valid (1 to 120)
            int age;

            object ageValue = DBNull.Value;

            if (!string.IsNullOrWhiteSpace(textboxAge.Text))
            {
                if (!int.TryParse(textboxAge.Text, out age) ||
                    !User.IsValidAge(age))
                {
                    MessageBox.Show("Please enter a valid age.");
                    return;
                }

                ageValue = age;
            }

            // 3. Put the data in a User object and update it in the database
            try
            {
                User user = new User();
                user.UserID = userID;
                user.Name = name;
                user.Email = email;
                user.Age = ageValue == DBNull.Value ? 0 : (int)ageValue;
                user.Gender = gender;

                if (user.UpdateAccountDetails())
                {
                    // Notification: separate try/catch, because the profile is already saved
                    try
                    {
                        NotificationManager.AddNotification(
                            userID,
                            "Profile Updated",
                            "Your profile has been updated successfully."
                        );
                    }
                    catch (Exception)
                    {
                        // Ignore: the profile was saved
                    }

                    MessageForm msg = new MessageForm(
                        "Success",
                        "Profile updated successfully!"
                    );

                    msg.ShowDialog();

                    // Show the saved data and go back to view mode
                    LoadProfileData();
                    SetViewMode();
                }
                else
                {
                    MessageBox.Show("User not found.");
                }
            }
            catch (InvalidOperationException)
            {
                // Thrown by User.UpdateAccountDetails() when the database fails
                MessageBox.Show("Could not update your profile. Please try again.");
            }
        }

        // Loads the saved profile photo (if there is one) into both picture boxes
        private void LoadProfileImage()
        {
            try
            {
                DatabaseConnection db = new DatabaseConnection();

                using (SqlConnection con = db.GetConnection())
                {
                    string query = "SELECT ProfileImagePath FROM Users WHERE UserID=@UserID";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@UserID", userID);
                        con.Open();

                        object result = cmd.ExecuteScalar();

                        if (result != null && result != DBNull.Value)
                        {
                            profileImagePath = result.ToString();

                            // Show the photo only if the file still exists
                            if (File.Exists(profileImagePath))
                            {
                                try
                                {
                                    // Copy into Bitmaps so the file is not locked
                                    using (Image img = Image.FromFile(profileImagePath))
                                    {
                                        picbox1.Image?.Dispose();
                                        picbox2.Image?.Dispose();

                                        picbox1.Image = new Bitmap(img);
                                        picbox2.Image = new Bitmap(img);
                                    }

                                    picbox1.SizeMode = PictureBoxSizeMode.Zoom;
                                    picbox2.SizeMode = PictureBoxSizeMode.Zoom;
                                }
                                catch (OutOfMemoryException)
                                {
                                    // The file is not a valid image: keep the default picture
                                }
                            }
                        }
                    }
                }
            }
            catch (SqlException)
            {
                MessageBox.Show("Could not load your profile photo. Please try again.");
            }
        }

        // Saves the path of the profile photo in the database (UPDATE)
        private void SaveProfileImage()
        {
            try
            {
                DatabaseConnection db = new DatabaseConnection();

                using (SqlConnection con = db.GetConnection())
                {
                    string query = @"
            UPDATE Users
            SET ProfileImagePath = @ImagePath
            WHERE UserID = @UserID";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.Add("@ImagePath", SqlDbType.NVarChar, 500)
                            .Value = profileImagePath;

                        cmd.Parameters.AddWithValue("@UserID", userID);

                        con.Open();

                        int rows = cmd.ExecuteNonQuery();

                        if (rows > 0)
                        {
                            MessageForm msg = new MessageForm(
                                "Success",
                                "Profile photo saved successfully!"
                            );

                            msg.ShowDialog();
                        }
                        else
                        {
                            MessageBox.Show("User not found!");
                        }
                    }
                }
            }
            catch (SqlException)
            {
                MessageBox.Show("Could not save your profile photo. Please try again.");
            }
        }

        // Lets the user choose a new photo, shows it, and saves its path
        private void btnChangePhoto_Click(object sender, EventArgs e)
        {
            try
            {
                using (OpenFileDialog openFile = new OpenFileDialog())
                {
                    openFile.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";
                    openFile.Title = "Select Profile Picture";

                    if (openFile.ShowDialog() == DialogResult.OK)
                    {
                        // Load the image first: if the file is not a valid image,
                        // an exception is thrown before the path is changed
                        using (Image img = Image.FromFile(openFile.FileName))
                        {
                            picbox1.Image?.Dispose();
                            picbox2.Image?.Dispose();

                            picbox1.Image = new Bitmap(img);
                            picbox2.Image = new Bitmap(img);
                        }

                        // The image loaded successfully, so remember its path
                        profileImagePath = openFile.FileName;

                        picbox1.SizeMode = PictureBoxSizeMode.Zoom;
                        picbox2.SizeMode = PictureBoxSizeMode.Zoom;

                        SaveProfileImage();
                    }
                }
            }
            catch (OutOfMemoryException)
            {
                // The file is not a valid image
                MessageBox.Show("The selected file is not a valid image.");
            }
            catch (IOException)
            {
                MessageBox.Show("Could not read the selected file.");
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

        private void ComboGender_Click(object sender, EventArgs e)
        {

        }
    }
}