using CodeFirstCRUD.Models;
using Microsoft.AspNetCore.Mvc;

namespace CodeFirstCRUD.Controllers
{
    public class AdminController : Controller
    {
        private readonly AppDbContext db;

        public AdminController(AppDbContext db)
        {
            this.db = db;
            
        }

        public IActionResult Index()
        {
            var students_list = db.Students.ToList();
            return View(students_list);
        }

        public IActionResult AddStudent()
        {
            return View();
        }


    }
}
