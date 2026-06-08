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
    public partial class AddEditProductWindow : Window
    {
        private Product product;

        public AddEditProductWindow(Product selectedProduct = null)
        {
            InitializeComponent();

            product = selectedProduct;

            if (product != null)
            {
                NameBox.Text = product.ProductName;
                DescriptionBox.Text = product.Description;
                PriceBox.Text = product.Price.ToString();
                QuantityBox.Text = product.QuantityInStock.ToString();
                DiscountBox.Text = product.Discount.ToString();
            }
        }

        private void Save_Click(object sender,
            RoutedEventArgs e)
        {
            using AppDbContex db =
                new AppDbContex();

            if (product == null)
            {
                product = new Product();

                db.Products.Add(product);
            }
            else
            {
                product = db.Products.Find(
                    product.ProductID);
            }

            product.ProductName =
                NameBox.Text;

            product.Description =
                DescriptionBox.Text;

            product.Price =
                decimal.Parse(PriceBox.Text);

            product.QuantityInStock =
                int.Parse(QuantityBox.Text);

            product.Discount =
                int.Parse(DiscountBox.Text);

            db.SaveChanges();

            Close();
        }
    }
}