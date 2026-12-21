using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace FitCheck1
{
    // A custom confirmation window with a title, a text and two buttons (Yes / No).
    // The calling form reads the answer from ShowDialog():
    // if (confirm.ShowDialog() == DialogResult.Yes) { ... }
    public partial class ConfirmMessageForm : Form
    {
        // Default constructor (used by the Windows Forms designer)
        public ConfirmMessageForm()
        {
            InitializeComponent();
        }

        // Shows a question with the given title and text.
        // Example: new ConfirmMessageForm("Logout", "Are you sure?").ShowDialog();
        public ConfirmMessageForm(string title, string message)
        {
            InitializeComponent();

            lblTitle2.Text = title;
            lblMessage2.Text = message;
        }

        // Yes button: returns DialogResult.Yes to the calling form and closes the window
        private void btnyes_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Yes;
            this.Close();
        }

        // No button: returns DialogResult.No to the calling form and closes the window
        private void btnno_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.No;
            this.Close();
        }
    }
}