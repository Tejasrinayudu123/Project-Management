using BusinessLogic;
using NUnit.Framework;
using System;
using System.Collections.Generic;

namespace NunitTest
{

    [TestFixture]
    public class UnitTest1
    {

        ProjectLogic projectLogicTest = new ProjectLogic();
        EmployeeLogic employeeLogicTest = new EmployeeLogic();
        RoleLogic roleLogicTest = new RoleLogic();

        List<Projects> projects;
        List<Employees> employee;
        List<Roles> role;

        [Test]
        public void ProjectTest()
        {
            //Arrange

            DateTime sD = new DateTime(2021, 12, 01);
            DateTime eD = new DateTime(2022, 12, 01);
            Projects project1 = new Projects(1, "Software", sD, eD, "se");

            //Act
            projectLogicTest.AddProject(project1);


            projects = projectLogicTest.ViewProjectList();


            //Assert

            Assert.AreEqual(true, projectLogicTest.IsExistProject(project1.projectId));
            Assert.AreNotEqual(false, projectLogicTest.IsExistProject(project1.projectId));
            Assert.AreEqual(false, projectLogicTest.IsExistProject(1));
        }




        [Test]
        public void EmployeeTests()
        {
            //Arrange
            Employees emp1 = new Employees(4738, "rushi", "m", "rushi@gmail.com", 77991622, "es");
            Employees emp2 = new Employees(4739, "kumar", "m", "kumar@gmail.com", 77991644, "se");


            //Act
            employeeLogicTest.AddEmployee(emp1);
            employeeLogicTest.AddEmployee(emp2);
            employee = employeeLogicTest.ViewEmployeeList();

            //Assert
            Assert.AreEqual(4738, emp1.employeeId);
            Assert.AreEqual("rushi", emp1.firstName);
            Assert.AreEqual("m", emp1.lastName);
            Assert.AreEqual("rushi@gmail.com", emp1.email);

            Assert.AreEqual(4739, emp2.employeeId);
            Assert.AreEqual("kumar", emp2.firstName);
            Assert.AreEqual("m", emp2.lastName);
            Assert.AreEqual("kumar@gmail.com", emp2.email);

            Assert.AreEqual(true, employeeLogicTest.IsExistEmployee(emp1.employeeId));
            Assert.AreEqual(true, employeeLogicTest.IsExistEmployee(emp2.employeeId));

            Assert.AreEqual(false, employeeLogicTest.IsExistEmployee(33));
        }
        [Test]
        public void RoleTests()
        {
            //Arrange 
            Roles r1 = new Roles(1, "Developer");


            //Act
            roleLogicTest.AddRole(r1);

            role = roleLogicTest.ViewRoleList();

            //Assert
            Assert.AreEqual(1, r1.roleId);
            Assert.AreEqual("Developer", r1.roleName);


            Assert.AreEqual(true, roleLogicTest.IsExistRole(r1.roleId));

        }
        [Test]
        public void AddEmployeeToProject()
        {
            //Arrange

            DateTime sD2 = new DateTime(2017, 11, 22);
            DateTime eD2 = new DateTime(2018, 11, 22);
            Projects project1 = new Projects(4, "Employee Management", sD2, eD2, "as");

            Employees emp1 = new Employees(5, "Mohan", "krishna", "Mohan@gmail.com", 779916322, "sa");
            Employees emp2 = new Employees(6, "Krishna", "Mohan", "Krishna@gmail.com", 63018480, "sap");
            Employees emp3 = new Employees(7, "kumar", "margani", "kumar@gmail.com", 22181818, "saps");
            Employees emp4 = new Employees(8, "margani", "krishna", "margani@gmail.com", 5647383, "sapsa");

            //Act : 
            projectLogicTest.AddProject(project1);


            projectLogicTest.AddEmployeeToProject(3, emp1);
            projectLogicTest.AddEmployeeToProject(3, emp2);



            projectLogicTest.AddEmployeeToProject(4, emp3);
            projectLogicTest.AddEmployeeToProject(4, emp4);

            projects = projectLogicTest.ViewProjectList();

            //Assert
            Assert.AreEqual(emp1, projects[0].employeeToProject[0]);
            Assert.AreEqual(emp2, projects[0].employeeToProject[1]);
            Assert.AreEqual(emp3, projects[0].employeeToProject[2]);
            Assert.AreEqual(emp4, projects[0].employeeToProject[3]);

            Assert.AreEqual(emp1, projects[1].employeeToProject[0]);
            Assert.AreEqual(emp2, projects[1].employeeToProject[1]);
            Assert.AreEqual(emp3, projects[1].employeeToProject[2]);
            Assert.AreEqual(emp4, projects[1].employeeToProject[3]);

        }

    }
}



        

