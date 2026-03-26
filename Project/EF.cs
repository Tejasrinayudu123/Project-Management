using BusinessLogic;
using PPM.UI;
using System;
using System.Collections.Generic;
using System.Data.Entity.Validation;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project
{
    public class EF
    {
        ProjectUI projectUI = new ProjectUI();
        EmployeeUI emp = new EmployeeUI();
            
        public void AddEmployee()
        {
            var context = new PROLIFICSPROJECTMANAGEMENTEntities();
            var employee = new Employee();
            {
                Console.WriteLine(" * Enter the employee Id");
                int eid = Convert.ToInt32(Console.ReadLine());
                employee.EmployeeId = eid;

                Console.WriteLine(" * Enter the emplyee first name ");
                string fname = Console.ReadLine();
                employee.FirstName = fname;

                Console.WriteLine(" * Enter the emplyee last name ");
                string lname = Console.ReadLine();
                employee.LastName = lname;

                Console.WriteLine(" * Enter the emplyee email Id ");
                string email = Console.ReadLine();
                employee.EmailId = email;

                Console.WriteLine(" * Enter the emplyee phone number ");
                int phone = Convert.ToInt32(Console.ReadLine());
                employee.PhoneNumber = phone;

                Console.WriteLine(" * Enter the emplyee address ");
                string addrss = Console.ReadLine();
                employee.Address = addrss;
            }
            context.Employees.Add(employee);
            context.SaveChanges();
            Console.WriteLine("Data Inserted....!");
        }
        public void ViewEmployees()
        {
            Console.WriteLine("Employee Details : ");
            using (PROLIFICSPROJECTMANAGEMENTEntities ppm = new PROLIFICSPROJECTMANAGEMENTEntities())
            {
                List<Employee> listStudents = ppm.Employees.ToList();
                Console.WriteLine();
                foreach (Employee s in listStudents)
                {
                    Console.WriteLine($" Name = {s.FirstName} {s.LastName}, Email {s.EmailId}, Mobile {s.Address}");
                }
                Console.ReadKey();
            }
            /*using (var cont = new PROLIFICSPROJECTMANAGEMENTEntities())
            {
                var result = cont.Employees;
                foreach (var item in result)
                {
                    Console.WriteLine("Id : " + item.EmployeeId);
                }
                Console.ReadKey();
            }*/
        }
        public void DeleteEmployee(int id)
        {

            PROLIFICSPROJECTMANAGEMENTEntities ppm = new PROLIFICSPROJECTMANAGEMENTEntities();
            Employee employee = ppm.Employees.FirstOrDefault(s => s.EmployeeId.Equals(id));
            ppm.Employees.Remove(employee);
            ppm.SaveChanges();
            Console.WriteLine("Employee Deleted....!");
        }
    }
    public class ProjectEf
    {
        public void AddProject()
        {
            var context = new PROLIFICSPROJECTMANAGEMENTEntities();
            var project = new Project();
            {

                try
                {
                    Console.WriteLine("Enter the Project ID : ");
                    project.ProjectId = Convert.ToInt32(Console.ReadLine());

                    Console.WriteLine("Enter the Project Name : ");
                    project.ProjectName = Console.ReadLine();

                    Console.WriteLine("Enter the Project Description : ");
                    project.ProjectDescription = Console.ReadLine();


                    try
                    {
                        Console.Write("Enter Start Date (Format YYYY-MM-DD) : ");
                        project.ProjectStartDate = Console.ReadLine();
                        Console.Write("Enter End Date (Format YYYY-MM-DD) : ");
                        project.ProjectEndDate = Console.ReadLine();

                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex.Message + "Enter the Date Formate i.e:year-month-date ");
                        Console.Write("Enter Start Date (Format YYYY-MM-DD) : ");
                        project.ProjectStartDate = Console.ReadLine();
                        Console.Write("Enter End Date (Format YYYY-MM-DD) : ");
                        project.ProjectEndDate = Console.ReadLine();
                    }


                }
                catch (Exception ex)
                {
                    Console.WriteLine("Please enter the Numeric value only");
                    Console.WriteLine(ex.Message);
                }
            }
            context.Projects.Add(project);
            context.SaveChanges();
            Console.WriteLine("Data Inserted....!");
        }
        public void ViewProjects()
        {
            Console.WriteLine("Project Details : ");
            using (PROLIFICSPROJECTMANAGEMENTEntities ppm = new PROLIFICSPROJECTMANAGEMENTEntities())
            {
                List<Project> listStudents = ppm.Projects.ToList();
                Console.WriteLine();
                foreach (Project s in listStudents)
                {
                    Console.WriteLine($" ProjectId = {s.ProjectId}, ProjectName {s.ProjectName}, ProjectDescription {s.ProjectDescription}, ProjectStartDate {s.ProjectStartDate}, ProjectEndDate {s.ProjectEndDate}");
                }
                Console.ReadKey();
            }
        }
        public void DeleteProjects(int id)
        {

            PROLIFICSPROJECTMANAGEMENTEntities ppm = new PROLIFICSPROJECTMANAGEMENTEntities();
            Project project = ppm.Projects.FirstOrDefault(s => s.ProjectId.Equals(id));
            ppm.Projects.Remove(project);
            ppm.SaveChanges();
            Console.WriteLine("Project Deleted....!");
        }
    }
    public class RoleEf
    {
        public void AddRole()
        {
            var context = new PROLIFICSPROJECTMANAGEMENTEntities();
            var role = new Role();
            {
                try
                {
                    Console.WriteLine(" Enter the Role Id : ");
                    role.RoleId = Convert.ToInt32(Console.ReadLine());

                    Console.WriteLine(" Enter the Role Name :  ");
                    role.RoleName = Console.ReadLine();


                }
                catch (Exception ex1)
                {
                    Console.WriteLine("Please enter the Numeric value only");
                    Console.WriteLine(ex1.Message);
                }
            }
                context.Roles.Add(role);
            context.SaveChanges();
            Console.WriteLine("Data Inserted....!");
        }
        public void ViewProjects()
        {
            Console.WriteLine("Role Details : ");
            using (PROLIFICSPROJECTMANAGEMENTEntities ppm = new PROLIFICSPROJECTMANAGEMENTEntities())
            {
                List<Role> role = ppm.Roles.ToList();
                Console.WriteLine();
                foreach (Role r in role)
                {
                    Console.WriteLine($" RoleId = {r.RoleId}, RoleName {r.RoleName}");
                }
                Console.ReadKey();
            }
        }
        public void DeleteRoles(int id)
        {

            PROLIFICSPROJECTMANAGEMENTEntities ppm = new PROLIFICSPROJECTMANAGEMENTEntities();
            Role role = ppm.Roles.FirstOrDefault(r => r.RoleId.Equals(id));
            ppm.Roles.Remove(role);
            ppm.SaveChanges();
            Console.WriteLine("Role Deleted....!");
        }
    }
}
