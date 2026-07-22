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

Developed as an academic software engineering project.

---

⭐ If you find this project useful, consider giving it a star.
