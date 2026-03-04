# 👨‍💼 Employee Management System
ASP.NET MVC | ADO.NET (Database First)

---

## 📌 Project Overview

This project is a simple and well-structured Employee Management System developed using ASP.NET MVC and SQL Server.

The application allows users to manage employee records and calculate working days between two selected dates while excluding weekends and public holidays.

The system follows a layered architecture to ensure clean code and proper separation of concerns.  
It demonstrates CRUD operations, working day calculation logic, in-memory caching, and a database-first development approach.

---

## 🛠 Technologies Used

Backend  
- ASP.NET MVC (.NET Framework)  
- C#  
- Entity Framework (ADO.NET – Database First)

Frontend  
- Razor Views  
- Bootstrap  
- jQuery

Database  
- SQL Server  
- Employees table  
- PublicHolidays table  

---

## ✨ Features

Employee Management  
- Add employee  
- Edit employee  
- Delete employee  
- View employee list  

Working Days Calculator  
- Select start and end date  
- Excludes weekends  
- Excludes public holidays  
- Inclusive date calculation  

Holiday Management  
- Add holiday  
- Edit holiday  
- Delete holiday  
- View holiday list  

---

## ⚡ Caching

This project uses in-memory caching to improve performance and reduce database calls.

Two caching methods are implemented:

- Cached() → caches data for 5 minutes  
- CachedLong() → caches data for a longer duration  

Caching is applied to:

- Employee list  
- Holiday list  

---

## 🗄 Database Setup

1. Open SQL Server Management Studio.  
2. Run the script file:

ScriptDB.sql

This will create:

- EmployeeManagementDB  
- Employees table  
- PublicHolidays table  

---

## ▶ How to Run the Project

1. Download EmployeeManagement_ADO.zip  
2. Extract the ZIP file.  
3. Open Visual Studio 2022.  
4. Open the solution file:

EmployeeManagement_ADO.sln

5. Update the connection string in Web.config if required.  
6. Build the solution.  
7. Press F5 to run the application.

Default page:

/Employees

---

## ⚠ Assumptions

- No login or authentication system is implemented.  
- Current user is assumed to be available.  
- Public holidays are added manually.  
- The main focus is on architecture and business logic.

---

## 📝 Developer Note

This project demonstrates understanding of:

- ASP.NET MVC architecture  
- ADO.NET Database-First approach  
- Repository and Service layers  
- In-memory caching implementation  
- Working day calculation logic  

The system is designed to be simple, clean, and easy to maintain.
