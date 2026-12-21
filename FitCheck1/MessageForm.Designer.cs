namespace FitCheck1
{
    partial class MessageForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MessageForm));
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            lblMessage = new Label();
            picIcon = new Guna.UI2.WinForms.Guna2PictureBox();
            btnOK = new Guna.UI2.WinForms.Guna2Button();
            lblTitle = new Label();
            ((System.ComponentModel.ISupportInitialize)picIcon).BeginInit();
            SuspendLayout();
            // 
            // lblMessage
            // 
            lblMessage.AutoSize = true;
            lblMessage.Font = new Font("Andalus", 9F);
            lblMessage.ForeColor = Color.FromArgb(88, 21, 41);
            lblMessage.Location = new Point(209, 106);
            lblMessage.Name = "lblMessage";
            lblMessage.Size = new Size(62, 24);
            lblMessage.TabIndex = 1;
            lblMessage.Text = "Message";
            lblMessage.Click += lblMessage_Click;
            // 
            // picIcon
            // 
            picIcon.CustomizableEdges = customizableEdges1;
            picIcon.Image = (Image)resources.GetObject("picIcon.Image");
            picIcon.ImageRotate = 0F;
            picIcon.Location = new Point(49, 40);
            picIcon.Name = "picIcon";
            picIcon.ShadowDecoration.CustomizableEdges = customizableEdges2;
            picIcon.Size = new Size(125, 134);
            picIcon.TabIndex = 25;
            picIcon.TabStop = false;
            picIcon.Click += picIcon_Click;
            // 
            // btnOK
            // 
            btnOK.BorderRadius = 6;
            btnOK.CustomizableEdges = customizableEdges3;
            btnOK.DisabledState.BorderColor = Color.DarkGray;
            btnOK.DisabledState.CustomBorderColor = Color.DarkGray;
            btnOK.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnOK.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnOK.FillColor = Color.FromArgb(88, 21, 41);
            btnOK.Font = new Font("Segoe UI", 9F);
            btnOK.ForeColor = Color.White;
            btnOK.Location = new Point(366, 181);
            btnOK.Name = "btnOK";
            btnOK.ShadowDecoration.CustomizableEdges = customizableEdges4;
            btnOK.Size = new Size(135, 46);
            btnOK.TabIndex = 28;
            btnOK.Text = "OK";
            btnOK.Click += guna2Button2_Click;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Andalus", 19.8000011F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(88, 21, 41);
            lblTitle.Location = new Point(197, 54);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(88, 52);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Title";
            lblTitle.Click += lblTitle_Click;
            // 
            // MessageForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.MistyRose;
            ClientSize = new Size(818, 274);
            Controls.Add(btnOK);
            Controls.Add(picIcon);
            Controls.Add(lblMessage);
            Controls.Add(lblTitle);
            Name = "MessageForm";
            Text = "FitCheck";
            Click += massage_Click;
            ((System.ComponentModel.ISupportInitialize)picIcon).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label lblMessage;
        private Guna.UI2.WinForms.Guna2PictureBox picIcon;
        private Guna.UI2.WinForms.Guna2Button btnOK;
        private Label lblTitle;
    }
}