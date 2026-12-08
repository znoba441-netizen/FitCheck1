using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace FitCheck1
{
    public class ClothingItem
    {
        public int ItemID;
        public int UserID;
        public string Category;
        public string ItemName;
        public string style;
        public string Color;
        public string Size;
        public string Pattern;
        public string FabricType;
        public string Season;
        public string ImagePath;
        public string MyNotes;

        public List<OutfitItem> OutfitItems { get; set; }
        = new List<OutfitItem>();

        public OutfitItem OutfitItem
        {
            get => default;
            set
            {
            }
        }

        public void AddItem()
        {
            throw new System.NotImplementedException();
        }

        public void EditItem()
        {
            throw new System.NotImplementedException();
        }

        public void DeleteItem()
        {
            throw new System.NotImplementedException();
        }

        public void ViewItemDetails()
        {
            throw new System.NotImplementedException();
        }

        public void SearchItem()
        {
            throw new System.NotImplementedException();
        }
    }
}