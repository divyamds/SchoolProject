using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SchoolProject.Services;
using SchoolProject.Utilities;
using SchoolProject.ViewModels;

namespace SchoolProject.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class StudentController:Controller

    {
        private IStudentService _studentService;
        private IGradeService _gradeService;
        private ISessionService _sessionService;
        public StudentController(IStudentService studentService, IGradeService gradeService, ISessionService sessionService)
        {
            _studentService = studentService;
            _gradeService = gradeService;
            _sessionService = sessionService;
        }

        [HttpGet]
        public async Task<IActionResult> AddStudent()
        {
            return View();
        }
        [HttpGet]
        public IActionResult Index(int PageNumber = 1, int PageSize = 10)
        {
            ViewBag.Grades = new SelectList(_gradeService.GetAll(), "Id", "Name");
          ViewBag.Sessions = new SelectList(_sessionService.GetAll(), "Id", "Combined");
            var Students = _studentService.GetAll(PageNumber, PageSize);
            return View(Students);
        }
        [HttpPost]
        public async Task<IActionResult> AddStudent(CreateStudentViewModel vm)
        {
            await _studentService.AddStudent(vm);
            return RedirectToAction("Index");
        }
    }
}
