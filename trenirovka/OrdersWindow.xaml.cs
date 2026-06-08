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
    public partial class OrdersWindow : Window
    {
        public OrdersWindow()
        {
            InitializeComponent();

            LoadOrders();
        }

        private void LoadOrders()
        {
            using AppDbContex db =
                new AppDbContex();

            OrdersGrid.ItemsSource =
                db.Orders
                .Include(x => x.User)
                .Include(x => x.Product)
                .ToList();
        }

        private void AddOrder_Click(object sender,RoutedEventArgs e)
        {
            using AppDbContex db =
                new AppDbContex();

            if (!db.Users.Any())
            {
                MessageBox.Show(
                    "Нет пользователей");

                return;
            }

            if (!db.Products.Any())
            {
                MessageBox.Show(
                    "Нет товаров");

                return;
            }

            Order order =
                new Order
                {
                    UserID =
                        db.Users.First().UserID,

                    ProductID =
                        db.Products.First().ProductID,

                    Quantity = 1,

                    Status = "Новый",

                    OrderDate = DateTime.Now
                };

            db.Orders.Add(order);

            db.SaveChanges();

            LoadOrders();
        }

        private void Back_Click(
            object sender,
            RoutedEventArgs e)
        {
            Close();
        }
    }
}