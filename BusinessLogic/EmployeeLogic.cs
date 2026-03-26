using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace BusinessLogic
{
    
    public class EmployeeLogic: IEmployeeOperation
    {
        public static List<Employees> employeeList = new List<Employees>();

        public void AddEmployee(Employees employee)
        {
            employeeList.Add(employee);
        }
        public List<Employees> ViewEmployeeList()
        {
            return employeeList;
        }
        public void GetById(int empId)
        {
            
            for (int i = 0; i < employeeList.Count; i++)
            {
                if (empId == employeeList[i].employeeId)
                {
                    Console.Write(" Employee name : " + employeeList[i].firstName + "  " + employeeList[i].lastName);
                    Console.Write(" Employee Phone Number : " + employeeList[i].phoneNo);
                    Console.Write(" Employee address : " + employeeList[i].address);
                    Console.Write(" Employee Email Id : " + employeeList[i].email);
                    Console.WriteLine();
                }
            }
        }
        public void DeleteEmployee(int empId)
        {
            
            for (int i = 0; i < employeeList.Count; i++)
            {
                if (empId == employeeList[i].employeeId)
                {
                    employeeList.RemoveAt(i);
                }
            }
        }
        public void AddEmployeeToRole(int eid, Roles role)
        {
            for (int i = 0; i < employeeList.Count; i++)
            {
                if (employeeList[i].employeeId == eid)
                {
                    employeeList[i].SetRole(role);
                }

            }

        }
        
        public bool IsExistEmployee(int eid)
        {
            for (int i = 0; i < employeeList.Count; i++)
            {
                if (eid == employeeList[i].employeeId)
                {
                    return true;
                }
            }
            return false;
        }
       
        public Employees IsExistGetEmployee(int eid)
        {

            Employees emp = new Employees();
            for (int i = 0; i < employeeList.Count; i++)
            {
                if (eid == employeeList[i].employeeId)
                {
                    emp = employeeList[i];
                    return emp;
                }
            }
            return emp;

        }
        public static void Serialize(List<Employees> employeeList)
        {
            XmlSerializer serializer = new XmlSerializer(typeof(List<Employees>));
            using (TextWriter writer = new StreamWriter(@"C:\Users\dell\source\BusinessLogic\Employee.xml"))
            {
                serializer.Serialize(writer, employeeList);
            }
        }
        
    }


}

