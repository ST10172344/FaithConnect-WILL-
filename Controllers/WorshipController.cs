using Microsoft.AspNetCore.Mvc;

namespace FaithConnect.Web.Controllers
{
    public class WorshipController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}