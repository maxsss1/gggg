using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace trenirovka.Models
{
    public class Role
    {
        public int RoleID { get; set; }

        public string RoleName { get; set; }

        public ICollection<User> Users { get; set; }
    }

}
