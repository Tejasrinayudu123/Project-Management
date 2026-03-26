
using BusinessLogic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace PPM.UI
{
    public class RoleUI
    {
        public Roles AddRole()
        {
            Roles r = new Roles();
            try
            {
                Console.WriteLine(" Enter the Role Id : ");
                r.roleId = Convert.ToInt32(Console.ReadLine());

                Console.WriteLine(" Enter the Role Name :  ");
                r.roleName = Console.ReadLine();


            }
            catch (Exception ex1)
            {
                Console.WriteLine("Please enter the Numeric value only");
                Console.WriteLine(ex1.Message);
            }
            return r;
        }

        public void ViewRole(List<Roles> roles)
        {
            try
            {
                for (int i = 0; i < roles.Count; i++)
                {
                    Console.WriteLine(" Role Id : " + roles[i].roleId);
                    Console.WriteLine(" Role Name : " + roles[i].roleName);
                }
            }
            catch (Exception ex1)
            {
                Console.WriteLine("Please enter the Numeric value only");
                Console.WriteLine(ex1.Message);
            }
        }

    }
}


