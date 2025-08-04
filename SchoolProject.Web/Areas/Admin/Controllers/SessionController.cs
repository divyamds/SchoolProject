using Microsoft.AspNetCore.Mvc;
using SchoolProject.Models;
using SchoolProject.Services;
using SchoolProject.Utilities;
using SchoolProject.ViewModels;

namespace SchoolProject.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class SessionContoller : Controller
    {
        private ISessionService _sessionService;


        public SessionContoller(ISessionService sessionService)
        {
            _sessionService = sessionService;
        }
        [HttpGet]
        public IActionResult Index(int PageNumber = 1, int PageSize = 10)
        {
            PagedResult<SessionViewModel> Session = _sessionService.GetAll(PageNumber, PageSize);
            return View(Session);
        }
        [HttpGet]
        public IActionResult Create()
        {
            CreateSessionViewModel vm = new CreateSessionViewModel();
            vm.Start = DateTime.Now.Year.ToString();
            var afteryear = DateTime.Now.AddYears(1);
            vm.End = afteryear.Year.ToString();
            return View(vm);

        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateSessionViewModel vm)
        {
            if (vm == null)
            {
                return View();
            }
            await _sessionService.Add(vm);
            return RedirectToAction("Index");
        }

    }
}
