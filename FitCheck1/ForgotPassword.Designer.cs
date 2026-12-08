namespace FitCheck1
{
    partial class ForgotPassword
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ForgotPassword));
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            txtEmail = new Guna.UI2.WinForms.Guna2TextBox();
            btnSendResetLink = new Guna.UI2.WinForms.Guna2Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Andalus", 25.8000011F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(88, 21, 41);
            label1.Location = new Point(157, 55);
            label1.Name = "label1";
            label1.Size = new Size(360, 68);
            label1.TabIndex = 0;
            label1.Text = "Forgot Password?";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Andalus", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(88, 21, 41);
            label2.Location = new Point(166, 112);
            label2.Name = "label2";
            label2.Size = new Size(479, 27);
            label2.TabIndex = 1;
            label2.Text = "Enter your registered email address to receive a password reset link.";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Andalus", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.FromArgb(88, 21, 41);
            label3.Location = new Point(175, 171);
            label3.Name = "label3";
            label3.Size = new Size(127, 31);
            label3.TabIndex = 2;
            label3.Text = "Email Address";
            // 
            // txtEmail
            // 
            txtEmail.BorderRadius = 6;
            txtEmail.CustomizableEdges = customizableEdges1;
            txtEmail.DefaultText = "";
            txtEmail.DisabledState.BorderColor = Color.FromArgb(208, 208, 208);
            txtEmail.DisabledState.FillColor = Color.FromArgb(226, 226, 226);
            txtEmail.DisabledState.ForeColor = Color.FromArgb(138, 138, 138);
            txtEmail.DisabledState.PlaceholderForeColor = Color.FromArgb(138, 138, 138);
            txtEmail.FocusedState.BorderColor = Color.FromArgb(94, 148, 255);
            txtEmail.Font = new Font("Segoe UI", 9F);
            txtEmail.ForeColor = Color.Black;
            txtEmail.HoverState.BorderColor = Color.FromArgb(94, 148, 255);
            txtEmail.Location = new Point(175, 206);
            txtEmail.Margin = new Padding(3, 4, 3, 4);
            txtEmail.Name = "txtEmail";
            txtEmail.PlaceholderText = "Enter your email";
            txtEmail.SelectedText = "";
            txtEmail.ShadowDecoration.CustomizableEdges = customizableEdges2;
            txtEmail.Size = new Size(448, 60);
            txtEmail.TabIndex = 3;
            // 
            // btnSendResetLink
            // 
            btnSendResetLink.BorderRadius = 6;
            btnSendResetLink.CustomizableEdges = customizableEdges3;
            btnSendResetLink.DisabledState.BorderColor = Color.DarkGray;
            btnSendResetLink.DisabledState.CustomBorderColor = Color.DarkGray;
            btnSendResetLink.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnSendResetLink.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnSendResetLink.FillColor = Color.FromArgb(88, 21, 41);
            btnSendResetLink.Font = new Font("Segoe UI", 9F);
            btnSendResetLink.ForeColor = Color.White;
            btnSendResetLink.Location = new Point(292, 295);
            btnSendResetLink.Name = "btnSendResetLink";
            btnSendResetLink.ShadowDecoration.CustomizableEdges = customizableEdges4;
            btnSendResetLink.Size = new Size(225, 56);
            btnSendResetLink.TabIndex = 22;
            btnSendResetLink.Text = "SEND RESET LINK";
            btnSendResetLink.Click += btnSendResetLink_Click;
            // 
            // ForgotPassword
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(800, 450);
            Controls.Add(btnSendResetLink);
            Controls.Add(txtEmail);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            DoubleBuffered = true;
            Name = "ForgotPassword";
            Text = "ForgotPassword";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Guna.UI2.WinForms.Guna2TextBox txtEmail;
        private Guna.UI2.WinForms.Guna2Button btnSendResetLink;
    }
}