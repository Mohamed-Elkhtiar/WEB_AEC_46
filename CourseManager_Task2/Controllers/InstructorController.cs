using CourseManager_Task2.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CourseManager_Task2.Controllers
{
    public class InstructorController : Controller
    {
        Context context = new Context();
        public IActionResult Index()
        {
            List<Instructor> instructors = context.Instructor.Include(i=>i.Department).Include(i=>i.Course).ToList();

            
            return View("Index",instructors);
        }

        public IActionResult Detail(int id)
        {
            Instructor ins = context.Instructor.Include(i=>i.Course).Include(i=>i.Department).FirstOrDefault(i => i.Id == id);

            

            return View(ins); // 🔥 مهم جدا
        }
    }
}
