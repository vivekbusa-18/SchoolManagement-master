using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using SchoolManagement.Models;

namespace SchoolManagement.Controllers
{
    public class AdminController : Controller
    {
        private readonly IConfiguration _config;

        public AdminController(IConfiguration config)
        {
            _config = config;
        }

        // GET: Admin/Login
        public IActionResult Login()
        {
            return View();
        }

        // POST: Admin/Login
        [HttpPost]
        public IActionResult Login(AdminModel model)
        {
            
            using var con = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            var cmd = new SqlCommand("SELECT * FROM Admins WHERE Username=@Username AND Password=@Password", con);
            cmd.Parameters.AddWithValue("@Username", model.Username);
            cmd.Parameters.AddWithValue("@Password", model.Password); // plain text for demo

            con.Open();
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                //HttpContext.Session.SetString("AdminUsername", reader["Username"].ToString());
                //HttpContext.Session.SetInt32("AdminId", (int)reader["AdminId"]);
                return RedirectToAction("Dashboard", "AdminDashboard");
            }

            ModelState.AddModelError("", "Invalid username or password");
            return View(model);
        } 
        // GET: Admin/Logout
        public IActionResult Logout()
        {
            //HttpContext.Session.Remove("AdminUsername");
            //HttpContext.Session.Remove("AdminId");
            return RedirectToAction("Login");
        }

    }
}
