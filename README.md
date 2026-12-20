
# LAN Department Hub

### An Academic Department Management System

LAN Department Hub is an ASP.NET Core Razor Pages web application designed to simplify academic department management. It provides separate facilities for administrators, teachers, and students to manage academic activities through a centralized system.

## Project Overview

The system helps manage department information, academic programs, courses, student records, teacher assignments, enrollments, assignments, lab tasks, submissions, and grades.

## Technologies Used

- ASP.NET Core Razor Pages
- C#
- SQL Server
- ADO.NET
- HTML5
- CSS3
- Bootstrap
- JavaScript
- Visual Studio

## Main Modules

### 1. User Authentication
- User registration
- User login and logout
- Password hashing
- Role-based access for Admin, Teacher, and Student
- Student account linking

### 2. Department Management
- Department management
- Program management
- Batch management
- Section management
- Academic hierarchy

### 3. Student Management
- Add, edit, view, and delete student records
- View available courses
- Course enrollment
- View personal enrollments

### 4. Teacher Management
- Add, edit, view, and delete teachers
- Assign courses to teachers
- View assigned courses
- View enrolled students

### 5. Academic Activities
- Create and manage assignments
- Create and manage lab tasks
- Student work submissions
- Submission status tracking
- Assignment grading
- Student results

### 6. Dashboards
- Admin Dashboard
- Teacher Dashboard
- Student Dashboard

## Database

Database Name: `LAN_Department_Hub_DB`

Database Management System: Microsoft SQL Server

The application uses a SQL Server connection string configured in `appsettings.json`.

## Installation and Setup

1. Clone or download this project.
2. Open the solution in Visual Studio.
3. Configure your SQL Server connection string in `appsettings.json`.
4. Make sure the database `LAN_Department_Hub_DB` exists and its required tables are created.
5. Build the solution.
6. Run the application.
7. Register or log in using an appropriate account.

## User Roles

| Role | Main Responsibilities |
|---|---|
| Admin | Manage department data, users, teachers, students, and course assignments |
| Teacher | View assigned courses, enrolled students, manage academic activities and grading |
| Student | Browse available courses, enroll, submit work, and view results |

## Project Structure

```text
LAN_Department_Hub
│
├── DATA
├── MODELS
├── SERVICES
├── Pages
│   ├── AdminDashboard
│   ├── TeacherDashboard
│   ├── StudentDashboard
│   ├── Students
│   ├── Teacher
│   ├── Courses
│   ├── Programs
│   ├── Sections
│   ├── Assignments
│   ├── LabTasks
│   └── Results
│
├── wwwroot
├── appsettings.json
├── Program.cs
└── README.md
```

## Project Purpose

This project was developed as an academic project to demonstrate the use of ASP.NET Core, C#, SQL Server, database connectivity, authentication, authorization, and CRUD operations in a department management system.

---

**Project Name:** LAN Department Hub

**Project Type:** Academic Project

**Framework:** ASP.NET Core Razor Pages
