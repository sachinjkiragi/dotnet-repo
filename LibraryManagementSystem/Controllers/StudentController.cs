using LibraryManagementSystem.Data;
using LibraryManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagementSystem.Controllers
{
    public class StudentController : Controller
    {
        private readonly AppDbContext _context;
        public StudentController(AppDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            return View(_context.Students);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Student student)
        {
            if(_context.Students.Any(s => s.Email == student.Email)){
                return Content("Email exists already");
            }
            var rnd = new Random();
            student.Password = Convert.ToString(rnd.Next(100000, 1000000));
            _context.Students.Add(student);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult Edit(int Id)
        {
            var student = _context.Students.Find(Id);
            return View(student);
        }

        [HttpPost]
        public IActionResult Edit(Student student)
        {
            _context.Students.Update(student);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult Delete(int Id)
        {
            var student = _context.Students.Find(Id);
            _context.Students.Remove(student);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult MyBooks()
        {
            var studentId = HttpContext.Session.GetInt32("StudentId");
            var issues = _context.IssueRecords.Where(i => i.StudentId == studentId).ToList();
            foreach(var issue in issues)
            {
                issue.Book = _context.Books.Find(issue.BookId);
            }
            return View(issues);
        }

    }
}
