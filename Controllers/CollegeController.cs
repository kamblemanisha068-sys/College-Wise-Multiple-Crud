using CollegeWiseStudentMultiple.Data;
using CollegeWiseStudentMultiple.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CollegeWiseStudentMultiple.Controllers
{
    public class CollegeController : Controller
    {
        private readonly SCDBContext db;

        public CollegeController(SCDBContext context)
        {
            this.db = context;
            
        }
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var college = await db.Colleges.ToListAsync();
            return View(college);
        }
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            return View();
        }
        [HttpPost]
        public async Task <IActionResult> Create(College clg)
        {
            if(ModelState.IsValid)
            {
                await db.Colleges.AddAsync(clg);
                await db.SaveChangesAsync();
                TempData["SuccessMessage"] = "College Added Successfully";
                return RedirectToAction("Index");
            }
            return View(clg);
        }
    }
}
