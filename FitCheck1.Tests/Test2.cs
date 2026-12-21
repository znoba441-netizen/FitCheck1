using System;
using System.Collections.Generic;
using System.Text;
using System.Data;

namespace FitCheck1.Tests
{
    [TestClass]
    public sealed class FitcheckAnalysisTests
    {
        [TestMethod]
        public void CheckColorCoordination_TwoNeutralColors_ReturnsTrue()
        {
            Assert.IsTrue(FitcheckAnalysis1.CheckColorCoordination(new List<string> { "Black", "White" }));
        }

        [TestMethod]
        public void CheckColorCoordination_TwoBrightColors_ReturnsFalse()
        {
            Assert.IsFalse(FitcheckAnalysis1.CheckColorCoordination(new List<string> { "Red", "Green" }));
        }

        [TestMethod]
        public void CheckStyleMatching_DifferentStyle_ReturnsFalse()
        {
            Assert.IsFalse(FitcheckAnalysis1.CheckStyleMatching(new List<string> { "Casual", "Formal" }, "Casual"));
        }

        [TestMethod]
        public void CheckSeasonMatching_AllSeasonsItem_ReturnsTrue()
        {
            Assert.IsTrue(FitcheckAnalysis1.CheckSeasonMatching(new List<string> { "All Seasons", "Summer" }, "Summer"));
        }

        [TestMethod]
        public void AnalyzeOutfit_CompleteMatchingOutfit_ScoresFullMarks()
        {
            List<FitcheckAnalysis1.AnalysisItem> items = new List<FitcheckAnalysis1.AnalysisItem>
        {
            new FitcheckAnalysis1.AnalysisItem { Category = "Tops", Color = "White", Style = "Casual", Season = "Summer" },
            new FitcheckAnalysis1.AnalysisItem { Category = "Bottoms", Color = "Black", Style = "Casual", Season = "Summer" },
            new FitcheckAnalysis1.AnalysisItem { Category = "Shoes", Color = "Grey", Style = "Casual", Season = "Summer" }
        };

            FitcheckAnalysis1.AnalysisReport report =
                new FitcheckAnalysis1().AnalyzeOutfit(items, "Casual", "Summer");

            Assert.AreEqual(100, report.Score);
        }

        [TestMethod]
        public void AnalyzeOutfit_NoShoes_IsNotCompleteAndSuggestsShoes()
        {
            List<FitcheckAnalysis1.AnalysisItem> items = new List<FitcheckAnalysis1.AnalysisItem>
        {
            new FitcheckAnalysis1.AnalysisItem { Category = "Tops", Color = "White", Style = "Casual", Season = "Summer" },
            new FitcheckAnalysis1.AnalysisItem { Category = "Bottoms", Color = "Black", Style = "Casual", Season = "Summer" }
        };

            FitcheckAnalysis1.AnalysisReport report =
                new FitcheckAnalysis1().AnalyzeOutfit(items, "Casual", "Summer");

            Assert.IsFalse(report.IsComplete);
            Assert.AreEqual("Add a pair of shoes to complete your outfit.", report.Tip);
        }
    }
}