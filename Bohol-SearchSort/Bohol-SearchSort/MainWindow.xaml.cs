using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Bohol_SearchSort
{
    public partial class MainWindow : Window
    {
        public ObservableCollection<Shop> Products { get; set; }
        public ObservableCollection<Shopping> Carts { get; set; }

        private bool sortPrice = false;

        public class Shop
        {
            public int ID { get; set; }
            public string Product { get; set; } = "";
            public string Description { get; set; } = "";
            public int Price { get; set; }
        }


        public class Shopping
        {
            public int ID { get; set; }
            public string Product { get; set; } = "";
            public string Description { get; set; } = "";
            public int Price { get; set; }
        }
        

        public MainWindow()
        {
            InitializeComponent();

            
            Products = new ObservableCollection<Shop>
            {
                new Shop { ID = 1, Product = "Keychains", Description = "Accessories", Price = 20},
                new Shop { ID = 2, Product = "Pen", Description = "Supplies", Price = 50},
                new Shop { ID = 3, Product = "Skirt", Description = "Cloth", Price = 125}
            };
            this.DataContext = this;

            Carts = new ObservableCollection<Shopping>();

            ShopGrid.ItemsSource = Products;
            ShoppingGrid.ItemsSource = Carts;

            SearchBox.TextChanged += TextBox_TextChanged;
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(NameTextBox.Text) &&
                    !string.IsNullOrWhiteSpace(DescTextBox.Text) &&
                    !string.IsNullOrWhiteSpace(IDTextBox.Text) &&
                    !string.IsNullOrWhiteSpace(PriceTextBox.Text))
                {
                    if (NameTextBox.Text.Any(char.IsDigit) || DescTextBox.Text.Any(char.IsDigit))
                    {
                        throw new FormatException("Invalid input.");
                    }
                    Products.Add(new Shop
                    {
                        ID = int.Parse(IDTextBox.Text),
                        Product = NameTextBox.Text,
                        Description = DescTextBox.Text,
                        Price = int.Parse(PriceTextBox.Text),
                    });

                    IDTextBox.Text = "";
                    NameTextBox.Text = "";
                    DescTextBox.Text = "";
                    PriceTextBox.Text = "";

                }
            }
            catch (FormatException)
            {
                MessageBox.Show("Please enter valid values.");

                IDTextBox.Text = "";
                NameTextBox.Text = "";
                DescTextBox.Text = "";
                PriceTextBox.Text = "";
            }

            

        }

        private void RemoveButton_Click(object sender, RoutedEventArgs e)
        {
            Shop selectedMenu = ShopGrid.SelectedItem as Shop;
            if (selectedMenu != null)
            {
                Products.Remove(selectedMenu);
            }
            else
            {
                MessageBox.Show("Please select an item to remove.");
            }
        }

        private void ClearButton_Click(object sender, RoutedEventArgs e)
        {
            IDTextBox.Text = "";
            NameTextBox.Text = "";
            DescTextBox.Text = "";
            PriceTextBox.Text = "";
        }

        private void AddCartButton_Click(object sender, RoutedEventArgs e)
        {
            Shop selectedItem = ShopGrid.SelectedItem as Shop;
            if (selectedItem != null)
            {
                if (MessageBox.Show($"Are you sure you want to add {selectedItem.Product} to the cart?",
                    "Confirmation", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                {
                    Shopping newItemForCart = new Shopping
                    {
                        ID = selectedItem.ID,
                        Product = selectedItem.Product,
                        Description = selectedItem.Description,
                        Price = selectedItem.Price,
                    };

                    Carts.Add(newItemForCart);
                    ShoppingGrid.Items.Refresh();
                    MessageBox.Show($"Added {selectedItem.Product} to cart.");

                }

                else
                {
                    MessageBox.Show($"Failed to add {selectedItem.Product} to cart.");
                }
            }

            else
            {
                MessageBox.Show("Please select an item from the product list.");
            }
        }



        private void RemoveCartButton_Click(object sender, RoutedEventArgs e)
        {
            Shopping selectedItem = ShoppingGrid.SelectedItem as Shopping;
            if (selectedItem != null)
            {
                if (MessageBox.Show($"Are you sure you want to remove {selectedItem.Product} from the cart?",
                    "Confirmation", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                    Carts.Remove(selectedItem);

                ShoppingGrid.Items.Refresh();
            }
            else
            {
                MessageBox.Show("Please select an item to remove.");
            }
        }

        private void TextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (!IsLoaded) return; 

            string input = (SearchBox.Text ?? "").Trim();

            if (string.IsNullOrWhiteSpace(input))
            {
                ShopGrid.ItemsSource = Products;
                return;
            }

            List<Shop> filtered = Products
     .Where(p =>
         p.Product?.IndexOf(input, StringComparison.OrdinalIgnoreCase) >= 0
     )
     .ToList();

            ShopGrid.ItemsSource = filtered;
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            sortPrice = !sortPrice;

            if (sortPrice)
            {
                ShopGrid.ItemsSource = Products.OrderBy(p => p.Price).ToList();
                ((Button)sender).Content = "Sort by Price +";
            }
            else
            {
                ShopGrid.ItemsSource = Products.OrderByDescending(p => p.Price).ToList();
                ((Button)sender).Content = "Sort by Price -";
            }
        }
    }

}
