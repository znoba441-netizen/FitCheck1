using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace FitCheck1
{
    public partial class FitCheckAnalysis : Form
    {
        public FitCheckAnalysis()
        {
            InitializeComponent();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label28_Click(object sender, EventArgs e)
        {

        }

        private void FitCheckAnalysis_Load(object sender, EventArgs e)
        {

        }
    }

    public class FitcheckAnalysis
    {
        public int AnalysisID;
        public int OutfitID;
        public string Suggestions;
        public string AnalysisResult;


        public Outfit Outfit { get; set; }

        public void AnalyzeOutfit()
        {
            throw new System.NotImplementedException();
        }

        public void CheckColorCoordination()
        {
            throw new System.NotImplementedException();
        }

        public void CheckStyleMatching()
        {
            throw new System.NotImplementedException();
        }

        public void CheckSeasonMatching()
        {
            throw new System.NotImplementedException();
        }

        public void SuggestMatchingItems()
        {
            throw new System.NotImplementedException();
        }
    }
}
