
using BusinessLogic;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace PPM.UI
{
    public class ProjectUI
    {
        public ProjectUI()
        {

        }
        Projects p = new Projects();
        public Projects AddProject()
        {

            try
            {
                Console.WriteLine("Enter the Project ID : ");
                p.projectId = Convert.ToInt32(Console.ReadLine());

                Console.WriteLine("Enter the Project Name : ");
                p.projectName = Console.ReadLine();

                Console.WriteLine("Enter the Project Description : ");
                p.description = Console.ReadLine();


                try
                {
                    Console.Write("Enter Start Date (Format YYYY-MM-DD) : ");
                    p.startDate = Convert.ToDateTime(Console.ReadLine());
                    Console.Write("Enter End Date (Format YYYY-MM-DD) : ");
                    p.endDate = Convert.ToDateTime(Console.ReadLine());

                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message + "Enter the Date Formate i.e:year-month-date ");
                    Console.Write("Enter Start Date (Format YYYY-MM-DD) : ");
                    p.startDate = Convert.ToDateTime(Console.ReadLine());
                    Console.Write("Enter End Date (Format YYYY-MM-DD) : ");
                    p.endDate = Convert.ToDateTime(Console.ReadLine());
                }
                

            }
            catch (Exception ex)
            {
                Console.WriteLine("Please enter the Numeric value only");
                Console.WriteLine(ex.Message);
            }
            return p;
        }
        public void ViewProjects(List<Projects> project)
        {
            Console.WriteLine(" Project Details are : ");
            for (int i = 0; i < project.Count; i++)
            {
                Console.WriteLine("   Project ID : " + project[i].projectId);
                Console.WriteLine("   Name Of Project : " + project[i].projectName);
                Console.WriteLine("   Project Description : " + project[i].description);
                Console.WriteLine("   Start date : " + project[i].startDate);
                Console.WriteLine("   End date : " + project[i].endDate);
            }
        }

        public void ViewProjectDetails(List<Projects> project)
        {
            Console.WriteLine(" Project Details are :");
            for (int i = 0; i < project.Count; i++)
            {
                Console.WriteLine(" Project Id : " + project[i].projectId);
                Console.WriteLine(" Project Name : " + project[i].projectName);
                Console.WriteLine(" Project Start date : " + project[i].startDate);
                Console.WriteLine(" Project End date : " + project[i].endDate);
                Console.WriteLine(" Employees : ");
                for (int j = 0; j < project[i].employeeToProject.Count; j++)
                {
                    Console.WriteLine(" Employee Id :   " + project[i].employeeToProject[j].employeeId + " Employee Name :  " + project[i].employeeToProject[j].firstName + " " + project[i].employeeToProject[j].lastName + "   Employee Address : " + project[i].employeeToProject[j].address + " Employee EmailId : " + project[i].employeeToProject[j].email);
                    Console.WriteLine(" Role Id : " + project[i].employeeToProject[j].role.roleId);
                    Console.WriteLine(" Role Name : " + project[i].employeeToProject[j].role.roleName);


                }

            }
        }



    }
}

