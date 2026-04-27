using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Migrations.Operations;
using LibraryManagementSystem.Data;

namespace LibraryManagementSystem.Controllers
{
    public class AccountController : Controller
    {

        private readonly AppDbContext _context;

        public AccountController(AppDbContext appDbContext)
        {
            _context = appDbContext;
        }
        public IActionResult Index(char user)
        {
            return View(user);
        }

        [HttpPost]
        public IActionResult Login(string Email, string Password, char user)
        {
            if (user == 's')
            {
                var student = _context.Students.FirstOrDefault(s => s.Email == Email && s.Password == Password);

                if (student == null)
                {
                    return Content("Invalid Email or Password");
                }
                HttpContext.Session.SetInt32("StudentId", student.Id);
                return RedirectToAction("MyBooks", "Student");
            }
            else
            {
                var librarian = _context.Librarian.FirstOrDefault(s => s.Email == Email && s.Password == Password);

                if (librarian == null)
                {
                    return Content("Invalid Email or Password");
                }
                HttpContext.Session.SetInt32("LibrarianId", librarian.Id);
                return RedirectToAction("Index", "Librarian");
            }
        }
    }
}
