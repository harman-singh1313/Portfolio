using Dapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Portfolio.PortfolioApp.Models;
using System.Data;
using System.Diagnostics;
using System.Numerics;

namespace WebMVC.Controllers
{
    public class HomeController : Controller
    {
        private readonly string _string;

        public HomeController(IConfiguration configration )
        {
            _string = configration.GetConnectionString("defaultConnection");
        }

        private IDbConnection GetConnection() => new SqlConnection(_string);

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult About()
        {
            return View();
        }

        public IActionResult Projects()
        {
            return View();
        }

        public IActionResult ProjectDetails()
        {
            return View();
        }

        public IActionResult Contact()
        {
            return View();
        }
        [HttpPost]

        public async Task<IActionResult> Contact(Lead contact)
        {
            ModelState.Remove("Id");
            if (!ModelState.IsValid)
            {
                return View(contact);
            }
            using var con=GetConnection();
            var query = "INSERT INTO Portfolio (FirstName, LastName, Email, Phone)  VALUES (@FirstName, @LastName, @Email, @Phone)";
            var result = await con.ExecuteAsync(query,contact);
            return RedirectToAction("Index");

        }

        public IActionResult Blog()
        {
            return View();
        }

        public IActionResult BlogDetails()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
