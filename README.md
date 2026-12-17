## Automated-Payroll-System-with-Attendance-System
A C# Windows Forms-based Automated Payroll and Attendance Management System using MySQL database.

   > Requirement for **SIA** (Systems Integration and Architecture).

## Group Members

| Name |
|------|
| Umali, Claire Stephanie M. |
| Magallanes, Je-anne kim D.|
| Punzalan, Kurt Razzel C.|
| Rabang, Jonathan Davis B.|
| Padilla, Ian Paul|
| Relos, Mhel Joshua T.|

## Features
- **Login System** with Password verification using BCrypt password hashing.
- **Role-based access** SuperAdmin, Admin, User.
- **Employee Management** Allows administrators to add, view, update, search, activate, deactivate, and delete employee records.
- **Attendance Management** Records and monitors employee attendance, including attendance dates, time-in, time-out, and attendance status.
- **Payroll Management** Calculates employee salaries based on basic pay, overtime, allowances, and deductions. It also manages payroll records and payment status.
- **User account Management** Allows the SUPERADMIN to create, update, activate, deactivate, and delete user accounts and link them to employee records.
- **Employee Dashboard** Provides employees with access to their personal profile, attendance records, and payslips.
- **Admin Dashboard** Displays an overview of important information, such as total employees, present employees, absent employees, and payroll summaries.


## Technologies Used

- C# / .NET Windows Forms
- Visual Studio 2026
- MySQL via `MySQL.Data`
- Xampp
- phpMyAdmin
- BCrypt.Net-Next

## Project Structure

```
AutomatedPayrollSystem/
├── Database/            
├── Forms/          
├── Models/               
├── Resources/
├── Services/     
├── Properties/      
├── Program.cs        
└── AutomatedPayrollSystem.sln
```

## How to Run
1. Install Visual Studio 2026 with the .NET desktop development workload.
2. Install XAMPP and make sure MySQL is available.
3. Install the required NuGet packages:
   - MySql.Data
   - BCrypt.Net-Next
4. Start the MySQL service in the XAMPP Control Panel.
5. Create or import the automated_payroll_db database using phpMyAdmin.
6. Clone the Repository:
   ```bash
            https://github.com/claireumali2-rgb/Automated-Payroll-System-with-Attendance-System.git
   ```
7. Open the AutomatedPayrollSystem.sln solution file in Visual Studio.
8. Check the database connection settings in DBConnection.cs to ensure they match your MySQL configuration.
9. Build the project by selecting Build → Build Solution.
10. Press F5 or click Start to build and run the application.
11. Log in using an existing administrator or SUPERADMIN account to access the system.


*Developed by Claire*
