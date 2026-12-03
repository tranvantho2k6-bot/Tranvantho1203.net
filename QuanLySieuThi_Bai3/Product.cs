using System;
using System.ComponentModel;

namespace QuanLySieuThi_Bai3
{
    public class Product : INotifyPropertyChanged
    {
        private string productId;
        private string productName;
        private string category;
        private decimal price;
        private int quantity;
        private string imagePath;

        public string ProductId { get { return productId; } set { productId = value; OnPropertyChanged("ProductId"); } }
        public string ProductName { get { return productName; } set { productName = value; OnPropertyChanged("ProductName"); } }
        public string Category { get { return category; } set { category = value; OnPropertyChanged("Category"); } }
        public decimal Price { get { return price; } set { price = value; OnPropertyChanged("Price"); } }
        public int Quantity { get { return quantity; } set { quantity = value; OnPropertyChanged("Quantity"); } }
        public string ImagePath { get { return imagePath; } set { imagePath = value; OnPropertyChanged("ImagePath"); } }

        public event PropertyChangedEventHandler PropertyChanged;

        private void OnPropertyChanged(string propertyName)
        {
            if (PropertyChanged != null)
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
        }

        public static string CreateId()
        {
            return "SP" + DateTime.Now.ToString("yyyyMMddHHmmssfff");
        }
    }
}
