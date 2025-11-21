using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using SchoolManagement.Models;

namespace SchoolManagement.Controllers
{
    public class DashboardController : Controller
    {
        private readonly IConfiguration _config;

        public DashboardController(IConfiguration config)
        {
            _config = config;
        }

        public IActionResult Index()
        {
            var username = "Student";
            // Check if user is logged in
            //var username = HttpContext.Session.GetString("Username");
            //if (string.IsNullOrEmpty(username))
            //    return RedirectToAction("Index", "Login");

            ViewBag.Username = username;

            // Fetch courses from database
            var courses = new List<CourseModel>();
            using var con = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            var cmd = new SqlCommand("SELECT CourseId, CourseName, Description, Duration, ImageUrl, VideoUrl FROM Courses", con);
            con.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                courses.Add(new CourseModel
                {
                    CourseId = (int)reader["CourseId"],
                    CourseName = reader["CourseName"].ToString(),
                    Description = reader["Description"].ToString(),
                    Duration = reader["Duration"].ToString(),
                    ImageUrl = reader["ImageUrl"].ToString(),
                    VideoUrl = reader["VideoUrl"].ToString()
                });
            }

            return View(courses);
        }
        public IActionResult Details(int id)
        {
            var username = "Dhruvik"; // replace with session if needed
            if (string.IsNullOrEmpty(username))
                return RedirectToAction("Index", "Login");

            CourseModel course = null;

            using var con = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            var cmd = new SqlCommand(@"SELECT CourseId, CourseName, Description, Duration, ImageUrl, UploadedVideoPath 
                               FROM Courses WHERE CourseId=@id", con);
            cmd.Parameters.AddWithValue("@id", id);
            con.Open();
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                string baseUrl = $"{Request.Scheme}://{Request.Host}";

                var videoFile = reader["UploadedVideoPath"]?.ToString();
                var imageFile = reader["ImageUrl"]?.ToString();

                course = new CourseModel
                {
                    CourseId = (int)reader["CourseId"],
                    CourseName = reader["CourseName"].ToString(),
                    Description = reader["Description"].ToString(),
                    Duration = reader["Duration"].ToString(),
                    VideoUrl = !string.IsNullOrEmpty(videoFile) ? $"{baseUrl}/{videoFile}" : null,
                    ImageUrl = !string.IsNullOrEmpty(imageFile) ? $"{baseUrl}/{imageFile}" : null
                };
            }

            if (course == null)
                return NotFound();

           return View(course);
        }
    }
}
