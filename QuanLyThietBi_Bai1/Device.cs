using System;
using System.ComponentModel;

namespace QuanLyThietBi_Bai1
{
    public class Device : INotifyPropertyChanged
    {
        private string deviceId;
        private string deviceName;
        private string category;
        private decimal price;
        private int quantity;

        public string DeviceId
        {
            get { return deviceId; }
            set { deviceId = value; OnPropertyChanged("DeviceId"); }
        }

        public string DeviceName
        {
            get { return deviceName; }
            set { deviceName = value; OnPropertyChanged("DeviceName"); }
        }

        public string Category
        {
            get { return category; }
            set { category = value; OnPropertyChanged("Category"); }
        }

        public decimal Price
        {
            get { return price; }
            set { price = value; OnPropertyChanged("Price"); }
        }

        public int Quantity
        {
            get { return quantity; }
            set { quantity = value; OnPropertyChanged("Quantity"); }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        private void OnPropertyChanged(string propertyName)
        {
            if (PropertyChanged != null)
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
        }

        public static string CreateId()
        {
            return "TB" + DateTime.Now.ToString("yyyyMMddHHmmssfff");
        }
    }
}
