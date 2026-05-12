using Microsoft.AspNetCore.Mvc;
using AttendanceMonitoringSystem.Models;
using AttendanceMonitoringSystem.Services;
using MySql.Data.MySqlClient;
using Microsoft.AspNetCore.Http;
using System.Data;

namespace AttendanceMonitoringSystem.Controllers
{
    public class AccountController : Controller
    {
        private DatabaseHelper db = new DatabaseHelper();

        [HttpGet]
        public IActionResult Login()
        {
            // If already logged in, redirect to dashboard
            if (HttpContext.Session.GetString("UserId") != null)
            {
                return RedirectToAction("Index", "Attendance");
            }
            return View();
        }

        [HttpPost]
        public IActionResult Login(LoginViewModel model)
        {
            string query = "SELECT * FROM users WHERE username = @username AND password = @password";
            MySqlParameter[] parameters = {
                new MySqlParameter("@username", model.Username),
                new MySqlParameter("@password", model.Password)
            };

            DataTable result = db.ExecuteQuery(query, parameters);

            if (result.Rows.Count > 0)
            {
                // Login successful
                HttpContext.Session.SetString("UserId", result.Rows[0]["user_id"].ToString());
                HttpContext.Session.SetString("Username", result.Rows[0]["username"].ToString());
                HttpContext.Session.SetString("FullName", result.Rows[0]["full_name"].ToString());
                HttpContext.Session.SetString("Role", result.Rows[0]["role"].ToString());

                return RedirectToAction("Index", "Attendance");
            }
            else
            {
                model.ErrorMessage = "Invalid username or password!";
                return View(model);
            }
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}