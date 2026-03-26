using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Configuration;
using BusinessLogic;
using System.Data;
using PPM.UI;

namespace DAL
{
    public class ProjectDAL
    {
        static string cs = ConfigurationManager.ConnectionStrings["database"].ConnectionString;
        private SqlDataAdapter adapt;
        ProjectUI projectUI=new ProjectUI();
        

        public void SaveProjectData()
        {

            SqlConnection cn = new SqlConnection(cs);
            cn.Open();
            Console.WriteLine("Connection established...!");
            
            Projects p = new Projects();

            p=projectUI.AddProject();

            string query = "insert into Project values(" + p.projectId + ",'" + p.projectName + "','" + p.description + "','" + p.startDate + "','" + p.endDate + "')";

            Console.WriteLine(query);
            SqlCommand cmd = new SqlCommand(query, cn);
            int result = cmd.ExecuteNonQuery();
            Console.WriteLine("( " + result + " row(s) affected)");

        }
        public void ReadProjectData()
        {
            using (SqlConnection cn = new SqlConnection(cs))
            {
                cn.Open();
                SqlCommand sqlCommand = new SqlCommand("SELECT * FROM Project", cn);
                SqlDataReader reader = sqlCommand.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        Console.WriteLine("{0} {1} {2} {3} {4} \n", reader["ProjectId"], reader["ProjectName"], reader["ProjectDescription"], reader["ProjectStartDate"], reader["ProjectEndDate"]);

                    }
                }
                cn.Close();
            }

        }
        public void DeleteProjectById(int pid)
        {

            string query = "delete from Project where ProjectId = " + pid + "";
            Console.WriteLine(query);
            SqlConnection cn = new SqlConnection(cs);
            cn.Open();
            Console.WriteLine("Connection established...!");
            SqlCommand cmd = new SqlCommand(query, cn);
            int result = cmd.ExecuteNonQuery();
            Console.WriteLine(result + "record deleted");
        }

       

        public void AddEmployeeToProject(int eid, int pid, int rid)
        {

            string query = "insert into ProjectDetails values (" + eid + "," + pid + ","+rid+") ";
            Console.WriteLine(query);
            SqlConnection cn = new SqlConnection(cs);
            cn.Open();
            Console.WriteLine("Connection established...!");
            SqlCommand cmd = new SqlCommand(query, cn);
            int result = cmd.ExecuteNonQuery();
            Console.WriteLine(result + "record deleted");
        }
        public void ReadProjectDetails()
        {
            using (SqlConnection cn = new SqlConnection(cs))
            {
                cn.Open();
                SqlCommand sqlCommand = new SqlCommand("Select Employee.EmployeeId,FirstName,LastName, PhoneNumber,EmailId,Address,Project.ProjectId, ProjectName, ProjectStartDate, ProjectEndDate, ProjectDescription,Role.RoleId, RoleName From Employee Inner Join ProjectDetails ON ProjectDetails.EmployeeId = Employee.EmployeeId inner Join Project ON Project.ProjectId = ProjectDetails.ProjectId Inner Join Role ON Role.RoleId = ProjectDetails.RoleId", cn);
                SqlDataReader reader = sqlCommand.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        Console.WriteLine("{0} {1} {2} {3} {4} {5} {6} {7} {8} {9} {10} {11} {12} \n", reader["EmployeeId"], reader["FirstName"], reader["LastName"], reader["PhoneNumber"], reader["EmailId"], reader["Address"], reader["ProjectId"], reader["ProjectName"], reader["ProjectDescription"], reader["ProjectStartDate"], reader["ProjectEndDate"], reader["RoleId"], reader["RoleName"]);

                    }
                }
                cn.Close();
            }

        }
        public void ProjectById()
        {

        }
    }
}

