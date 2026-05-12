using Microsoft.AspNetCore.Mvc;
using AttendanceMonitoringSystem.Models;
using AttendanceMonitoringSystem.Services;
using MySql.Data.MySqlClient;
using Microsoft.AspNetCore.Http;
using System.Data;

namespace AttendanceMonitoringSystem.Controllers
{
    public class AttendanceController : Controller
    {
        private DatabaseHelper db = new DatabaseHelper();

        // Check if user is logged in
        private bool IsLoggedIn()
        {
            return HttpContext.Session.GetString("UserId") != null;
        }

        // GET: Attendance
        public IActionResult Index()
        {
            if (!IsLoggedIn()) return RedirectToAction("Login", "Account");

            ViewBag.FullName = HttpContext.Session.GetString("FullName");
            ViewBag.Role = HttpContext.Session.GetString("Role");
            return View();
        }

        // GET: Students List
        public IActionResult Students()
        {
            if (!IsLoggedIn()) return RedirectToAction("Login", "Account");

            string query = "SELECT * FROM students WHERE status = 'active' ORDER BY last_name";
            DataTable dt = db.ExecuteQuery(query);

            var students = new List<Student>();
            foreach (DataRow row in dt.Rows)
            {
                students.Add(new Student
                {
                    StudentId = Convert.ToInt32(row["student_id"]),
                    StudentNumber = row["student_number"].ToString(),
                    FirstName = row["first_name"].ToString(),
                    LastName = row["last_name"].ToString(),
                    Course = row["course"].ToString(),
                    YearLevel = Convert.ToInt32(row["year_level"]),
                    Status = row["status"].ToString()
                });
            }
            return View(students);
        }

        // GET: Add Student Form
        [HttpGet]
        public IActionResult AddStudent()
        {
            if (!IsLoggedIn()) return RedirectToAction("Login", "Account");
            return View();
        }

        // POST: Add Student
        [HttpPost]
        public IActionResult AddStudent(Student student)
        {
            if (!IsLoggedIn()) return RedirectToAction("Login", "Account");

            string query = @"INSERT INTO students (student_number, first_name, last_name, course, year_level, status) 
                            VALUES (@student_number, @first_name, @last_name, @course, @year_level, 'active')";

            MySqlParameter[] parameters = {
                new MySqlParameter("@student_number", student.StudentNumber),
                new MySqlParameter("@first_name", student.FirstName),
                new MySqlParameter("@last_name", student.LastName),
                new MySqlParameter("@course", student.Course),
                new MySqlParameter("@year_level", student.YearLevel)
            };

            db.ExecuteNonQuery(query, parameters);
            TempData["Message"] = "Student added successfully!";
            return RedirectToAction("Students");
        }

        // GET: Edit Student
        [HttpGet]
        public IActionResult EditStudent(int id)
        {
            if (!IsLoggedIn()) return RedirectToAction("Login", "Account");

            string query = "SELECT * FROM students WHERE student_id = @id";
            MySqlParameter[] parameters = { new MySqlParameter("@id", id) };
            DataTable dt = db.ExecuteQuery(query, parameters);

            if (dt.Rows.Count > 0)
            {
                var student = new Student
                {
                    StudentId = Convert.ToInt32(dt.Rows[0]["student_id"]),
                    StudentNumber = dt.Rows[0]["student_number"].ToString(),
                    FirstName = dt.Rows[0]["first_name"].ToString(),
                    LastName = dt.Rows[0]["last_name"].ToString(),
                    Course = dt.Rows[0]["course"].ToString(),
                    YearLevel = Convert.ToInt32(dt.Rows[0]["year_level"]),
                    Status = dt.Rows[0]["status"].ToString()
                };
                return View(student);
            }
            return RedirectToAction("Students");
        }

        // POST: Edit Student
        [HttpPost]
        public IActionResult EditStudent(Student student)
        {
            if (!IsLoggedIn()) return RedirectToAction("Login", "Account");

            string query = @"UPDATE students SET student_number = @student_number, first_name = @first_name, 
                            last_name = @last_name, course = @course, year_level = @year_level 
                            WHERE student_id = @id";

            MySqlParameter[] parameters = {
                new MySqlParameter("@student_number", student.StudentNumber),
                new MySqlParameter("@first_name", student.FirstName),
                new MySqlParameter("@last_name", student.LastName),
                new MySqlParameter("@course", student.Course),
                new MySqlParameter("@year_level", student.YearLevel),
                new MySqlParameter("@id", student.StudentId)
            };

            db.ExecuteNonQuery(query, parameters);
            TempData["Message"] = "Student updated successfully!";
            return RedirectToAction("Students");
        }

        // POST: Delete Student
        [HttpPost]
        public IActionResult DeleteStudent(int id)
        {
            if (!IsLoggedIn()) return RedirectToAction("Login", "Account");

            string query = "DELETE FROM students WHERE student_id = @id";
            MySqlParameter[] parameters = { new MySqlParameter("@id", id) };
            db.ExecuteNonQuery(query, parameters);

            TempData["Message"] = "Student deleted successfully!";
            return RedirectToAction("Students");
        }

        // GET: Attendance Records
        public IActionResult Records()
        {
            if (!IsLoggedIn()) return RedirectToAction("Login", "Account");

            string query = @"SELECT a.*, s.first_name, s.last_name, s.student_number 
                            FROM attendance a 
                            JOIN students s ON a.student_id = s.student_id 
                            ORDER BY a.date DESC, a.time_in";
            DataTable dt = db.ExecuteQuery(query);
            return View(dt);
        }

        // GET: Time In
        [HttpGet]
        public IActionResult TimeIn()
        {
            if (!IsLoggedIn()) return RedirectToAction("Login", "Account");

            string query = "SELECT * FROM students WHERE status = 'active' ORDER BY last_name";
            DataTable dt = db.ExecuteQuery(query);
            return View(dt);
        }

        // POST: Time In
        [HttpPost]
        public IActionResult TimeIn(int studentId, string status, string remarks)
        {
            if (!IsLoggedIn()) return RedirectToAction("Login", "Account");

            string checkQuery = "SELECT * FROM attendance WHERE student_id = @id AND date = CURDATE()";
            MySqlParameter[] checkParams = { new MySqlParameter("@id", studentId) };
            DataTable existing = db.ExecuteQuery(checkQuery, checkParams);

            if (existing.Rows.Count == 0)
            {
                string insertQuery = @"INSERT INTO attendance (student_id, date, time_in, status, remarks) 
                                      VALUES (@id, CURDATE(), CURTIME(), @status, @remarks)";
                MySqlParameter[] parameters = {
                    new MySqlParameter("@id", studentId),
                    new MySqlParameter("@status", status),
                    new MySqlParameter("@remarks", remarks ?? "")
                };
                db.ExecuteNonQuery(insertQuery, parameters);
                TempData["Message"] = "Time In recorded successfully!";
            }
            else
            {
                TempData["Error"] = "Attendance already recorded for today!";
            }

            return RedirectToAction("TimeIn");
        }

        // POST: Time Out
        [HttpPost]
        public IActionResult TimeOut(int attendanceId)
        {
            if (!IsLoggedIn()) return RedirectToAction("Login", "Account");

            string query = "UPDATE attendance SET time_out = CURTIME() WHERE attendance_id = @id";
            MySqlParameter[] parameters = { new MySqlParameter("@id", attendanceId) };
            db.ExecuteNonQuery(query, parameters);

            TempData["Message"] = "Time Out recorded successfully!";
            return RedirectToAction("Records");
        }
    }
}