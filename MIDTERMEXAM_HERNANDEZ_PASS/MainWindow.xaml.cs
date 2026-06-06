using System.Collections.Generic;
using System.Windows;

namespace HERNANDEZ_MIDTERMS_EXAM
{
    public partial class MainWindow : Window
    {
        // LISTS
        List<Product> Products = new List<Product>();
        List<Product> Cart = new List<Product>();

        public MainWindow()
        {
            InitializeComponent();

            // SAMPLE DATA
            Products.Add(new Product
            {
                Id = 1,
                Name = "Laptop",
                Description = "Gaming Laptop",
                Price = 45000
            });

            Products.Add(new Product
            {
                Id = 2,
                Name = "Keyboard",
                Description = "Mechanical Keyboard",
                Price = 2500
            });

            RefreshData();
        }

        // REFRESH DATAGRIDS
        private void RefreshData()
        {
            AvailabaleITEMDataGrid.ItemsSource = null;
            AvailabaleITEMDataGrid.ItemsSource = Products;

            ShoppingCartDataGrid.ItemsSource = null;
            ShoppingCartDataGrid.ItemsSource = Cart;
        }

        // ADD ITEM
        private void AddITEMButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Product newProduct = new Product
                {
                    Id = int.Parse(IDTextBox.Text),
                    Name = NameTextBox.Text,
                    Description = DescriptionTextBox.Text,
                    Price = decimal.Parse(PriceTextBox.Text)
                };

                MessageBoxResult result = MessageBox.Show(
                    $"Add this product?\n\n" +
                    $"ID: {newProduct.Id}\n" +
                    $"Name: {newProduct.Name}\n" +
                    $"Description: {newProduct.Description}\n" +
                    $"Price: {newProduct.Price}",
                    "Confirm Add",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    Products.Add(newProduct);

                    RefreshData();

                    ClearFields();
                }
            }
            catch
            {
                MessageBox.Show("Please enter valid data.");
            }
        }

        // REMOVE ITEM
        // WORKS FOR BOTH AVAILABLE ITEMS AND SHOPPING CART
        private void RemoveITEMButton_Click(object sender, RoutedEventArgs e)
        {
            // REMOVE FROM AVAILABLE ITEMS
            if (AvailabaleITEMDataGrid.SelectedItem is Product availableSelected)
            {
                MessageBoxResult result = MessageBox.Show(
                    $"Remove this item?\n\n" +
                    $"ID: {availableSelected.Id}\n" +
                    $"Name: {availableSelected.Name}",
                    "Confirm Remove",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning);

                if (result == MessageBoxResult.Yes)
                {
                    Products.Remove(availableSelected);

                    RefreshData();
                }

                return;
            }

            // REMOVE FROM SHOPPING CART
            if (ShoppingCartDataGrid.SelectedItem is Product cartSelected)
            {
                MessageBoxResult result = MessageBox.Show(
                    $"Remove this item from cart?\n\n" +
                    $"ID: {cartSelected.Id}\n" +
                    $"Name: {cartSelected.Name}",
                    "Confirm Remove",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning);

                if (result == MessageBoxResult.Yes)
                {
                    Cart.Remove(cartSelected);

                    RefreshData();
                }

                return;
            }

            MessageBox.Show("Select an item first.");
        }

        // ADD TO CART
        private void AddCARTButton_Click(object sender, RoutedEventArgs e)
        {
            if (AvailabaleITEMDataGrid.SelectedItem is Product selected)
            {
                MessageBoxResult result = MessageBox.Show(
                    $"Add this item to cart?\n\n" +
                    $"ID: {selected.Id}\n" +
                    $"Name: {selected.Name}",
                    "Confirm Add To Cart",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    Product cartItem = new Product
                    {
                        Id = selected.Id,
                        Name = selected.Name,
                        Description = selected.Description,
                        Price = selected.Price
                    };

                    Cart.Add(cartItem);

                    RefreshData();
                }
            }
            else
            {
                MessageBox.Show("Select an item from Available Items.");
            }
        }

        // CLEAR
        private void ClearButton_Click(object sender, RoutedEventArgs e)
        {
            ClearFields();
        }

        // CLEAR METHOD
        private void ClearFields()
        {
            IDTextBox.Clear();
            NameTextBox.Clear();
            DescriptionTextBox.Clear();
            PriceTextBox.Clear();
        }
    }

    // PRODUCT CLASS
    public class Product
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public decimal Price { get; set; }
    }
}
