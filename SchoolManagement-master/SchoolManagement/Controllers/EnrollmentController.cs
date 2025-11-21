using Microsoft.AspNetCore.Mvc;
using System.Data;
using SchoolManagement.Models;
using Microsoft.Data.SqlClient;

namespace SchoolManagement.Controllers
{
    public class EnrollmentController : Controller
    {
        private readonly IConfiguration _config;

        public EnrollmentController(IConfiguration config)
        {
            _config = config;
        }

        public IActionResult Index()
        {
            List<Enrollment> list = new();
            using var con = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            var cmd = new SqlCommand("SELECT * FROM Enrollments", con);
            con.Open();
            var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new Enrollment
                {
                    EId = Convert.ToInt32(reader["EId"]),
                    StudentName = reader["StudentName"].ToString(),
                    Course = reader["Course"].ToString(),
                    EnrollDate = Convert.ToDateTime(reader["EnrollDate"])
                });
            }
            return View(list);
        }

        [HttpGet]
        public IActionResult Create() => View();

        [HttpPost]
        public IActionResult Create(Enrollment model)
        {
            using var con = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            var cmd = new SqlCommand("INSERT INTO Enrollments (StudentName, Course, EnrollDate) VALUES (@name, @course, @date)", con);
            cmd.Parameters.AddWithValue("@name", model.StudentName);
            cmd.Parameters.AddWithValue("@course", model.Course);
            cmd.Parameters.AddWithValue("@date", model.EnrollDate);
            con.Open();
            cmd.ExecuteNonQuery();
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            Enrollment model = new();
            using var con = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            var cmd = new SqlCommand("SELECT * FROM Enrollments WHERE EId=@id", con);
            cmd.Parameters.AddWithValue("@id", id);
            con.Open();
            var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                model.EId = Convert.ToInt32(reader["EId"]);
                model.StudentName = reader["StudentName"].ToString();
                model.Course = reader["Course"].ToString();
                model.EnrollDate = Convert.ToDateTime(reader["EnrollDate"]);
            }
            return View(model);
        }

        [HttpPost]
        public IActionResult Edit(Enrollment model)
        {
            using var con = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            var cmd = new SqlCommand("UPDATE Enrollments SET StudentName=@name, Course=@course, EnrollDate=@date WHERE EId=@id", con);
            cmd.Parameters.AddWithValue("@name", model.StudentName);
            cmd.Parameters.AddWithValue("@course", model.Course);
            cmd.Parameters.AddWithValue("@date", model.EnrollDate);
            cmd.Parameters.AddWithValue("@id", model.EId);
            con.Open();
            cmd.ExecuteNonQuery();
            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            using var con = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            var cmd = new SqlCommand("DELETE FROM Enrollments WHERE EId=@id", con);
            cmd.Parameters.AddWithValue("@id", id);
            con.Open();
            cmd.ExecuteNonQuery();
            return RedirectToAction("Index");
        }
    }
}
