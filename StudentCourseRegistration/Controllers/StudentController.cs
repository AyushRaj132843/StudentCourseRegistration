
using Microsoft.AspNetCore.Mvc;
using StudentCourseRegistration.Models;

namespace StudentCourseRegistration.Controllers
{
    public class StudentController : Controller
    {
        // In-memory list to store student records
        private static List<Student> students = new List<Student>();

        // Display all registered students
        public IActionResult Index()
        {
            return View(students);
        }

        // Display registration form (GET)
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // Receive registration form data (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Student student)
        {
            if (ModelState.IsValid)
            {
                student.Id = students.Count > 0
                    ? students.Max(s => s.Id) + 1
                    : 1;

                students.Add(student);

                return RedirectToAction("Index");
            }

            return View(student);
        }

        // Display individual student details
        public IActionResult Details(int id)
        {
            var student = students.FirstOrDefault(s => s.Id == id);

            if (student == null)
            {
                return NotFound();
            }

            return View(student);
        }
    }
}
