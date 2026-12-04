# 🎓 Student Performance Management System (SPMS)

<p align="center">
A web-based academic performance management platform built to simplify student evaluation, course management, and performance tracking.
</p>

## 🌐 Live Demo

**http://spms-emon.runasp.net** — log in with `admin`, `teacher1` or `student1` (password `123`).

> The free hosting plan serves the demo over HTTP for now. If your browser shows a
> "doesn't support a secure connection" warning, click **Continue to site**.

---

## 📌 Project Overview

**Student Performance Management System (SPMS)** is an ASP.NET MVC based web application designed to manage academic activities between administrators, teachers, and students.

The system provides a centralized platform where administrators can manage academic structures, teachers can evaluate student performance, and students can monitor their academic progress.

The goal of this project is to improve academic management through organized data handling, role-based access, performance analysis, and automated result processing.

---

# 🚀 Features

## 🔐 Authentication & Role Management

* Login with salted, hashed passwords (PBKDF2-SHA256)
* Session-based authentication with role-based access control on every page
* Anti-forgery protection on every form
* Supported roles: 👨‍💼 Admin · 👨‍🏫 Teacher · 👨‍🎓 Student

## 👨‍💼 Admin Module

✅ Dashboard with totals, at-risk count, section progress and grade distribution
✅ Student management (creates the student's login too)
✅ Teacher management (creates the teacher's login too)
✅ Subject management
✅ Section management (one subject, many sections)
✅ Teacher-to-section assignment
✅ Student enrollment (a student takes a subject in one section only)

## 👨‍🏫 Teacher Module

✅ "My Courses" dashboard with progress per section
✅ Marks entry sheet for every enrolled student
✅ Live total and grade preview while typing
✅ Students are notified automatically when marks change

## 👨‍🎓 Student Module

✅ Personal dashboard with every enrolled course
✅ Marks, weighted total, grade and pass/fail per course
✅ Performance chart with the pass line
✅ At-risk warning when below 40%
✅ Target calculator: "score X in the final to get an A+"
✅ Notifications

---

# 📐 Result Calculation

Each component is entered as a score out of 100 and weighted:

| Assessment | Weight |
| ---------- | ------ |
| Mid Term   | 25%    |
| Final Exam | 50%    |
| Class Test | 10%    |
| Assignment | 10%    |
| Attendance | 5%     |

| Grade | A+  | A   | A-  | B+  | B   | B-  | C+  | C   | D   | F    |
| ----- | --- | --- | --- | --- | --- | --- | --- | --- | --- | ---- |
| Total | 80+ | 75+ | 70+ | 65+ | 60+ | 55+ | 50+ | 45+ | 40+ | < 40 |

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

2. Open `StudentPerformanceManagementSystem.sln` in Visual Studio
3. Restore NuGet packages (right-click the solution → **Restore NuGet Packages**)
4. Press **F5** to run with IIS Express

On first start the app copies the demo data from `App_Data/Seed` into `App_Data`.
Delete a file in `App_Data` (not in `Seed`) to reset it to the demo data.

### Demo accounts

| Role    | Username                   | Password |
| ------- | -------------------------- | -------- |
| Admin   | `admin`                    | `123`    |
| Teacher | `teacher1`, `teacher2`     | `123`    |
| Student | `student1` … `student6`    | `123`    |

> Demo passwords are for testing only. Change or remove these accounts before real use.

---

# 🌐 Deploy (free hosting on MonsterASP.NET)

GitHub Pages can only host static HTML, so this ASP.NET MVC app needs a Windows/IIS host.
[MonsterASP.NET](https://www.monsterasp.net/) has a free plan that runs .NET Framework 4.x.

1. **Create the site** – sign up at MonsterASP.NET, then create a website. You get a free `*.runasp.net` address.
2. **Get FTP details** – in the Control Panel open your website → **Deploy** → **FTP / SFTP access**. Note the server, username and password.
3. **Add GitHub secrets** – in this repository go to **Settings → Secrets and variables → Actions** and add:
   * `FTP_SERVER`, `FTP_USERNAME`, `FTP_PASSWORD`
   * `FTP_DIR` (optional, defaults to `/wwwroot/`)
4. **Deploy** – push to `main` (or run the **Build and deploy** workflow from the **Actions** tab).
   The workflow builds the site on Windows and uploads it to `/wwwroot`.

**No secrets?** The workflow still builds the site. Download the **SPMS-site** artifact from the run,
unzip it and upload its contents to `/wwwroot` with FileZilla or the Control Panel file manager.
Visual Studio users can also use **Publish → Web Deploy** with the details from the Deploy page.

> Live data is stored in `App_Data/*.json` on the server. Deployments never overwrite these files,
> so users, marks and enrollments survive every update.

---

# 🛠️ Technology Stack

| Technology        | Usage                         |
| ----------------- | ----------------------------- |
| ASP.NET MVC 5     | Web framework                 |
| C# / .NET 4.8     | Backend                       |
| Razor             | Server-side views             |
| Bootstrap 5       | Layout and components         |
| Chart.js          | Student performance chart     |
| JSON files        | Data storage (`App_Data`)     |
| GitHub Actions    | Build and deployment          |

---

# 🏗️ Project Architecture

```
                 Login (AccountController)
                          |
        ------------------------------------------
        |                    |                   |
      Admin               Teacher             Student
        |                    |                   |
 Students, Teachers,     My Courses,         Results, Chart,
 Subjects, Sections,     Marks Entry         Notifications
 Assignments, Enrollment
        \____________________|___________________/
                             |
                AcademicService (joins data,
                calculates results & grades)
                             |
                  JsonHelper  ->  App_Data/*.json
```

---

# 📂 Project Structure

```
StudentPerformanceManagementSystem
├── App_Data
│   └── Seed            demo data copied on first start
├── App_Start           routes, bundles, filters
├── Content             Bootstrap + Site.css theme
├── Controllers         Admin, Teacher, Student, Manage*, Enrollment, ...
├── Helpers             JsonHelper, AcademicService, RoleAuthorize, PasswordHelper, ...
├── Models              entities + view models + GradeCalculator
├── Views               Razor views per controller
└── .github/workflows   build-and-deploy.yml
```

---

# 📈 Ideas for later

* Move from JSON files to SQL Server (the free plan includes a database)
* Export results to PDF / Excel
* Password change and reset

---

# 👨‍💻 Developer

**Emon Mahmud**

* GitHub: [@emoncs-com](https://github.com/emoncs-com)
* Email: emonmahmudiubat@gmail.com

Developed as an academic software engineering project.

---

⭐ If you find this project useful, consider giving it a star.
