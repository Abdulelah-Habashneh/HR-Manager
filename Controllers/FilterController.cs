using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.filters;

namespace WebApplication1.Controllers
{
    // i will put it in program.cs to be visible in whole project//
    //[HandleError]


    [HandleError]
    [Authorize]
    public class FilterController : Controller
    {

        [AllowAnonymous]
        public IActionResult Index()
        {
            throw new Exception("Exception for index");
        }
        public IActionResult Index2()
        {
            throw new Exception("Exception for index");
        }
    }
}
