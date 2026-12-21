using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace FitCheck1
{
    // A custom message window with a title, a text and one OK button.
    // It is used all over the application for success and information messages.
    public partial class MessageForm : Form
    {
        // Default constructor (used by the Windows Forms designer)
        public MessageForm()
        {
            InitializeComponent();
        }

        // Shows a message with the given title and text.
        // Example: new MessageForm("Saved", "Your outfit has been saved").ShowDialog();
        public MessageForm(string title, string message)
        {
            InitializeComponent();

            lblTitle.Text = title;
            lblMessage.Text = message;
        }

        // OK button: closes the message window
        private void guna2Button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // Designer handlers (not used) - kept so the designer does not break
        private void label3_Click(object sender, EventArgs e)
        {
        }

        private void massage_Click(object sender, EventArgs e)
        {
        }

        private void picIcon_Click(object sender, EventArgs e)
        {
        }

        private void lblTitle_Click(object sender, EventArgs e)
        {
        }

        private void lblMessage_Click(object sender, EventArgs e)
        {
        }
    }
}