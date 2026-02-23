using Microsoft.IdentityModel.Tokens;
using Microsoft.Win32;
using Pract3.DB;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Pract3
{
    /// <summary>
    /// Логика взаимодействия для AddEditWindow.xaml
    /// </summary>
    public partial class AddEditWindow : Window
    {
        TradeZad3Context _db = new TradeZad3Context();
        Product _product;
        OpenFileDialog open = new OpenFileDialog();

        public AddEditWindow()
        {
            InitializeComponent();

            if (Data.product == null)
            {
                addEditWindow.Title = "Добавить запись";
                tbProductArticleNumber.IsReadOnly = false;
                _product = new Product();
            }
            else
            {
                addEditWindow.Title = "Изменить запись";
                tbProductArticleNumber.IsReadOnly = true;
                _product = _db.Products.Find(Data.product.ProductArticleNumber);
            }

            if (_product.ProductPhoto != null)
            {
                btnPhotoButton.Content = "Изменить фото";
            }
            else
            {
                btnPhotoButton.Content = "Загрузить фото";
            }
            addEditWindow.DataContext = _product;
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            StringBuilder error = new StringBuilder();

            if (string.IsNullOrEmpty(tbProductArticleNumber.Text)) error.AppendLine("Поле артикул не может быть пустым");
            if (string.IsNullOrEmpty(tbProductName.Text)) error.AppendLine("Поле название не может быть пустым");
            if (string.IsNullOrEmpty(tbProductUnitOfMeasurment.Text)) error.AppendLine("Поле еденица измерения не может быть пустым");
            if (string.IsNullOrEmpty(tbProductCost.Text)) error.AppendLine("Поле цена не может быть пустым");
            if (decimal.TryParse(tbProductCost.Text, out decimal value) && value < 0) error.AppendLine("Поле цена не может быть отрицательным");
            if (string.IsNullOrEmpty(tbProductMaximumDiscontAmount.Text)) error.AppendLine("Поле максимальный размер скидки не может быть пустым");
            if (string.IsNullOrEmpty(tbProductManufacturer.Text)) error.AppendLine("Поле производитель не может быть пустым");
            if (string.IsNullOrEmpty(tbProductSupplier.Text)) error.AppendLine("Поле поставщик не может быть пустым");
            if (string.IsNullOrEmpty(tbProductDiscountAmount.Text)) error.AppendLine("Поле действующая скидка не может быть пустым");
            if (string.IsNullOrEmpty(tbProductQuantityInStock.Text)) error.AppendLine("Поле количетсво на складе не может быть пустым");
            if (string.IsNullOrEmpty(tbProductDescription.Text)) error.AppendLine("Поле комментарий не может быть пустым");
            if (string.IsNullOrEmpty(tbProductCategory.Text)) error.AppendLine("Поле категория не может быть пустым");

            byte discountAmount = Convert.ToByte(tbProductDiscountAmount.Text);
            _product.ProductDiscountAmount = discountAmount;

            if (error.Length > 0)
            {
                MessageBox.Show(error.ToString(), "Ошибка: ");
                return;
            }

            try
            {
                if (open.SafeFileName.Length != 0)
                {
                    string newNamePhoto = Directory.GetCurrentDirectory() + "\\image\\" + open.SafeFileName;
                    File.Copy(open.FileName, newNamePhoto, true);
                    _product.ProductPhoto = open.SafeFileName;
                }
            }
            catch { }

            try
            {
                if (Data.product == null)
                {
                    _db.Products.Add(_product);
                    _db.SaveChanges();
                }
                else
                {
                    _db.SaveChanges();
                }
                this.Close();
            }
            catch (Exception ex)
            {
                _db.Products.Remove(_product);
                MessageBox.Show(ex.Message.ToString());
            }
        }

        private void btnAddPhoto_Click(object sender, RoutedEventArgs e)
        {
            open.Filter = "Все файлы |*.*| Файлы *.jpg|*.jpg";
            open.FilterIndex = 2;
            if (open.ShowDialog() == true)
            {
                BitmapImage photoImage = new BitmapImage(new Uri(open.FileName));
                imgPhoto.Source = photoImage;
                btnPhotoButton.Content = "Изменить фото";
            }
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            Data.product = null;
            Close();
        }
    }
}
