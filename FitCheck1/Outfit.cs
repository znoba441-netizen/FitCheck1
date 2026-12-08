using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace FitCheck1
{
    public class Outfit
    {
        public int OutfitID;
        public int UserID;
        public string OutfitName;
        public bool IsFavorite;
        public string Occasion;
        public string Style;
        public string Season;

        public List<OutfitItem> OutfitItems { get; set; }
    = new List<OutfitItem>();

        public List<FitcheckAnalysis> FitcheckAnalyses { get; set; }
            = new List<FitcheckAnalysis>();

        public OutfitItem OutfitItem
        {
            get => default;
            set
            {
            }
        }

        public FitcheckAnalysis FitcheckAnalysis
        {
            get => default;
            set
            {
            }
        }

        public void EditOutfit()
        {
            throw new System.NotImplementedException();
        }

        public void RemoveOutfit()
        {
            throw new System.NotImplementedException();
        }

        public void SaveOutfit()
        {
            throw new System.NotImplementedException();
        }

        public void ViewOutfit()
        {
            throw new System.NotImplementedException();
        }

        public void AddToFavorites()
        {
            throw new System.NotImplementedException();
        }

        public void RemoveClothingItem()
        {
            throw new System.NotImplementedException();
        }

        public void AddClothingItem()
        {
            throw new System.NotImplementedException();
        }
    }
}