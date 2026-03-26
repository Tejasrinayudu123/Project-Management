using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic
{
    public class Roles
    {
        public int roleId { get; set; }
        public string roleName { get; set; }

        public List<Roles> roleToEmployee = new List<Roles>();


        public Roles()
        { 

        }

        public Roles(int roleId, string roleName)
        {
            this.roleId = roleId;
            this.roleName = roleName;

        }

    }
}
