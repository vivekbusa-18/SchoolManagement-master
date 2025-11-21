using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;
using SchoolManagement.Models;

namespace SchoolManagement.Controllers
{
    public class CourseController : Controller
    {
        private readonly IConfiguration _config;

        public CourseController(IConfiguration config)
        {
            _config = config;
        }

        public IActionResult Index()
        {
            var courses = new List<Course>();
            using var con = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            var cmd = new SqlCommand("SELECT * FROM Courses", con);
            con.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                courses.Add(new Course
                {
                    CourseId = (int)reader["CourseId"],
                    CourseName = reader["CourseName"].ToString(),
                    Duration = reader["Duration"].ToString()
                });
            }
            return View(courses);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(CourseModel model)
        {
            string imagePath = null;
            string videoPath = null;

            // Ensure upload folder exists
            string uploadFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");
            if (!Directory.Exists(uploadFolder))
                Directory.CreateDirectory(uploadFolder);

            // Handle image upload
            if (model.BannerImage != null && model.BannerImage.Length > 0)
            {
                string imageFileName = Guid.NewGuid().ToString() + Path.GetExtension(model.BannerImage.FileName);
                string imageFullPath = Path.Combine(uploadFolder, imageFileName);

                using (var stream = new FileStream(imageFullPath, FileMode.Create))
                {
                    model.BannerImage.CopyTo(stream);
                }

                imagePath = "/uploads/" + imageFileName; // to store in DB
            }

            // Handle video upload
            if (model.VideoFile != null && model.VideoFile.Length > 0)
            {
                string videoFileName = Guid.NewGuid().ToString() + Path.GetExtension(model.VideoFile.FileName);
                string videoFullPath = Path.Combine(uploadFolder, videoFileName);

                using (var stream = new FileStream(videoFullPath, FileMode.Create))
                {
                    model.VideoFile.CopyTo(stream);
                }

                videoPath = "/uploads/" + videoFileName; // to store in DB
            }

            // Save record in DB
            using var con = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            var cmd = new SqlCommand(@"INSERT INTO Courses 
        (CourseName, Description, Duration, VideoUrl, ImageUrl, UploadedVideoPath)
        VALUES (@Name, @Desc, @Duration, @VideoUrl, @ImageUrl, @VideoPath)", con);

            cmd.Parameters.AddWithValue("@Name", model.CourseName);
            cmd.Parameters.AddWithValue("@Desc", model.Description ?? "");
            cmd.Parameters.AddWithValue("@Duration", model.Duration);
            cmd.Parameters.AddWithValue("@VideoUrl", model.VideoUrl ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@ImageUrl", (object?)imagePath ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@VideoPath", (object?)videoPath ?? DBNull.Value);

            con.Open();
            cmd.ExecuteNonQuery();

            return RedirectToAction("Dashboard", "AdminDashboard");
        }

        public IActionResult Edit(int id)
        {
            CourseModel course = new();
            using var con = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            var cmd = new SqlCommand("SELECT * FROM Courses WHERE CourseId=@id", con);
            cmd.Parameters.AddWithValue("@id", id);
            con.Open();
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                course.CourseId = (int)reader["CourseId"];
                course.CourseName = reader["CourseName"].ToString();
                course.Duration = reader["Duration"].ToString();
                course.VideoUrl = reader["VideoUrl"].ToString();
                //course.ImageUrl = reader["ImageUrl"].ToString();
            }
            return View(course);
        }

        [HttpPost]
        public IActionResult Edit(CourseModel model)
        {
            using var con = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            var cmd = new SqlCommand("UPDATE Courses SET CourseName=@Name, Description=@Desc, Duration=@Duration, VideoUrl=@VideoUrl WHERE CourseId=@Id", con);
            cmd.Parameters.AddWithValue("@Id", model.CourseId);
            cmd.Parameters.AddWithValue("@Name", model.CourseName);
            cmd.Parameters.AddWithValue("@Desc", model.Description);
            cmd.Parameters.AddWithValue("@Duration", model.Duration);
            //cmd.Parameters.AddWithValue("@ImageUrl", model.ImageUrl);
            cmd.Parameters.AddWithValue("@VideoUrl", model.VideoUrl);
            con.Open();
            cmd.ExecuteNonQuery();

            return RedirectToAction("Dashboard", "AdminDashboard");
        }

        public IActionResult Delete(int id)
        {
            using var con = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            var cmd = new SqlCommand("DELETE FROM Courses WHERE CourseId=@id", con);
            cmd.Parameters.AddWithValue("@id", id);
            con.Open();
            cmd.ExecuteNonQuery();
            return RedirectToAction("Index");
        }
    }
}
