
using System;
using System.ComponentModel;
using System.IO;
using System.Runtime.CompilerServices;

namespace QuanLyKho
{
    public class Product : INotifyPropertyChanged
    {
        private string productId;
        private string productName;
        private string category;
        private decimal price;
        private int quantity;
        private string imagePath;

        public string ProductId
        {
            get { return productId; }
            set
            {
                productId = value;
                OnPropertyChanged();
            }
        }

        public string ProductName
        {
            get { return productName; }
            set
            {
                productName = value;
                OnPropertyChanged();
            }
        }

        public string Category
        {
            get { return category; }
            set
            {
                category = value;
                OnPropertyChanged();
            }
        }

        public decimal Price
        {
            get { return price; }
            set
            {
                price = value;
                OnPropertyChanged();
            }
        }

        public int Quantity
        {
            get { return quantity; }
            set
            {
                quantity = value;
                OnPropertyChanged();
            }
        }

        public string ImagePath
        {
            get { return imagePath; }
            set
            {
                imagePath = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(ImageFileName));
            }
        }

        // Chỉ lấy tên file ảnh để hiển thị trên DataGridView.
        public string ImageFileName
        {
            get
            {
                return string.IsNullOrEmpty(ImagePath)
                    ? ""
                    : Path.GetFileName(ImagePath);
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        // Thông báo khi thuộc tính thay đổi.
        protected void OnPropertyChanged(
            [CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(
                this,
                new PropertyChangedEventArgs(propertyName));
        }
    }
}
