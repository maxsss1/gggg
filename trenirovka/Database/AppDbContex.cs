using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using trenirovka.Models;

namespace trenirovka.Database
{

    public class AppDbContex : DbContext
    { 
        public DbSet<Role>Roles { get; set; }
        public DbSet<Order>Orders { get; set; }
        public DbSet<Product>Products { get; set; }
        public DbSet<User>Users { get; set; }
        public DbSet<Supplier>Suppliers { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseMySql(
                "server=localhost;port=3307;user=root;password=password;database=tovar;",
                new MySqlServerVersion(new Version(8, 0, 30)),
                mySqlOptions => mySqlOptions.EnableRetryOnFailure()
                );
        }

    }

}
