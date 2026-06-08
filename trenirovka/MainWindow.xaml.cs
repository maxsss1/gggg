using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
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
using trenirovka.Database;
using trenirovka.Models;

namespace trenirovka
{
    public partial class MainWindow : Window
    {
        private User currentUser;

        public MainWindow(User user)
        {
            InitializeComponent();

            currentUser = user;

            LoadProducts();
            LoadSuppliers();

            ConfigureRights();
        }

        private void ConfigureRights()
        {
            if (currentUser == null)
            {
                AddButton.Visibility =
                    Visibility.Collapsed;

                DeleteButton.Visibility =
                    Visibility.Collapsed;
            }
        }

        private void LoadProducts()
        {
            using AppDbContex db =
                new AppDbContex();

            ProductsGrid.ItemsSource =
                db.Products
                .Include(x => x.Supplier)
                .ToList();
        }

        private void LoadSuppliers()
        {
            using AppDbContex db =
                new AppDbContex();

            SupplierBox.ItemsSource =
                db.Suppliers.ToList();

            SupplierBox.DisplayMemberPath =
                "SupplierName";
        }

        private void FilterChanged(
            object sender,
            RoutedEventArgs e)
        {
            using AppDbContex db =
                new AppDbContex();

            var products =
                db.Products
                .Include(x => x.Supplier)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(
                SearchBox.Text))
            {
                products = products.Where(x =>
                    x.ProductName.Contains(
                        SearchBox.Text));
            }

            if (SupplierBox.SelectedItem
                is Supplier supplier)
            {
                products = products.Where(x =>
                    x.SupplierID ==
                    supplier.SupplierID);
            }

            ProductsGrid.ItemsSource =
                products.ToList();
        }

        private void Add_Click(
            object sender,
            RoutedEventArgs e)
        {
            using AppDbContex db =
                new AppDbContex();

            Product product =
                new Product
                {
                    ProductName = "Новый товар",
                    Category = "Обувь",
                    Description = "",
                    Manufacturer = "",
                    Unit = "шт",
                    Price = 1000,
                    Discount = 0,
                    QuantityInStock = 10,
                    SupplierID = 1
                };

            db.Products.Add(product);

            db.SaveChanges();

            LoadProducts();
        }

        private void Delete_Click(
            object sender,
            RoutedEventArgs e)
        {
            Product product =
                ProductsGrid.SelectedItem
                as Product;

            if (product == null)
                return;

            using AppDbContex db =
                new AppDbContex();

            bool exists =
                db.Orders.Any(x =>
                    x.ProductID ==
                    product.ProductID);

            if (exists)
            {
                MessageBox.Show(
                    "Товар присутствует в заказе");

                return;
            }

            Product dbProduct =
                db.Products.FirstOrDefault(x =>
                    x.ProductID ==
                    product.ProductID);

            if (dbProduct != null)
            {
                db.Products.Remove(dbProduct);

                db.SaveChanges();
            }

            LoadProducts();
        }

        private void Orders_Click(
            object sender,
            RoutedEventArgs e)
        {
            OrdersWindow window =
                new OrdersWindow();

            window.ShowDialog();

            LoadProducts();
        }

        private void Exit_Click(
            object sender,
            RoutedEventArgs e)
        {
            Login window =
                new Login();

            window.Show();

            Close();
        }

        private void Edit_Click(
            object sender,
            System.Windows.Input.MouseButtonEventArgs e)
        {
            Product product =
                ProductsGrid.SelectedItem
                as Product;

            if (product == null)
                return;

            MessageBox.Show(
                $"Товар: {product.ProductName}");
        }
    }
}
