using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic
{
    public class Employees
    {
        public int employeeId { get; set; }
        public string firstName { get; set; }
        public string lastName { get; set; }
        public string email { get; set; }
        public int phoneNo { get; set; }
        public string address { get; set; }
        public Roles role = new Roles();

        public Employees()
        {
        }
        public Employees(int eid, string fname, string lname, string email, int phone, string address)
        {
            employeeId = eid;
            firstName = fname;
            lastName = lname;
            email = email;
            phoneNo = phone;
            address = address;

        }
        public Roles GetRole()
        {
            return role;
        }
        public void SetRole(Roles role)
        {
            this.role.roleId = role.roleId;
            this.role.roleName = role.roleName;
        }
        public int GetRoleId()
        {
            return role.roleId;
        }
    }
}

