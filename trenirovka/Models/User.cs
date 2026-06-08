using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace trenirovka.Models
{
    public class User
    {
        public int UserID { get; set; }

        public string FullName { get; set; }

        public string Login { get; set; }

        public string Password { get; set; }

        public int RoleID { get; set; }

        public Role Role { get; set; }

        public ICollection<Order> Orders { get; set; }
    }
}
