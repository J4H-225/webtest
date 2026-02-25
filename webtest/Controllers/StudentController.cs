using Microsoft.AspNetCore.Mvc;
using webtest.Models;

namespace webtest.Controllers
{
    public class StudentController : Controller
    {
        private static List<StudentViewModel> RegisteredStudents = new List<StudentViewModel>();
        public IActionResult DKCN()
        {
            return View();
        }

        public IActionResult KQDK(StudentViewModel student)
        {
            RegisteredStudents.Add(student);
            int sameMajorCount = RegisteredStudents.FindAll(s => s.ChuyenNganh == student.ChuyenNganh).Count;

            ViewBag.MSSV = student.MSSV;
            ViewBag.HoTen = student.HoTen;
            ViewBag.DiemTB = student.DiemTB;
            ViewBag.ChuyenNganh = student.ChuyenNganh;
            ViewBag.SameMajorCount = sameMajorCount;
            return View();
        }
    }
}
