using System;
using System.Collections.Generic;
using System.Linq;
using StudentPerformanceManagementSystem.Models;

namespace StudentPerformanceManagementSystem.Helpers
{
    /// <summary>
    /// Joins the JSON data together (courses, enrollments, marks) and works out results.
    /// </summary>
    public static class AcademicService
    {
        public const string UsersFile = "users.json";
        public const string StudentsFile = "students.json";
        public const string TeachersFile = "teachers.json";
        public const string SubjectsFile = "subjects.json";
        public const string SectionsFile = "sections.json";
        public const string AssignmentsFile = "courseassignments.json";
        public const string EnrollmentsFile = "studentsections.json";
        public const string MarksFile = "marks.json";
        public const string NotificationsFile = "notifications.json";

        // Component weights (out of 100) - same as GradeCalculator
        public const double MidWeight = 25, FinalWeight = 50, ClassTestWeight = 10,
                            AssignmentWeight = 10, AttendanceWeight = 5;

        private static readonly GradeCalculator Calculator = new GradeCalculator();

        /// <summary>
        /// Every section as a course, with its subject and (if assigned) teacher.
        /// </summary>
        public static List<CourseInfo> GetCourses()
        {
            var subjects = JsonHelper.ReadJson<Subject>(SubjectsFile);
            var sections = JsonHelper.ReadJson<Section>(SectionsFile);
            var teachers = JsonHelper.ReadJson<Teacher>(TeachersFile);
            var assignments = JsonHelper.ReadJson<CourseAssignment>(AssignmentsFile);
            var enrollments = JsonHelper.ReadJson<StudentSection>(EnrollmentsFile);
            var marks = JsonHelper.ReadJson<Marks>(MarksFile);

            var courses = new List<CourseInfo>();

            foreach (var section in sections)
            {
                var subject = subjects.FirstOrDefault(x => x.SubjectId == section.SubjectId);
                var assignment = assignments.FirstOrDefault(x => x.SectionId == section.SectionId);
                var teacher = assignment == null ? null : teachers.FirstOrDefault(x => x.TeacherId == assignment.TeacherId);
                var studentIds = enrollments.Where(x => x.SectionId == section.SectionId)
                                            .Select(x => x.StudentId).ToList();

                courses.Add(new CourseInfo
                {
                    AssignmentId = assignment == null ? 0 : assignment.AssignmentId,
                    SubjectId = section.SubjectId,
                    SectionId = section.SectionId,
                    TeacherId = teacher == null ? 0 : teacher.TeacherId,
                    SubjectCode = subject == null ? "?" : subject.SubjectCode,
                    SubjectName = subject == null ? "(deleted subject)" : subject.SubjectName,
                    SectionName = section.SectionName,
                    TeacherName = teacher == null ? "Not assigned" : teacher.TeacherName,
                    StudentCount = studentIds.Count,
                    MarksCompleted = marks.Count(m => m.SectionId == section.SectionId
                                                      && studentIds.Contains(m.StudentId)
                                                      && IsComplete(m))
                });
            }

            return courses.OrderBy(x => x.SubjectCode).ThenBy(x => x.SectionName).ToList();
        }

        public static bool IsComplete(Marks m)
        {
            return m != null && m.MidExam.HasValue && m.ClassTest.HasValue && m.Assignment.HasValue
                   && m.Attendance.HasValue && m.FinalExam.HasValue;
        }

        /// <summary>Works out the (possibly partial) result for one student in one course.</summary>
        public static StudentCourseResult BuildResult(CourseInfo course, Marks marks)
        {
            var result = new StudentCourseResult
            {
                Course = course,
                Marks = marks ?? new Marks { SectionId = course.SectionId }
            };

            var m = result.Marks;
            double total = 0, covered = 0;

            Add(m.MidExam, MidWeight, ref total, ref covered);
            Add(m.FinalExam, FinalWeight, ref total, ref covered);
            Add(m.ClassTest, ClassTestWeight, ref total, ref covered);
            Add(m.Assignment, AssignmentWeight, ref total, ref covered);
            Add(m.Attendance, AttendanceWeight, ref total, ref covered);

            result.CurrentTotal = Math.Round(total, 2);
            result.WeightCovered = covered;
            result.IsComplete = IsComplete(m);

            if (result.IsComplete)
            {
                result.CurrentTotal = Calculator.CalculateTotal(m.MidExam.Value, m.FinalExam.Value,
                    m.ClassTest.Value, m.Assignment.Value, m.Attendance.Value);
                result.Grade = Calculator.CalculateGrade(result.CurrentTotal);
                result.Status = Calculator.GetPassFail(result.CurrentTotal);
                result.IsAtRisk = Calculator.IsAtRisk(result.CurrentTotal);
            }
            else
            {
                result.Grade = "-";
                result.Status = covered > 0 ? "In Progress" : "Not Started";

                // At risk when the student is below 40% of what has been marked so far
                result.IsAtRisk = covered > 0 && (total / covered) * 100 < 40;

                // Only the final is missing: how much is needed in the final for an A+?
                if (!m.FinalExam.HasValue && Math.Abs(covered - (100 - FinalWeight)) < 0.001)
                {
                    double needed = Calculator.CalculateTargetMarks(total, 80) / FinalWeight * 100;
                    result.FinalNeededForAPlus = Math.Round(needed, 1);
                }
            }

            return result;
        }

        private static void Add(double? score, double weight, ref double total, ref double covered)
        {
            if (!score.HasValue)
                return;

            total += score.Value * weight / 100.0;
            covered += weight;
        }

        public static int NextId<T>(List<T> items, Func<T, int> idSelector)
        {
            return items.Count == 0 ? 1 : items.Max(idSelector) + 1;
        }

        public static void Notify(int studentId, string title, string message)
        {
            var notifications = JsonHelper.ReadJson<Notification>(NotificationsFile);

            notifications.Add(new Notification
            {
                NotificationId = NextId(notifications, x => x.NotificationId),
                StudentId = studentId,
                Title = title,
                Message = message,
                CreatedAt = DateTime.Now,
                IsRead = false
            });

            JsonHelper.WriteJson(NotificationsFile, notifications);
        }

        public static bool UsernameTaken(string username)
        {
            return JsonHelper.ReadJson<User>(UsersFile)
                .Any(x => string.Equals(x.Username, username, StringComparison.OrdinalIgnoreCase));
        }

        public static void CreateUser(string username, string password, string role, int referenceId)
        {
            var users = JsonHelper.ReadJson<User>(UsersFile);

            users.Add(new User
            {
                UserId = NextId(users, x => x.UserId),
                ReferenceId = referenceId,
                Username = username.Trim(),
                Password = PasswordHelper.HashPassword(password),
                Role = role
            });

            JsonHelper.WriteJson(UsersFile, users);
        }

        public static void DeleteUser(string role, int referenceId)
        {
            var users = JsonHelper.ReadJson<User>(UsersFile);
            int removed = users.RemoveAll(x => x.Role == role && x.ReferenceId == referenceId);

            if (removed > 0)
                JsonHelper.WriteJson(UsersFile, users);
        }
    }
}
