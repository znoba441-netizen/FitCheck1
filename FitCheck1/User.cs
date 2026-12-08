using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace FitCheck1
{
    public class User
    {
        public int UserID;
        public string Name;
        public int Age;
        public string Email;
        public string Password;
        public string Gender;

        public List<ClothingItem> ClothingItems { get; set; }
         = new List<ClothingItem>();

        public List<Outfit> Outfits { get; set; }
            = new List<Outfit>();

        public ClothingItem ClothingItem
        {
            get => default;
            set
            {
            }
        }

        public Outfit Outfit
        {
            get => default;
            set
            {
            }
        }

        public void CreateAccount()
        {
            throw new System.NotImplementedException();
        }

        public bool Login()
        {
            throw new System.NotImplementedException();
        }

        public void UpdateAccountDetails()
        {
            throw new System.NotImplementedException();
        }

        public void ChangePassword()
        {
            throw new System.NotImplementedException();
        }
    }
}