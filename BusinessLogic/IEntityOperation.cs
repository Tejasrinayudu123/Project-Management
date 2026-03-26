using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic
{
    interface IEntityOperation
    {
        void AddProject(Projects project);
        List<Projects> ViewProjectList();
        void GetById(int pid);
        void DeleteProject(int pid);
        void AddEmployeeToProject(int pid, Employees emp);
        void DeleteEmployeeToProject(int pid, Employees emp);
        bool IsExistProject(int pid);
        
    }
    interface IEmployeeOperation
    {
        void AddEmployee(Employees employee);
        List<Employees> ViewEmployeeList();
        void GetById(int empId);
        void DeleteEmployee(int empId);
        void AddEmployeeToRole(int eid, Roles role);
        bool IsExistEmployee(int eid);
        Employees IsExistGetEmployee(int pid);

    }
    interface IRoleOperation
    {
        void AddRole(Roles role);
        List<Roles> ViewRoleList();
        void GetById(int rid);
        void DeleteRole(int rid);
        bool IsExistRole(int rid);
        Roles IsExistGetRole(int pid);
    }
}

