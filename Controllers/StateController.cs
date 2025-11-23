using Microsoft.AspNetCore.Mvc;

namespace WebApplication1.Controllers
{
    public class StateController : Controller
    {


        public IActionResult SetSession(string name)
        {
            HttpContext.Session.SetString("Name", name);

            HttpContext.Session.SetInt32("Age", 21);

            return Content("Data Session save success");
        }


        public IActionResult GetSession()
        {

            string n = HttpContext.Session.GetString("Name");
            int? a = HttpContext.Session.GetInt32("Age");

            return Content($"Name:{n}\t Age:{a}");

        }
    }
}
