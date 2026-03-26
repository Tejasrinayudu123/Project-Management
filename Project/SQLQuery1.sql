Select * from Employee;
Select * from Project;
select * from Role;
select * from ProjectDetails;

insert into ProjectDetails values (1,2,1);



Select Employee.EmployeeId,FirstName,LastName, PhoneNumber,EmailId,Address,
Project.ProjectId,ProjectName,ProjectStartDate,ProjectEndDate,ProjectDescription,
Role.RoleId,RoleName
From((( Employee
Inner Join ProjectDetails ON ProjectDetails.EmployeeId=Employee.EmployeeId)
Inner Join Project ON Project.ProjectId=ProjectDetails.ProjectId)
Inner Join Role ON Role.RoleId=ProjectDetails.RoleId);