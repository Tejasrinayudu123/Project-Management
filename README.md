# 📊 People Management System (PPM)

## 📌 Project Overview
The People Management System (PPM) is a modular application developed using C# and .NET to manage projects, employees, and roles efficiently. The system supports CRUD operations, role-based access, and modular architecture design.

This project demonstrates concepts such as layered architecture, object-oriented programming, dependency injection, and database integration.

## 🚀 Features

### 🔹 Core Features
- Add, View, and Manage Projects
- Add, View, and Manage Employees
- Add and Manage Roles
- Assign Employees to Projects
- Remove Employees from Projects
- View Project Details with Employee Roles

### 🔹 Advanced Features
- Modular Architecture (Project, Employee, Role modules)
- Data Persistence using XML Serialization
- Database Integration using ADO.NET / Entity Framework
- Timestamp Tracking (CreatedOn, ModifiedOn)
- API Layer for external access
- Web UI with authentication and role-based access


## 🏗️ Architecture

The project follows a layered architecture:

- **PPM.Model** → Data Models  
- **PPM.Domain** → Business Logic  
- **PPM.UI.Console** → Console Interface  
- **PPM.API** → REST API Layer  
- **PPM.UI.Web** → Web Interface  


## 🧩 Modules

### 📁 Project Module
- Add Project
- List All Projects
- View Project by ID
- Delete Project

### 👨‍💼 Employee Module
- Add Employee
- View Employees
- Assign Role
- Map to Projects

### 🏷️ Role Module
- Add Role
- View Roles
- Manage Role Assignments


## 💾 Data Storage
- In-memory storage (initial stage)
- XML file serialization for persistence
- Database integration using:
  - ADO.NET
  - Entity Framework


## 🔐 Role-Based Access
- Admin → Manage employees
- Manager → Manage projects & assign employees
- User → View assigned projects


## 🛠️ Technologies Used
- C#
- .NET
- ADO.NET / Entity Framework
- XML Serialization
- ASP.NET (API & Web UI)
- Visual Studio


## 📈 Key Concepts Demonstrated
- Object-Oriented Programming (OOP)
- Dependency Injection
- Interface-based design
- Layered Architecture
- CRUD Operations
- Data Persistence
- API Development


## ▶️ How to Run
1. Clone the repository
2. Open in Visual Studio / VS Code
3. Build the solution
4. Run Console Application (PPM.Main)


## 📌 Future Enhancements
- Cloud deployment (AWS/Azure)
- Authentication using JWT
- Frontend with React/Angular
- Performance optimization


## 📷 Sample Flow
- Add Project → Add Employee → Assign Role → Map to Project → View Details


## 👩‍💻 Author
Tejasri Nayudu
