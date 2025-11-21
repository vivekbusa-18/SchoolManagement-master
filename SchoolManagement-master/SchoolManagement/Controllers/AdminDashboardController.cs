using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using SchoolManagement.Models;

namespace SchoolManagement.Controllers
{
    public class AdminDashboardController : Controller
    {
        private readonly IConfiguration _config;

        public AdminDashboardController(IConfiguration config)
        {
            _config = config;
        }
        public IActionResult Dashboard()
        {
            
            ViewBag.AdminUsername = "admin";

            var viewModel = new AdminDashboardViewModel
            {
                Courses = new List<CourseModel>(),
                Students = new List<Student>()
            };

            using var con = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            con.Open();

            // Fetch Courses
            using (var cmd = new SqlCommand("SELECT * FROM Courses", con))
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    viewModel.Courses.Add(new CourseModel
                    {
                        CourseId = (int)reader["CourseId"],
                        CourseName = reader["CourseName"].ToString(),
                        Description = reader["Description"].ToString(),
                        Duration = reader["Duration"].ToString(),
                        ImageUrl = reader["ImageUrl"].ToString()
                    });
                }
            }

            // Fetch Students
            using (var cmd = new SqlCommand("SELECT * FROM Students", con))
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    viewModel.Students.Add(new Student
                    {
                        StudentId = (int)reader["StudentId"],
                        StudentName = reader["StudentName"].ToString(),
                        Email = reader["Email"].ToString(),
                        Phone = reader["Phone"].ToString()
                    });
                }
            }

            return View(viewModel);
        }
    }
}