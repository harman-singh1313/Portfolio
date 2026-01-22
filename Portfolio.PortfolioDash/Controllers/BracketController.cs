using Microsoft.AspNetCore.Mvc;
using Dapper;
using Microsoft.Data.SqlClient;
using System.Data;
using Portfolio.PortfolioDash.Models;

namespace Portfolio.PortfolioDash.Controllers
{
    public class BracketController : Controller
    {
        private readonly string _string;
        public BracketController(IConfiguration configuration)
        {
            _string = configuration.GetConnectionString("defaultConnection");
        }
        private IDbConnection GetConnection() => new SqlConnection(_string);
        public IDbConnection Db()=> new SqlConnection(_string);
        public async Task<IActionResult> Leads()
        {
            using var con = GetConnection();
            var query = "SELECT * FROM dbo.Portfolio ORDER BY Id DESC";
            var leads = await con.QueryAsync<Lead>(query);
            return View(leads);
        }
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Alerts()
        {
            return View();
        }

        public IActionResult Blank()
        {
            return View();
        }


        public IActionResult Blog_List()
        {
            return View();
        }

        public IActionResult Blog_Single()
        {
            return View();
        }

        public IActionResult Bug_Issues()
        {
            return View();
        }

        public IActionResult Bug_Tracker()
        {
            return View();
        }

        public IActionResult Buttons()
        {
            return View();
        }

        public IActionResult Calender()
        {
            return View();
        }

        public IActionResult Code_Editor()
        {
            return View();
        }

        public IActionResult Compose()
        {
            return View();
        }

        public IActionResult Email()
        {
            return View();
        }

        public IActionResult Extras()
        {
            return View();
        }

        public IActionResult Fix_Width_NOLeft()
        {
            return View();
        }

        public IActionResult Fixed_Width()
        {
            return View();
        }
        public IActionResult Fixed_Width2()
        {
            return View();
        }

        public IActionResult Form_Layouts()
        {
            return View();
        }

        public IActionResult Form_Validation()
        {
            return View();
        }

        public IActionResult Form_Wizards()
        {
            return View();
        }
        public IActionResult General_Forms()
        {
            return View();
        }

        public IActionResult Graphs()
        {
            return View();
        }

        public IActionResult Horizontal_Menu()
        {
            return View();
        }
        public IActionResult Horizontal_Menu2()
        {
            return View();
        }

        public IActionResult Icons()
        {
            return View();
        }

        public IActionResult Invoice()
        {
            return View();
        }
        public IActionResult Layouts()
        {
            return View();
        }
        public IActionResult Lead_Details()
        {
            return View();
        }
            public IActionResult Maps()
        {
            return View();
        }
        public IActionResult Media_Manager()
        {
            return View();
        }
        public IActionResult Models()
        {
            return View();
        }
        public IActionResult NotFound()
        {
            return View();
        }
        public IActionResult People_Directory()
        {
            return View();
        }
        public IActionResult Profile()
        {
            return View();
        }
        public IActionResult Read()
        {
            return View();
        }
        public IActionResult Read_Emails()
        {
            return View();
        }
        public IActionResult Search_Results()
        {
            return View();
        }
        public IActionResult Badges()
        {
            return View();
        }
        public IActionResult SignUp()
        {
            return View();
        }
        public IActionResult Signin()
        {
            return View();
        }
        public IActionResult Slider()
        {
            return View();
        }
        public IActionResult Tables()
        {
            return View();
        }
        public IActionResult Tabs_Accrodions()
        {
            return View();
        }
        public IActionResult Thanks()
        {
            return View();
        }
        public IActionResult Time_Line()
        {
            return View();
        }
        public IActionResult Typography()
        {
            return View();
        }
        public IActionResult View_Issue()
        {
            return View();
        }
        public IActionResult Widgets()
        {
            return View();
        }
        public IActionResult Wysiwyg()
        {
            return View();
        }
        public IActionResult X_Editable()
        {
            return View();
        }


    }
}
