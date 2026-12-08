using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace FitCheck1
{
    public partial class massage2 : Form
    {
        public massage2()
        {
            InitializeComponent();
        }

        public massage2(string title, string message)
        {
            InitializeComponent();

            lblTitle2.Text = title;
            lblMessage2.Text = message;
        }

        private void btnyes_Click(object sender, EventArgs e)
        {

            this.DialogResult = DialogResult.Yes;
            this.Close();
        }

        private void btnno_Click(object sender, EventArgs e)
        {
     
            this.DialogResult = DialogResult.No;
            this.Close();
        }
    }
    }

