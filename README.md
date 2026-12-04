# 🎓 Student Performance Management System (SPMS)

<p align="center">
A web-based academic performance management platform built to simplify student evaluation, course management, and performance tracking.
</p>

---

## 📌 Project Overview

**Student Performance Management System (SPMS)** is an ASP.NET MVC based web application designed to manage academic activities between administrators, teachers, and students.

The system provides a centralized platform where administrators can manage academic structures, teachers can evaluate student performance, and students can monitor their academic progress.

The goal of this project is to improve academic management through organized data handling, role-based access, performance analysis, and automated result processing.

---

# 🚀 Features

## 🔐 Authentication & Role Management

* User login system
* Session-based authentication
* Salted, hashed password storage (PBKDF2)
* Role-based access control

Supported roles:

* 👨‍💼 Admin
* 👨‍🏫 Teacher
* 👨‍🎓 Student

---

# 👨‍💼 Admin Module

Admin controls the overall academic structure.

Current features:

✅ Dashboard
✅ Student management
✅ Teacher management
✅ Subject management
✅ Section management
✅ Teacher-course assignment

---

# 📚 Subject Management

Admin can create and manage subjects.

Example:

```
Course Code: CSE101
Course Name: Programming Fundamental
```

---

# 🏫 Section Management

The system supports multiple sections under the same subject.

Example:

```
Programming Fundamental

Section A
Section B
Section C
```

---

# 👨‍🏫 Course Assignment System

The system supports flexible course allocation.

Relationship:

```
Subject
   |
   ↓
Section
   |
   ↓
Teacher
```

Example:

```
CSE101 Programming Fundamental

Section A
     |
     ↓
Mr. Karim
```

Supported scenarios:

* One subject can have multiple sections
* One teacher can handle multiple sections
* Different teachers can teach different sections of the same subject

---

# ▶️ Getting Started

### Requirements

* Windows with **Visual Studio 2019 / 2022** (ASP.NET and web development workload)
* **.NET Framework 4.8**

### Run locally

1. Clone the repository

   ```
   git clone https://github.com/emoncs-com/Student-Performance-Management-System.git
   ```

2. Open `StudentPerformanceManagementSystem.csproj` in Visual Studio
3. Restore NuGet packages (right-click the solution → **Restore NuGet Packages**)
4. Press **F5** to run with IIS Express
5. Log in from the `/Account/Login` page

### Demo accounts

| Role    | Username   | Password |
| ------- | ---------- | -------- |
| Admin   | `admin`    | `123`    |
| Teacher | `teacher1` | `123`    |
| Student | `student1` | `123`    |

> Demo passwords are for local testing only.

---

# 🔒 Security

* Passwords are stored as salted **PBKDF2-SHA256** hashes (100,000 iterations), never as plain text
* Old plain-text passwords are upgraded to a hash automatically on the next successful login
* Role-based access keeps each user inside their own module

---

# 🛠️ Technology Stack

| Technology        | Usage                   |
| ----------------- | ----------------------- |
| ASP.NET MVC       | Web Framework           |
| C#                | Backend Development     |
| Razor View Engine | Frontend Rendering      |
| HTML5             | Structure               |
| CSS3              | Styling                 |
| JSON              | Data Storage            |
| Visual Studio     | Development Environment |

---

# 🏗️ Project Architecture

```
Student Performance Management System

        Login
          |
          ↓
 Account Controller
          |
 ---------------------
 |          |          |
Admin    Teacher    Student
 |
 ↓
Management Modules
 |
 ----------------
 |      |       |
Subject Section Assignment
```

---

# 📂 Project Structure

```
StudentPerformanceManagementSystem

│
├── Controllers
│
├── Models
│
├── Views
│
├── Helpers
│
├── Data
│
├── Content
│
└── App_Start
```

---

# 🗄️ Data Management

Currently the project uses JSON-based data storage.

Data files:

```
Data

├── users.json
├── students.json
├── teachers.json
├── subjects.json
├── sections.json
├── courseassignments.json
├── marks.json
└── notifications.json
```

---

# 📈 Planned Features

## Student Enrollment System

Upcoming:

* Assign students to sections
* Manage student-course relationship
* Prevent duplicate subject enrollment

## Teacher Dashboard

Upcoming:

* View assigned courses
* View enrolled students
* Enter assessment marks
* Publish results

## Result Calculation

Assessment weighting:

| Assessment | Percentage |
| ---------- | ---------- |
| Mid Term   | 25%        |
| Class Test | 10%        |
| Assignment | 10%        |
| Attendance | 5%         |
| Final Exam | 50%        |

## Student Dashboard

Upcoming:

* View marks
* View results
* Performance graph
* Academic notifications

## Performance Analytics

Upcoming:

* Progress visualization
* At-risk student detection
* Study target calculator

---

# 📊 Development Progress

Current Status:

```
Foundation Development

███████████████░░░░░ 70%

Overall System

████████░░░░░░░░░░░░ 40%
```

Completed:

✅ Authentication
✅ Role-based access
✅ Admin Dashboard
✅ Subject Management
✅ Section Management
✅ Course Assignment

---

# 🎯 Project Vision

The vision of SPMS is to create a complete academic performance ecosystem where administrators, teachers, and students can interact through a single platform.

The system aims to make academic monitoring easier, more efficient, and data-driven.

---

# 👨‍💻 Developer

**Emon Mahmud**

* GitHub: [@emoncs-com](https://github.com/emoncs-com)
* Email: emonmahmudiubat@gmail.com

Developed as an academic software engineering project.

---

⭐ If you find this project useful, consider giving it a star.
