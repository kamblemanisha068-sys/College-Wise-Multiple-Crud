using CollegeWiseStudentMultiple.Data;
using CollegeWiseStudentMultiple.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CollegeWiseStudentMultiple.Controllers
{
    public class StudentController : Controller
    {
        private readonly SCDBContext db;

        public StudentController(SCDBContext context)
        {
            this.db = context;
        }
        [HttpGet]
        public async Task< IActionResult> Index()
        {
            var student = await db.Students.Include(s => s.College).ToListAsync();
            return View(student);
        }
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            ViewBag.Colleges = await db.Colleges.ToListAsync();
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(Student obj)
        {
            if (ModelState.IsValid) 
            {
                db.Students.Add(obj);
                await db.SaveChangesAsync();
                TempData["SuccessMessage"] = "Student Added Successfully";
                return RedirectToAction("Index");
            }
            ViewBag.Colleges = await db.Colleges.ToListAsync();
            return View(obj);
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            ViewBag.Colleges = await db.Colleges.ToListAsync();
            if(id == null)
            {
                return NotFound();
            }
            var student = await db.Students
                                   .Include(s => s.College)
                                   .FirstOrDefaultAsync(s => s.Student_ID == id);
            if ( student == null)
            {
                return NotFound();
            }
            return View(student);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(int? id, Student obj)
        {
            if(ModelState.IsValid)
            {
                db.Students.Update(obj);
                await db.SaveChangesAsync();
                TempData["SuccessMessage"] = "Student Updated Successfully";
                return RedirectToAction("Index");
            }
            ViewBag.Colleges = await db.Colleges.ToListAsync();

            return View(obj);
        }
        public async Task<IActionResult> Details(int? id)
        {
            if(id == null)
            {
                return NotFound();
            }
            var student = await db.Students.Include(s => s.College).FirstOrDefaultAsync(s => s.Student_ID == id);
            if(student == null)
            {
                return NotFound();
            }
            return View(student);
        }
        [HttpGet]
        public async Task<IActionResult> Delete(int? id)
        {
            if( id == null)
            {
                return NotFound();
            }
            var student = await db.Students.Include(s => s.College).FirstOrDefaultAsync(s => s.Student_ID == id);
            if(student == null)
            {
                return NotFound();
            }
            return View(student);
        }
        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int? id)
        {
            var student = await db.Students.FindAsync(id);
            if(student == null)
            {
                return NotFound();
            }
            db.Students.Remove(student);
            await db.SaveChangesAsync();
            TempData["SuccessMessage"] = "Student Deleted Successfully";
            return RedirectToAction("Index");
        }
    }
}
