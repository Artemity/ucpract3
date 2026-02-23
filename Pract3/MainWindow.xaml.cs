using Microsoft.EntityFrameworkCore;
using Pract3.DB;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace Pract3
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        DispatcherTimer timer;
        int count;

        public MainWindow()
        {
            InitializeComponent();

            timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromMilliseconds(1);
            timer.Tick += Timer_Tick;
        }

        private void Timer_Tick(object? sender, EventArgs e)
        {
            SearchProduct();
        }

        private void SearchProduct()
        {
            List<Product> listProducts = (List<Product>)listView.ItemsSource;
            var search = listProducts.Where(p => p.ProductName.Contains(tbSeatch.Text) || 
            p.ProductDescription.Contains(tbSeatch.Text) || 
            p.ProductManufacturer.Contains(tbSeatch.Text));
            if (search.Count() > 0)
            {
                var item = search.First();
                listView.SelectedItem = item;
                listView.ScrollIntoView(item);
            }
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            LoadBinListView();
            SorterProductCount(true);
            authorizationWindow_Loaded();
        }

        private void authorizationWindow_Loaded()
        {
            AutorizationWindow autorizationWindow = new AutorizationWindow();
            autorizationWindow.Owner = this;
            autorizationWindow.ShowDialog();
            if(Data.Login == false) Close();
            if (Data.UserSurname == "Гость")
            {
                userInfo.Text = "Гость";
                functionalButtons.IsEnabled = false;
            }
            else if (Data.Right == "Администратор")
            {
                functionalButtons.IsEnabled = true;
                userInfo.Text = Data.UserSurname + " " + Data.UserName + " " + Data.UserPatronymic;
            }
            else
            {
                functionalButtons.IsEnabled = false;
                userInfo.Text = Data.UserSurname + " " + Data.UserName + " " + Data.UserPatronymic;
            }
        }

        private void LoadBinListView()
        {
            using (TradeZad3Context _db = new TradeZad3Context())
            {
                int selectedIndex = listView.SelectedIndex;

                listView.ItemsSource = _db.Products.ToList();
                count = _db.Products.Count();
                tbSchetchik.Text = $"Всего записей: {count}";

                if (selectedIndex != -1)
                {
                    if (selectedIndex >= listView.Items.Count) selectedIndex--;
                    listView.SelectedIndex = selectedIndex;
                    listView.ScrollIntoView(listView.SelectedItem);
                }

                listView.Focus();
            }
        }

        private void btnOpenAutorizationWindow_Click(object sender, RoutedEventArgs e)
        {
            authorizationWindow_Loaded();
        }

        private void tbSeatch_GotFocus(object sender, RoutedEventArgs e)
        {
            timer.Start();
        }

        private void tbSeatch_LostFocus(object sender, RoutedEventArgs e)
        {
            timer.Stop();
        }

        private void btnAddProduct_Click(object sender, RoutedEventArgs e)
        {
            Data.product = null;
            AddEditWindow addEditWindow = new AddEditWindow();
            addEditWindow.Owner = this;
            addEditWindow.ShowDialog();
            LoadBinListView();
        }

        private void btnEditProduct_Click(object sender, RoutedEventArgs e)
        {
            if (listView.SelectedItem != null)
            {
                Data.product = (Product)listView.SelectedItem;
                AddEditWindow addEditWindow = new AddEditWindow();
                addEditWindow.Owner = this;
                addEditWindow.ShowDialog();
                LoadBinListView();
            }
        }

        private void btnDeleteProduct_Click(object sender, RoutedEventArgs e)
        {
            if (listView.SelectedItem != null)
            {
                MessageBoxResult result;
                result = MessageBox.Show("Удалить запись?", "Удаление записи", MessageBoxButton.YesNo, MessageBoxImage.Warning);
                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        Product row = (Product)listView.SelectedItem;
                        if (row != null)
                        {
                            using (TradeZad3Context _db = new TradeZad3Context())
                            {
                                _db.Products.Remove(row);
                                _db.SaveChanges();
                            }
                        }
                        LoadBinListView();
                    }
                    catch
                    {
                        MessageBox.Show("Ошибка удаления");
                    }
                }
            }
        }

        private void btnProductCount_Click(object sender, RoutedEventArgs e)
        {
            if (Data.isFiltered == true)
            {
                Data.isFiltered = false;
                btnProductCount.Content = "Цена ˅";
                SorterProductCount(false);
            }
            else if (Data.isFiltered == false)
            {
                Data.isFiltered = true;
                btnProductCount.Content = "Цена ˄";
                SorterProductCount(true);
            }
        }

        private void SorterProductCount(bool isSortedAscending)
        {
            using (TradeZad3Context _db = new TradeZad3Context())
            {
                var query = _db.Products.AsQueryable();
                
                if (isSortedAscending)
                {
                    query = query.OrderBy(p =>p.ProductCost);
                }
                else
                {
                    query = query.OrderByDescending(p => p.ProductCost);
                }

                var filteredList = query.ToList();
                listView.ItemsSource = filteredList;
            }
        }
    }
}