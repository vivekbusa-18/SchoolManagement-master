using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;
using SchoolManagement.Models;

namespace SchoolManagement.Controllers
{
    public class TeacherController : Controller
    {
        private readonly IConfiguration _config;

        public TeacherController(IConfiguration config)
        {
            _config = config;
        }

        public IActionResult Index()
        {
            var teachers = new List<Teacher>();
            using var con = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            var cmd = new SqlCommand("SELECT * FROM Teachers", con);
            con.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                teachers.Add(new Teacher
                {
                    TeacherId = (int)reader["TeacherId"],
                    Name = reader["Name"].ToString(),
                    Course = reader["Course"].ToString(),
                    Age = (int)reader["Age"]
                });
            }
            return View(teachers);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Teacher model)
        {
            if (!ModelState.IsValid)
                return View(model);

            using var con = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            var cmd = new SqlCommand("INSERT INTO Teachers (Name, Course, Age) VALUES (@Name, @Course, @Age)", con);
            cmd.Parameters.AddWithValue("@Name", model.Name);
            cmd.Parameters.AddWithValue("@Course", model.Course);
            cmd.Parameters.AddWithValue("@Age", model.Age);
            con.Open();
            cmd.ExecuteNonQuery();
            return RedirectToAction("Index");
        }

        public IActionResult Edit(int id)
        {
            Teacher teacher = new();
            using var con = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            var cmd = new SqlCommand("SELECT * FROM Teachers WHERE TeacherId=@id", con);
            cmd.Parameters.AddWithValue("@id", id);
            con.Open();
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                teacher.TeacherId = (int)reader["TeacherId"];
                teacher.Name = reader["Name"].ToString();
                teacher.Course = reader["Course"].ToString();
                teacher.Age = (int)reader["Age"];
            }
            return View(teacher);
        }

        [HttpPost]
        public IActionResult Edit(Teacher model)
        {
            if (!ModelState.IsValid)
                return View(model);

            using var con = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            var cmd = new SqlCommand("UPDATE Teachers SET Name=@Name, Course=@Course, Age=@Age WHERE TeacherId=@id", con);
            cmd.Parameters.AddWithValue("@Name", model.Name);
            cmd.Parameters.AddWithValue("@Course", model.Course);
            cmd.Parameters.AddWithValue("@Age", model.Age);
            cmd.Parameters.AddWithValue("@id", model.TeacherId);
            con.Open();
            cmd.ExecuteNonQuery();
            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            using var con = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            var cmd = new SqlCommand("DELETE FROM Teachers WHERE TeacherId=@id", con);
            cmd.Parameters.AddWithValue("@id", id);
            con.Open();
            cmd.ExecuteNonQuery();
            return RedirectToAction("Index");
        }
    }
}
