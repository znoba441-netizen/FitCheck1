using System.Text;
using System;
using System.Collections.Generic;
using System.Data;
namespace FitCheck1.Tests
{
    [TestClass]
    public sealed class UserTests
    {
        [TestMethod]
        public void IsPasswordStrong_ValidPassword_ReturnsTrue()
        {
            // Arrange
            string password = "Abcdef1!";

            // Act
            bool result = User.IsPasswordStrong(password);

            // Assert
            Assert.IsTrue(result);
        }

        [TestMethod]
        public void IsPasswordStrong_TooShort_ReturnsFalse()
        {
            // Arrange
            string password = "Ab1!";

            // Act
            bool result = User.IsPasswordStrong(password);

            // Assert
            Assert.IsFalse(result);
        }

        [TestMethod]
        public void IsPasswordStrong_NoUppercase_ReturnsFalse()
        {
            // Arrange
            string password = "abcdef1!";

            // Act
            bool result = User.IsPasswordStrong(password);

            // Assert
            Assert.IsFalse(result);
        }

        [TestMethod]
        public void IsPasswordStrong_Empty_ReturnsFalse()
        {
            // Arrange
            string password = "";

            // Act
            bool result = User.IsPasswordStrong(password);

            // Assert
            Assert.IsFalse(result);
        }

        [TestMethod]
        public void IsValidEmail_CorrectFormat_ReturnsTrue()
        {
            // Arrange
            string email = "sara@example.com";

            // Act
            bool result = User.IsValidEmail(email);

            // Assert
            Assert.IsTrue(result);
        }

        [TestMethod]
        public void IsValidEmail_MissingAtSign_ReturnsFalse()
        {
            // Arrange
            string email = "sara.example.com";

            // Act
            bool result = User.IsValidEmail(email);

            // Assert
            Assert.IsFalse(result);
        }

        [TestMethod]
        public void VerifyPassword_CorrectPassword_ReturnsTrue()
        {
            // Arrange
            string stored = User.HashPassword("Abcdef1!");

            // Act
            bool result = User.VerifyPassword("Abcdef1!", stored);

            // Assert
            Assert.IsTrue(result);
        }

        [TestMethod]
        public void VerifyPassword_WrongPassword_ReturnsFalse()
        {
            // Arrange
            string stored = User.HashPassword("Abcdef1!");

            // Act
            bool result = User.VerifyPassword("Wrong1!x", stored);

            // Assert
            Assert.IsFalse(result);
        }

        [TestMethod]
        public void IsValidAge_150_ReturnsFalse()
        {
            // Arrange
            int age = 150;

            // Act
            bool result = User.IsValidAge(age);

            // Assert
            Assert.IsFalse(result);
        }
    }

    [TestClass]
    public sealed class ClothingItemTests
    {
        // Helper: builds a small table with two items for the search tests
        private static DataTable MakeItems()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("ItemName");
            dt.Columns.Add("Color");
            dt.Columns.Add("Category");
            dt.Columns.Add("style");
            dt.Rows.Add("Blue Shirt", "Blue", "Top", "Casual");
            dt.Rows.Add("Black Dress", "Black", "Dress", "Formal");
            return dt;
        }

        [TestMethod]
        public void SearchItem_MatchingName_ReturnsOneRow()
        {
            // Arrange
            DataTable items = MakeItems();

            // Act
            DataTable result = ClothingItem.SearchItem(items, "shirt");

            // Assert
            Assert.AreEqual(1, result.Rows.Count);
        }

        [TestMethod]
        public void SearchItem_NoMatch_ReturnsEmptyTable()
        {
            // Arrange
            DataTable items = MakeItems();

            // Act
            DataTable result = ClothingItem.SearchItem(items, "zzz");

            // Assert
            Assert.AreEqual(0, result.Rows.Count);
        }

        [TestMethod]
        public void SearchItem_EmptyText_ReturnsAllRows()
        {
            // Arrange
            DataTable items = MakeItems();

            // Act
            DataTable result = ClothingItem.SearchItem(items, "");

            // Assert
            Assert.AreEqual(2, result.Rows.Count);
        }

        [TestMethod]
        public void IsValidEmail_WithoutAtSymbol_ReturnsFalse()
        {
            // Arrange
            string email = "sara.gmail.com";

            // Act
            bool result = User.IsValidEmail(email);

            // Assert
            Assert.IsFalse(result);
        }

        [TestMethod]
        public void IsValidEmail_WithoutDomainDot_ReturnsFalse()
        {
            // Arrange
            string email = "sara@gmail";

            // Act
            bool result = User.IsValidEmail(email);

            // Assert
            Assert.IsFalse(result);
        }

        [TestMethod]
        public void IsValidEmail_Empty_ReturnsFalse()
        {
            // Arrange
            string email = "";

            // Act
            bool result = User.IsValidEmail(email);

            // Assert
            Assert.IsFalse(result);
        }

        [TestMethod]
        public void IsValidEmail_ValidEmail_ReturnsTrue()
        {
            // Arrange
            string email = "sara@gmail.com";

            // Act
            bool result = User.IsValidEmail(email);

            // Assert
            Assert.IsTrue(result);
        }

    }
}