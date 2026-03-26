
using BusinessLogic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace PPM.UI
{
    public class EmployeeUI
    {
        public Employees AddEmployee()
        {
            Employees e = new Employees();
            try
            {
                Console.WriteLine("Enter the employee details :");

                Console.WriteLine(" * Enter the employee Id");
                int eid = Convert.ToInt32(Console.ReadLine());
                e.employeeId = eid;

                Console.WriteLine(" * Enter the emplyee first name ");
                string fname = Console.ReadLine();
                e.firstName = fname;

                Console.WriteLine(" * Enter the emplyee last name ");
                string lname = Console.ReadLine();
                e.lastName = lname;

                Console.WriteLine(" * Enter the emplyee email Id ");
                string email = Console.ReadLine();
                e.email = email;

                Console.WriteLine(" * Enter the emplyee phone number ");
                int phone = Convert.ToInt32(Console.ReadLine());
                e.phoneNo = phone;

                Console.WriteLine(" * Enter the emplyee address ");
                string addrss = Console.ReadLine();
                e.address = addrss;


            }
            catch (Exception ex)
            {
                Console.WriteLine(" Enter input proper value ");
                Console.WriteLine(ex.Message);
            }
            return e;
        }

        public void ViewEmployeeList(List<Employees> employee)
        {
            for (int i = 0; i < employee.Count; i++)
            {
                Console.WriteLine(" Employee Id " + employee[i].employeeId);
                Console.WriteLine(" Employee Name : " + employee[i].firstName + " " + employee[i].lastName);
                Console.WriteLine(" Employee Email Id : " + employee[i].email);
                Console.WriteLine(" Employee Phone No : " + employee[i].phoneNo);
                Console.WriteLine(" Employee Address : " + employee[i].address);
            }
        }

    }
}
