using EVisa.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EVisa.Web.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly IEmployeeService _employeeService;

        public AdminController(IEmployeeService employeeService)
        {
            _employeeService = employeeService;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.TotalEmployees = await _employeeService.GetEmployeeCountAsync();
            ViewBag.TotalHR = 0;
            ViewBag.TotalVisaRequests = 0;
            ViewBag.TotalCountries = 0;

            return View();
        }
    }
}
