using LibraryManagementSystem.Data;
using LibraryManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagementSystem.Controllers
{
    public class BranchController : Controller
    {
        private readonly AppDbContext _context;
        public BranchController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View(_context.Branches);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Branch branch)
        {
            if(_context.Branches.Any(b => b.Name == branch.Name))
            {
                return Content("Branch exists already");
            }
            _context.Branches.Add(branch);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            var branch = _context.Branches.FirstOrDefault(b => b.Id == id);
            _context.Branches.Remove(branch);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult Edit(int id)
        {
            var branch = _context.Branches.FirstOrDefault(b => b.Id == id);
            return View(branch);
        }

        [HttpPost]
        public IActionResult Edit(Branch branch)
        {
            _context.Branches.Update(branch);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
