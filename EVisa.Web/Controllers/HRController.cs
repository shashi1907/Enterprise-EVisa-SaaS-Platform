using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EVisa.Web.Controllers
{
    [Authorize(Roles = "HR")]
    public class HRController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}