using LibraryManagementSystem.Data;
using LibraryManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Controllers
{
    public class IssueRecordController : Controller
    {
        private readonly AppDbContext _context;
        public IssueRecordController(AppDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            var issues = _context.IssueRecords
                            .Include(i => i.Book)
                            .Include(i => i.Student);
            return View(issues);
        }

        public IActionResult Create()
        {
            ViewBag.Books = _context.Books.ToList();
            ViewBag.Students = _context.Students.ToList();
            return View();
        }

        [HttpPost]
        public IActionResult Create(int BookId, int StudentId)
        {
            var book = _context.Books.Find(BookId);
            if(book == null || book.Quantity <= 0)
            {
                return Content("Book Not Available");
            }
            var issue = new IssueRecord
            {
                BookId = BookId,
                StudentId = StudentId,
                IssuedDate = DateTime.Now
            };
            book.Quantity--;
            _context.IssueRecords.Add(issue);
            _context.SaveChanges();
            return Content("Book Issued Successfully");
        }

        [HttpPost]
        public IActionResult Return(int Id)
        {
            var issueRec = _context.IssueRecords.Find(Id);
            
            if(issueRec == null)
            {
                return Content(Id + " Issue Record not found");
            }
            issueRec.ReturnedDate = DateTime.Now;
            var book = _context.Books.Find(issueRec.BookId);
            if(book == null)
            {
                return Content("Book not found");
            }
            book.Quantity--;
            _context.SaveChanges();
            return RedirectToAction("Index");
        } 
    }
}
