using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace FitCheck1
{
    // A simple window that shows the privacy policy text of the application.
    // The text is written in the form design; there is no database work here.
    public partial class Privacy_Policy : Form
    {
        public Privacy_Policy()
        {
            InitializeComponent();
        }

        // Close button: closes the privacy policy window
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}