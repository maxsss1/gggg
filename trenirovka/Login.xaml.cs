using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using trenirovka.Models;
using trenirovka;
using trenirovka.Database;
using System;

namespace trenirovka
{
    public partial class Login : Window
    {
        public Login()
        {
            InitializeComponent();
        }

        private void Login_Click(object sender, RoutedEventArgs e)
        {
            using AppDbContex db = new AppDbContex();

            var user = db.Users.FirstOrDefault(x =>
                x.Login == LoginBox.Text &&
                x.Password == PasswordBox.Password);

            if (user == null)
            {
                MessageBox.Show("Неверный логин или пароль");
                return;
            }

            ProductsWindow productsWindow =
                new ProductsWindow(null);

            productsWindow.Show();

            this.Close();
        }

        private void Guest_Click(
            object sender,
            RoutedEventArgs e)
        {
            ProductsWindow window =
                new ProductsWindow(null);

            window.Show();

            Close();
        }
    }
}