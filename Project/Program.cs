
using BusinessLogic;
using DAL;
using PPM.UI;
using System;


namespace Project
{
    public class Program
    {

        
        static void Main(string[] args)
        {
            Menu:
            int ch;
            ProjectUI projectUI = new ProjectUI();
            ProjectLogic projectLogic = new ProjectLogic();
            EmployeeUI employeeUI = new EmployeeUI();
            EmployeeLogic employeeLogic = new EmployeeLogic();
            RoleUI roleUI = new RoleUI();
            RoleLogic roleLogic = new RoleLogic();
            ProjectDAL pdal = new ProjectDAL();
            EmployeeDAL employeeDAL = new EmployeeDAL();
            RoleDAL roleDAL = new RoleDAL();
           
            try
            {
                string conform="";
                string conform1;
                do
                {
                   
                    Console.WriteLine("****************  Prolifics Project Management *******************");
                    Console.WriteLine(" Enter your choice: ");
                    Console.WriteLine("1:- Project Module");
                    Console.WriteLine("2:- Employee Module ");
                    Console.WriteLine("3:- Role Module");
                    Console.WriteLine("4:- View Project Detail");
                    Console.WriteLine("5:- Save");
                    Console.WriteLine("6:- Exist");
                    Console.Write("Enter your choice(A-E):");
                    ch = Convert.ToInt32(Console.ReadLine());
                    Console.Clear();
                    if (ch > 0 && ch < 7)
                    {
                        switch (ch)
                        {
                            case 1:
                                do
                                {
                                    Console.WriteLine("**************** PROJECT MODULE***************");
                                    Console.WriteLine(" Enter your choice: ");
                                    Console.WriteLine("1:- Add Project ");
                                    Console.WriteLine("2:- View Projects");
                                    Console.WriteLine("3:- View Project By ID");
                                    Console.WriteLine("4:- Delete Project");
                                    Console.WriteLine("5:- Back to Main Menu");
                                    Console.Write("Enter your choice(1-5):");
                                    int ch1 = Convert.ToInt32(Console.ReadLine());
                                    if (ch1 > 0 && ch1 < 6)
                                    {
                                        switch (ch1)
                                        {
                                            case 1:
                                                Console.WriteLine("Enter the Project-ID to check :");
                                                int pid2 = Convert.ToInt32(Console.ReadLine());

                                                if (projectLogic.IsExistProject(pid2))
                                                {
                                                    Console.WriteLine(" Project Already exists...!");
                                                }
                                                else
                                                {
                                                    projectLogic.AddProject(projectUI.AddProject());

                                                }
                                                Console.WriteLine();
                                                break;
                                            case 2:
                                                Console.Clear();
                                                Console.WriteLine("***************** Project Details***********************");
                                                projectUI.ViewProjects(projectLogic.ViewProjectList());
                                                Console.WriteLine();
                                                break;
                                            case 3:
                                                Console.Clear();
                                                Console.WriteLine(" Enter the Project Id : ");
                                                int pid = Convert.ToInt32(Console.ReadLine());
                                                projectLogic.GetById(pid);
                                                break;
                                            case 4:
                                                Console.Clear();
                                                Console.WriteLine(" Enter the Project Id : ");
                                                int pid1 = Convert.ToInt32(Console.ReadLine());
                                                projectLogic.DeleteProject(pid1);
                                                Console.WriteLine("Project Deleted successfully...!");
                                                break;
                                            case 5:
                                                Console.Clear();
                                                goto Menu;
                                                break;
                                        }


                                    }
                                    else
                                    {
                                        Console.WriteLine(" Enter the number between 1 to 5 ");

                                    }
                                    Console.Write("Press any key to continue:");
                                    conform1 = Console.ReadLine().ToString();
                                    Console.Clear();

                                } while (conform != conform1);

                                break;
                            case 2:
                                do 
                                { 
                                    Console.WriteLine(" ********************** EMPLOYEE MODULE ************************");
                                    Console.WriteLine(" Enter your choice: ");
                                    Console.WriteLine("1:- Add Employee");
                                    Console.WriteLine("2:- View Employees");
                                    Console.WriteLine("3:- View Employee By Id");
                                    Console.WriteLine("4:- Add employee to project");
                                    Console.WriteLine("5:- Delete employee from project");
                                    Console.WriteLine("6:- Back to Main Menu");
                                    Console.Write("Enter your choice(1-6):");
                                    int ch3 = Convert.ToInt32(Console.ReadLine());
                                    switch (ch3)
                                    {
                                        case 1:
                                            Console.Clear();
                                            Console.WriteLine("Enter the Employee Id to check :");
                                            int eid2 = Convert.ToInt32(Console.ReadLine());

                                            if (employeeLogic.IsExistEmployee(eid2))
                                            {
                                                Console.WriteLine(" Employee Already exists...!");
                                            }
                                            else
                                            {
                                                employeeLogic.AddEmployee(employeeUI.AddEmployee());
                                                
                                            }
                                            Console.WriteLine();
                                            break;
                                        case 2:
                                            Console.Clear();
                                            employeeUI.ViewEmployeeList(employeeLogic.ViewEmployeeList());
                                            Console.WriteLine();
                                            break;
                                        case 3:
                                            Console.Clear();
                                            Console.WriteLine(" Enter the Employee Id : ");
                                            int empId = Convert.ToInt32(Console.ReadLine());
                                            employeeLogic.GetById(empId);

                                            break;
                                        case 4:
                                            Console.Clear();
                                            Console.WriteLine("Enter the Project-ID :");
                                            int pid = Convert.ToInt32(Console.ReadLine());
                                            if (projectLogic.IsExistProject(pid))
                                            {
                                                Console.WriteLine("Enter the Employee-ID :");
                                                int eid1 = Convert.ToInt32(Console.ReadLine());
                                                if (employeeLogic.IsExistEmployee(eid1))
                                                {
                                                    Employees emp = employeeLogic.IsExistGetEmployee(eid1);
                                                    projectLogic.AddEmployeeToProject(pid, emp);
                                                    Console.WriteLine("Employee Added Successfully!");
                                                }
                                                else
                                                {
                                                    Console.WriteLine(" Oops! EmployeeID is not Found");
                                                    break;
                                                }
                                            }
                                            else
                                            {
                                                Console.WriteLine(" Oops! ProjectID is not Found");
                                                break;
                                            }

                                            break;


                                        case 5:
                                            Console.Clear();
                                            Console.WriteLine("Enter the Project- Id :");
                                            int pid1 = Convert.ToInt32(Console.ReadLine());
                                            if (projectLogic.IsExistProject(pid1))
                                            {
                                                Console.WriteLine("Enter the Employee-ID :");
                                                int eid1 = Convert.ToInt32(Console.ReadLine());
                                                if (employeeLogic.IsExistEmployee(eid1))
                                                {
                                                    Employees emp = employeeLogic.IsExistGetEmployee(eid1);
                                                    projectLogic.DeleteEmployeeToProject(pid1, emp);
                                                    Console.WriteLine("Employee Deleted Successfully!");
                                                }
                                                else
                                                {
                                                    Console.WriteLine(" Oops! EmployeeID is not Found");
                                                    break;
                                                }
                                            }
                                            else
                                            {
                                                Console.WriteLine(" Oops! Project is not Found");
                                                break;
                                            }

                                            break;

                                        case 6:
                                            Console.Clear();
                                            goto Menu;
                                            break;
                                    }
                                    Console.Write("Press any key to continue:");
                                    conform1 = Console.ReadLine().ToString();
                                    Console.Clear();

                                } while (conform != conform1);
                                break;
                            case 3:
                                do
                                {
                                    Console.WriteLine("***************** ROLE MODULE ****************** ");
                                    Console.WriteLine(" Enter your choice: ");
                                    Console.WriteLine("1:- Add Role ");
                                    Console.WriteLine("2:- View Roles");
                                    Console.WriteLine("3:- View Role By ID");
                                    Console.WriteLine("4:- Add Employee To role");
                                    Console.WriteLine("5:- Delete Role");
                                    Console.WriteLine("6:- Back To Main Menu");
                                    Console.Write("Enter your choice(1-6):");
                                    int ch2 = Convert.ToInt32(Console.ReadLine());
                                    switch (ch2)
                                    {
                                        case 1:
                                            Console.Clear();
                                            Console.WriteLine("Enter the Role Id check :");
                                            int rid2 = Convert.ToInt32(Console.ReadLine());

                                            if (roleLogic.IsExistRole(rid2))
                                            {
                                                Console.WriteLine(" Role Already exists...!");
                                            }
                                            else
                                            {
                                                roleLogic.AddRole(roleUI.AddRole());
                                                
                                            }

                                            Console.WriteLine();
                                            break;
                                        case 2:
                                            Console.Clear();
                                            roleUI.ViewRole(roleLogic.ViewRoleList());
                                            Console.WriteLine();
                                            break;
                                        case 3:
                                            Console.Clear();
                                            Console.WriteLine(" Enter the Role Id : ");
                                            int rid = Convert.ToInt32(Console.ReadLine());
                                            roleLogic.GetById(rid);
                                            break;
                                        case 4:
                                            Console.Clear();
                                            Console.WriteLine("Enter the employee ID : ");
                                            int eid2 = Convert.ToInt32(Console.ReadLine());

                                            if (employeeLogic.IsExistEmployee(eid2))
                                            {
                                                Console.WriteLine("Enter the Role-ID : ");
                                                int roleId1 = Convert.ToInt32(Console.ReadLine());

                                                if (roleLogic.IsExistRole(roleId1))
                                                {
                                                    Roles role=new Roles();
                                                    role = roleLogic.IsExistGetRole(roleId1);
                                                    employeeLogic.AddEmployeeToRole(eid2, role);
                                                }
                                                else
                                                    Console.WriteLine(" Oops! RoleId is not found");
                                            }
                                            else
                                            {
                                                Console.WriteLine(" Oops! EmployeeId is not found");
                                            }
                                            break;


                                        case 5:
                                            Console.Clear();
                                            Console.WriteLine(" Enter the Role Id : ");
                                            int rid1 = Convert.ToInt32(Console.ReadLine());
                                            roleLogic.DeleteRole(rid1);
                                            break;

                                        case 6:
                                            Console.Clear();
                                            goto Menu;
                                            break;
                                        default:
                                            break;
                                    }
                                    Console.Write("Press any key to continue:");
                                    conform1 = Console.ReadLine().ToString();
                                    Console.Clear();
                                } while (conform != conform1);

                                break;
                            case 4:
                                do
                                {
                                    Console.WriteLine(" Enter your choice: ");
                                    Console.WriteLine("1:- View Project Details");
                                    Console.WriteLine("2:- Back to Main Menu");

                                    Console.Write("Enter your choice(1-2):");
                                    int ch4 = Convert.ToInt32(Console.ReadLine());
                                    switch (ch4)
                                    {
                                        case 1:
                                            Console.Clear();

                                            Console.WriteLine("*******Projects Detail*******");
                                            projectUI.ViewProjectDetails(projectLogic.ViewProjectList());

                                            break;

                                        case 2:
                                            Console.Clear();
                                            goto Menu;
                                            break;
                                        default:
                                            break;
                                    }
                                    Console.Write("Press any key to continue:");
                                    conform1 = Console.ReadLine().ToString();
                                    Console.Clear();
                                } while (conform != conform1);
                                break;
                            case 5:
                                do
                                {
                                    save:
                                    Console.WriteLine(" Enter your choice: ");
                                    Console.WriteLine("1:- Save To XML File");
                                    Console.WriteLine("2:- Save to DataBase");
                                    Console.WriteLine("3:- Save to DB.EF");
                                    Console.WriteLine("4:- Back to Main Menu");
                                    Console.WriteLine("----------------------------");
                                    Console.Write("Enter your choice(1-4):");
                                    int ch5 = Convert.ToInt32(Console.ReadLine());
                                    switch (ch5)
                                    {
                                        case 1:
                                            Console.Clear();
                                            ProjectLogic.Serialize(ProjectLogic.projectList);
                                            EmployeeLogic.Serialize(EmployeeLogic.employeeList);
                                            RoleLogic.Serialize(RoleLogic.roleList);
                                            Console.WriteLine("Data Stored successfully...!");


                                            break;
                                        case 2:
                                            do
                                            {
                                                Data:
                                                Console.WriteLine(" Enter your choice: ");
                                                Console.WriteLine("1:- Project DataBase");
                                                Console.WriteLine("2:- Employee DataBase");
                                                Console.WriteLine("3:- Role DataBase");
                                                Console.WriteLine("4:- Project Details");
                                                Console.WriteLine("5:- Back to Main Menu");

                                                Console.Write("Enter your choice(1-4):");
                                                int ch6 = Convert.ToInt32(Console.ReadLine());
                                                switch (ch6)
                                                {
                                                    case 1:
                                                        do
                                                        {
                                                            Console.WriteLine("-------Project DataBase-----");
                                                            Console.WriteLine(" Enter your choice: ");
                                                            Console.WriteLine("1:- Insert");
                                                            Console.WriteLine("2:- Read");
                                                            Console.WriteLine("3:- Delete");
                                                            Console.WriteLine("4:- Add Employee to Project");
                                                            Console.WriteLine("4: Back to Menu");
                                                            int ch7 = Convert.ToInt32(Console.ReadLine());
                                                            switch (ch7)
                                                            {
                                                                case 1:
                                                                    pdal.SaveProjectData();
                                                                    Console.WriteLine("Project record added...!");
                                                                    break;
                                                                case 2:
                                                                    Console.WriteLine("Project Data : ");
                                                                    pdal.ReadProjectData();
                                                                    break;
                                                                case 3:
                                                                    Console.WriteLine("Enter the project id : ");
                                                                    int pid = Convert.ToInt32(Console.ReadLine());
                                                                    pdal.DeleteProjectById(pid);
                                                                    Console.WriteLine("Project Deleted Successfully...!");
                                                                    break;
                                                                
                                                                case 4:
                                                                    Console.Clear();
                                                                    goto Data;
                                                            }
                                                            Console.Write("Press any key to continue:");
                                                            conform1 = Console.ReadLine().ToString();
                                                            Console.Clear();
                                                        } while (conform != conform1);
                                                        break;
                                                    case 2:
                                                        do
                                                        {
                                                            Console.WriteLine("-------Employee DataBase-----");
                                                            Console.WriteLine(" Enter your choice: ");
                                                            Console.WriteLine("1:- Insert");
                                                            Console.WriteLine("2:- Read");
                                                            Console.WriteLine("3:- Delete");
                                                            Console.WriteLine("4:- GetById");
                                                            Console.WriteLine("5: Back to Menu");
                                                            int ch7 = Convert.ToInt32(Console.ReadLine());
                                                            switch (ch7)
                                                            {
                                                                case 1:
                                                                    employeeDAL.SaveEmployeeData();
                                                                    Console.WriteLine("Employee record added...!");
                                                                    break;
                                                                case 2:
                                                                    Console.WriteLine("Employee Data : ");
                                                                    employeeDAL.ReadEmployeeData();
                                                                    break;
                                                                case 3:
                                                                    Console.WriteLine("Enter the Employee id : ");
                                                                    int eid = Convert.ToInt32(Console.ReadLine());
                                                                    employeeDAL.DeleteEmployeeById(eid);
                                                                    Console.WriteLine("Employee Deleted Successfully...!");
                                                                    break;
                                                                case 4:
                                                                    Console.WriteLine("Enter the Employee Id :");
                                                                    int eid1 = Convert.ToInt32(Console.ReadLine());
                                                                    employeeDAL.EmployeeById(eid1);
                                                                    break;
                                                                case 5:
                                                                    Console.Clear();
                                                                    goto Data;
                                                                    break;
                                                            }
                                                            Console.Write("Press any key to continue:");
                                                            conform1 = Console.ReadLine().ToString();
                                                            Console.Clear();
                                                        } while (conform != conform1);
                                                        break;
                                                    case 3:
                                                        do
                                                        {
                                                            Console.WriteLine("-------Role DataBase-----");
                                                            Console.WriteLine(" Enter your choice: ");
                                                            Console.WriteLine("1:- Insert");
                                                            Console.WriteLine("2:- Read");
                                                            Console.WriteLine("3:- Delete");
                                                            Console.WriteLine("4: Back to Menu");
                                                            int ch7 = Convert.ToInt32(Console.ReadLine());
                                                            switch (ch7)
                                                            {
                                                                case 1:
                                                                    roleDAL.SaveRoleData();
                                                                    Console.WriteLine("Role record added...!");
                                                                    break;
                                                                case 2:
                                                                    Console.WriteLine("Role Data : ");
                                                                    roleDAL.ReadRoleData();
                                                                    break;
                                                                case 3:
                                                                    Console.WriteLine("Enter the role id : ");
                                                                    int rid = Convert.ToInt32(Console.ReadLine());
                                                                    roleDAL.DeleteRoleById(rid);
                                                                    Console.WriteLine("Role Deleted Successfully...!");
                                                                    break;
                                                                case 4:
                                                                    Console.Clear();
                                                                    goto Data;
                                                                    break;
                                                            }
                                                            Console.Write("Press any key to continue:");
                                                            conform1 = Console.ReadLine().ToString();
                                                            
                                                        } while (conform == conform1);
                                                        break;
                                                    case 4:
                                                        Console.Clear();
                                                        do
                                                        {
                                                            Console.WriteLine(" Enter your choice: ");
                                                            Console.WriteLine("1:- Add Employee to Project");
                                                            Console.WriteLine("2:- View Project Details");
                                                            Console.WriteLine("3:- Back to Main Menu");

                                                            Console.Write("Enter your choice(1-3):");
                                                            int ch8 = Convert.ToInt32(Console.ReadLine());
                                                            switch (ch8)
                                                            {
                                                                case 1:
                                                                    Console.Clear();
                                                                    Console.WriteLine("Enter the Employee id : ");
                                                                    int eid1 = Convert.ToInt32(Console.ReadLine());

                                                                    Console.WriteLine("Enter the project id : ");
                                                                    int pid1 = Convert.ToInt32(Console.ReadLine());
                                                                    Console.WriteLine("Enter the Role id : ");
                                                                    int rid1 = Convert.ToInt32(Console.ReadLine());
                                                                    pdal.AddEmployeeToProject(eid1, pid1, rid1);

                                                                    break;
                                                                case 2:
                                                                    Console.Clear();
                                                                    Console.WriteLine("-------------Project Details----------");
                                                                    pdal.ReadProjectDetails();
                                                                    break;
                                                                case 3:
                                                                    Console.Clear();
                                                                    goto Data;
                                                                    break;
                                                                default:
                                                                    break;
                                                            }
                                                            Console.Write("Press any key to continue:");
                                                            conform1 = Console.ReadLine().ToString();
                                                            Console.Clear();
                                                        } while (conform != conform1);
                                                        break;
                                                        

                                                        break;
                                                    case 5:
                                                        Console.Clear();
                                                        goto save;
                                                        break;
                                                    
                                                }
                                                Console.Write("Press any key to continue:");
                                                conform1 = Console.ReadLine().ToString();
                                                Console.Clear();

                                            } while (conform == conform1);
                                            break;
                                        case 3:
                                            do
                                            {
                                            EF:
                                                Console.WriteLine(" Enter your choice: ");
                                                Console.WriteLine("1:- Project DataBase");
                                                Console.WriteLine("2:- Employee DataBase");
                                                Console.WriteLine("3:- Role DataBase");
                                                Console.WriteLine("4:- Back to Main Menu");

                                                Console.Write("Enter your choice(1-4):");
                                                int ch9 = Convert.ToInt32(Console.ReadLine());
                                                switch (ch9)
                                                {
                                                    case 1:
                                                        do
                                                        {
                                                            ProjectEf projectEf = new ProjectEf();
                                                            Console.WriteLine("-------Project DataBase-----");
                                                            Console.WriteLine(" Enter your choice: ");
                                                            Console.WriteLine("1:- Insert");
                                                            Console.WriteLine("2:- Read");
                                                            Console.WriteLine("3:- Delete");
                                                            Console.WriteLine("4:- Add Employee to Project");
                                                            Console.WriteLine("4: Back to Menu");
                                                            int ch7 = Convert.ToInt32(Console.ReadLine());
                                                            switch (ch7)
                                                            {
                                                                case 1:
                                                                    Console.Clear();
                                                                    projectEf.AddProject();
                                                                    Console.WriteLine("Project record added...!");
                                                                    break;
                                                                case 2:
                                                                    Console.Clear();
                                                                    Console.WriteLine("Project Data : ");
                                                                    projectEf.ViewProjects();
                                                                    break;
                                                                case 3:
                                                                    Console.Clear();
                                                                    Console.WriteLine("Enter the project id : ");
                                                                    int pid = Convert.ToInt32(Console.ReadLine());
                                                                    projectEf.DeleteProjects(pid);
                                                                    Console.WriteLine("Project Deleted Successfully...!");
                                                                    break;
                                                                case 4:
                                                                    break;

                                                                case 5:
                                                                    Console.Clear();
                                                                    goto EF;
                                                                    break;
                                                            }
                                                            Console.Write("Press any key to continue:");
                                                            conform1 = Console.ReadLine().ToString();
                                                            Console.Clear();
                                                        } while (conform != conform1);
                                                        break;
                                                    case 2:
                                                        do
                                                        {
                                                            EF ef = new EF();
                                                            Console.WriteLine("-------Employee DataBase-----");
                                                            Console.WriteLine(" Enter your choice: ");
                                                            Console.WriteLine("1:- Insert");
                                                            Console.WriteLine("2:- Read");
                                                            Console.WriteLine("3:- Delete");
                                                            Console.WriteLine("4:- GetById");
                                                            Console.WriteLine("5: Back to Menu");
                                                            Console.WriteLine("----------------------------");
                                                            Console.Write("Enter your choice(1-5):");
                                                            int ch7 = Convert.ToInt32(Console.ReadLine());
                                                            switch (ch7)
                                                            {
                                                                case 1:
                                                                    Console.Clear();
                                                                    ef.AddEmployee();
                                                                    break;
                                                                case 2:
                                                                    Console.Clear();
                                                                    ef.ViewEmployees();
                                                                    break;
                                                                case 3:
                                                                    Console.Clear();
                                                                    Console.WriteLine("Enter Employee Id : ");
                                                                    int id = Convert.ToInt32(Console.ReadLine());
                                                                    ef.DeleteEmployee(id);
                                                                    break;
                                                                case 4:
                                                                    break;
                                                                case 5:
                                                                    goto save;
                                                                    Console.Clear();
                                                                    break;

                                                            }
                                                            Console.Write("Press any key to continue:");
                                                            conform1 = Console.ReadLine().ToString();
                                                            Console.Clear();
                                                        } while (conform != conform1);
                                                        break;
                                                    case 3:
                                                        do
                                                        {
                                                            RoleEf roleEf = new RoleEf();
                                                            Console.WriteLine("-------Role DataBase-----");
                                                            Console.WriteLine(" Enter your choice: ");
                                                            Console.WriteLine("1:- Insert");
                                                            Console.WriteLine("2:- Read");
                                                            Console.WriteLine("3:- Delete");
                                                            Console.WriteLine("4: Back to Menu");
                                                            int ch7 = Convert.ToInt32(Console.ReadLine());
                                                            switch (ch7)
                                                            {
                                                                case 1:
                                                                    Console.Clear();
                                                                    roleEf.AddRole();
                                                                    Console.WriteLine("Role record added...!");
                                                                    break;
                                                                case 2:
                                                                    Console.Clear();
                                                                    Console.WriteLine("Role Data : ");
                                                                    roleEf.ViewProjects();
                                                                    break;
                                                                case 3:
                                                                    Console.Clear();
                                                                    Console.WriteLine("Enter the role id : ");
                                                                    int rid = Convert.ToInt32(Console.ReadLine());
                                                                    roleEf.DeleteRoles(rid);
                                                                    Console.WriteLine("Role Deleted Successfully...!");
                                                                    break;
                                                                case 4:
                                                                    Console.Clear();
                                                                    goto EF;
                                                                    break;
                                                            }
                                                            Console.Write("Press any key to continue:");
                                                            conform1 = Console.ReadLine().ToString();

                                                        } while (conform == conform1);
                                                        break;
                                                case 4:
                                                        Console.Clear();
                                                        goto save;
                                                        break;

                                                }
                                                Console.Write("Press any key to continue:");
                                                conform1 = Console.ReadLine().ToString();
                                                Console.Clear();

                                            } while (conform == conform1);
                                            break;
                                            
                                        case 4:
                                            Console.Clear();
                                            goto Menu;
                                            break;
                                       
                                    }
                                    Console.Write("Press any key to continue:");
                                    conform1 = Console.ReadLine().ToString();
                                    Console.Clear();
                                } while (conform != conform1);
                                break;
                            case 6:
                                Console.Clear();
                                Console.WriteLine("operation ends!!");
                                break;
                            default:
                                break;
                        }
                    }
                    else
                    {
                        Console.WriteLine(" Enter the number between 1 to 5 ");

                    }
                    
                } while (conform != "");
                
            }
            catch (Exception ex)
            {
                Console.WriteLine("Invalid input");
                Console.WriteLine(ex.Message);
                goto Menu;

            }
            Console.ReadLine();

        }
    }
}

                                   
                                