using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using SchoolManagement.Models;

namespace SchoolManagement.Controllers
{
    public class LoginController : Controller
    {
        private readonly IConfiguration _config;

        public LoginController(IConfiguration config)
        {
            _config = config;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Index(Login model)
        {
            if (!ModelState.IsValid)
                return View(model);

            string connStr = _config.GetConnectionString("DefaultConnection");

            using var con = new SqlConnection(connStr);
            string query = "SELECT COUNT(*) FROM Students WHERE StudentName = @Username AND Password = @Password";
            using var cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@Username", model.Username);
            cmd.Parameters.AddWithValue("@Password", model.Password);

            con.Open();
            int count = (int)cmd.ExecuteScalar();

            if (count > 0)
            {
                // login successful
                //HttpContext.Session.SetString("Username", model.Username);
                return RedirectToAction("Index","Dashboard");
            }
            else
            {
                ViewBag.ErrorMessage = "Invalid username or password.";
                return View(model);
            }
        }

        public IActionResult Logout()
        {
            //HttpContext.Session.Clear();
            return RedirectToAction("Index");
        }

    }
}
