namespace FitCheck1
{
    partial class ConfirmMessageForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ConfirmMessageForm));
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges5 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges6 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            btnyes = new Guna.UI2.WinForms.Guna2Button();
            picIcon2 = new Guna.UI2.WinForms.Guna2PictureBox();
            lblMessage2 = new Label();
            lblTitle2 = new Label();
            btnno = new Guna.UI2.WinForms.Guna2Button();
            ((System.ComponentModel.ISupportInitialize)picIcon2).BeginInit();
            SuspendLayout();
            // 
            // btnyes
            // 
            btnyes.BorderRadius = 6;
            btnyes.CustomizableEdges = customizableEdges1;
            btnyes.DisabledState.BorderColor = Color.DarkGray;
            btnyes.DisabledState.CustomBorderColor = Color.DarkGray;
            btnyes.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnyes.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnyes.FillColor = Color.FromArgb(88, 21, 41);
            btnyes.Font = new Font("Segoe UI", 9F);
            btnyes.ForeColor = Color.White;
            btnyes.Location = new Point(410, 231);
            btnyes.Name = "btnyes";
            btnyes.ShadowDecoration.CustomizableEdges = customizableEdges2;
            btnyes.Size = new Size(135, 46);
            btnyes.TabIndex = 32;
            btnyes.Text = "YES";
            btnyes.Click += btnyes_Click;
            // 
            // picIcon2
            // 
            picIcon2.CustomizableEdges = customizableEdges3;
            picIcon2.Image = (Image)resources.GetObject("picIcon2.Image");
            picIcon2.ImageRotate = 0F;
            picIcon2.Location = new Point(93, 90);
            picIcon2.Name = "picIcon2";
            picIcon2.ShadowDecoration.CustomizableEdges = customizableEdges4;
            picIcon2.Size = new Size(125, 134);
            picIcon2.TabIndex = 31;
            picIcon2.TabStop = false;
            // 
            // lblMessage2
            // 
            lblMessage2.AutoSize = true;
            lblMessage2.Font = new Font("Andalus", 9F);
            lblMessage2.ForeColor = Color.FromArgb(88, 21, 41);
            lblMessage2.Location = new Point(253, 156);
            lblMessage2.Name = "lblMessage2";
            lblMessage2.Size = new Size(62, 24);
            lblMessage2.TabIndex = 30;
            lblMessage2.Text = "Message";
            // 
            // lblTitle2
            // 
            lblTitle2.AutoSize = true;
            lblTitle2.Font = new Font("Andalus", 19.8000011F, FontStyle.Bold);
            lblTitle2.ForeColor = Color.FromArgb(88, 21, 41);
            lblTitle2.Location = new Point(241, 104);
            lblTitle2.Name = "lblTitle2";
            lblTitle2.Size = new Size(88, 52);
            lblTitle2.TabIndex = 29;
            lblTitle2.Text = "Title";
            // 
            // btnno
            // 
            btnno.BorderRadius = 6;
            btnno.CustomizableEdges = customizableEdges5;
            btnno.DisabledState.BorderColor = Color.DarkGray;
            btnno.DisabledState.CustomBorderColor = Color.DarkGray;
            btnno.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnno.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnno.FillColor = Color.FromArgb(88, 21, 41);
            btnno.Font = new Font("Segoe UI", 9F);
            btnno.ForeColor = Color.White;
            btnno.Location = new Point(214, 230);
            btnno.Name = "btnno";
            btnno.ShadowDecoration.CustomizableEdges = customizableEdges6;
            btnno.Size = new Size(135, 46);
            btnno.TabIndex = 33;
            btnno.Text = "NO";
            btnno.Click += btnno_Click;
            // 
            // ConfirmMessageForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.MistyRose;
            ClientSize = new Size(753, 349);
            Controls.Add(btnno);
            Controls.Add(btnyes);
            Controls.Add(picIcon2);
            Controls.Add(lblMessage2);
            Controls.Add(lblTitle2);
            Name = "ConfirmMessageForm";
            Text = "ConfirmMessageForm";
            ((System.ComponentModel.ISupportInitialize)picIcon2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Guna.UI2.WinForms.Guna2Button btnyes;
        private Guna.UI2.WinForms.Guna2PictureBox picIcon2;
        private Label lblMessage2;
        private Label lblTitle2;
        private Guna.UI2.WinForms.Guna2Button btnno;
    }
}