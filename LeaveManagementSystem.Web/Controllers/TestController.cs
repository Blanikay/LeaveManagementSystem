using LeaveManagementSystem.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace LeaveManagementSystem.Web.Controllers
{
    public class TestController : Controller
    {
        public IActionResult Index()
        {
            var data = new TestViewModel
            {
                Name = "Blanikay is now a Student of MVC Mastery",
                DateOfBirth = new DateTime(1998,05,20)
            };
            return View(data);
        }
    }
}
