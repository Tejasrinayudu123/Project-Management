using BusinessLogic;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PPM.UI;

namespace DAL
{
    public class EmployeeDAL
    {
        static string cs = ConfigurationManager.ConnectionStrings["database"].ConnectionString;
        private SqlDataAdapter adapt;
        EmployeeUI employeeUI=new EmployeeUI();
       
        public void SaveEmployeeData()
        {

            SqlConnection cn = new SqlConnection(cs);
            cn.Open();
            Console.WriteLine("Connection established...!");
            Employees e = new Employees();
            e = employeeUI.AddEmployee();

            string query = "insert into Employee values(" + e.employeeId + ",'" + e.firstName + "','" + e.lastName + "','" + e.email + "'," + e.phoneNo + ",'" + e.address + "')";
            Console.WriteLine(query);
            SqlCommand cmd = new SqlCommand(query, cn);
            int result = cmd.ExecuteNonQuery();
            Console.WriteLine("( " + result + " row(s) affected)");

        }
        public void ReadEmployeeData()
        {
            using (SqlConnection cn = new SqlConnection(cs))
            {
                cn.Open();
                string query = "SELECT * FROM Employee";
                SqlCommand sqlCommand = new SqlCommand(query, cn);
                SqlDataReader reader = sqlCommand.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        Console.WriteLine("{0} {1} {2} {3} {4} {5} \n", reader["EmployeeId"], reader["FirstName"], reader["LastName"], reader["EmailId"], reader["PhoneNumber"], reader["Address"]);

                    }
                }

                cn.Close();
            }

        }
        public void DeleteEmployeeById(int eid)
        {

            string query = "delete from Employee where EmployeeId = " + eid + "";
            Console.WriteLine(query);
            SqlConnection cn = new SqlConnection(cs);
            cn.Open();
            Console.WriteLine("Connection established...!");
            SqlCommand cmd = new SqlCommand(query, cn);
            int result = cmd.ExecuteNonQuery();
            Console.WriteLine(result + "record deleted");
        }
        public void EmployeeById(int eid)
        {
            SqlConnection cn = new SqlConnection(cs);
            cn.Open();
            Console.WriteLine("Connection established...!");

            string query = "SELECT Employee.EmployeeId, FirstName, LastName, ProjectId FROM Employee JOIN ProjectDetails  ON Employee.EmployeeId = "+eid+"";
            Console.WriteLine(query);
            SqlCommand cmd = new SqlCommand(query, cn);
            SqlDataReader reader = cmd.ExecuteReader();
            if (reader.HasRows)
            {
                while (reader.Read())
                {
                    Console.WriteLine("{0} {1} {2} \n", reader["EmployeeId"], reader["FirstName"], reader["ProjectId"]);

                }
            }

            cn.Close();
        }
    }
}
