using Microsoft.AspNetCore.Mvc;
using SchoolProject.Services;
using SchoolProject.Utilities;
using SchoolProject.ViewModels;

namespace SchoolProject.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class GradeController : Controller
    {
        private IGradeService _gradeService;
       
     
        public GradeController(IGradeService gradeService)
        {
            _gradeService = gradeService;
        }
        [HttpGet]
        public IActionResult Index(int PageNumber = 1,int PageSize=10)
        {
            PagedResult<GradeViewModel> grade = _gradeService.GetAll(PageNumber, PageSize);
            return View(grade);
        }
        [HttpGet]
        public IActionResult AddGrade()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> AddGrade(CreateGradeViewModel vm)
        {
            await _gradeService.Add(vm);
            return RedirectToAction("Index");
        }
    }
}
