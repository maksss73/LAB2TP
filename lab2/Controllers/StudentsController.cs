using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using lab2.Models;

namespace lab2.Controllers
{
    public class StudentsController : Controller
    {
        // GET: Students
        private static List<Student> students = new List<Student>();
        private static int nextId = 1001;                     

        private const string CurrentIndexKey = "CurrentStudentIndex";

        public StudentsController()
        {
            if (students.Count == 0)
            {
                students.Add(new Student
                {
                    StudentId = nextId++,
                    LastName = "Сидоров",
                    FirstName = "Алексей",
                    BirthDate = new DateTime(2003, 6, 15),
                    Phone = "+7(999)111-22-33",
                    Email = "sidorov@email.ru",
                    Group = "Иcт-21",
                    AverageGrade = 4.75m,
                    EducationForm = "Очная"
                });

                students.Add(new Student
                {
                    StudentId = nextId++,
                    LastName = "Кузнецова",
                    FirstName = "Мария",
                    BirthDate = new DateTime(2004, 2, 10),
                    Phone = "+7(999)444-55-66",
                    Email = "kuznetsova@email.ru",
                    Group = "Ист-22",
                    AverageGrade = 4.25m,
                    EducationForm = "Очная"
                });
            }
        }

        public ActionResult Index()
        {
            ViewBag.Title = "Список студентов";
            return View(students);
        }

        public ActionResult Details(int? id)  
        {
            if (id == null)
            {
                return HttpNotFound();   
            }

            int studentId = id.Value;

            var student = students.FirstOrDefault(s => s.StudentId == studentId);
            if (student == null)
                return HttpNotFound();

            int index = students.FindIndex(s => s.StudentId == studentId);
            TempData["CurrentStudentIndex"] = index;  

            bool useExternal = (index % 2 == 1);
            TempData["UseExternalHelper"] = useExternal;

            return View(student);
        }

        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Student student)
        {
            if (ModelState.IsValid)
            {
                student.StudentId = nextId++;
                students.Add(student);
                return RedirectToAction("Index");
            }
            return View(student);
        }

        public ActionResult Edit(int id)
        {
            var student = students.FirstOrDefault(s => s.StudentId == id);
            if (student == null) return HttpNotFound();
            return View(student);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Student student)
        {
            if (ModelState.IsValid)
            {
                var existing = students.FirstOrDefault(s => s.StudentId == student.StudentId);
                if (existing != null)
                {
                    existing.LastName = student.LastName;
                    existing.FirstName = student.FirstName;
                    existing.BirthDate = student.BirthDate;
                    existing.Phone = student.Phone;
                    existing.Email = student.Email;
                    existing.Group = student.Group;
                    existing.AverageGrade = student.AverageGrade;
                    existing.EducationForm = student.EducationForm;
                }
                return RedirectToAction("Index");
            }
            return View(student);
        }
    }
}