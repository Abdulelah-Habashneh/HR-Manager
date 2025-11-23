using Microsoft.AspNetCore.Mvc;

namespace WebApplication1.Controllers
{
    public class BindController : Controller
    {


        //request HTML 
        //Binding  preimtive (int ,string )
        public IActionResult TestPrmitive(string Name,int Age)
        {
            return Content($"{Name} \t {Age}");
        }
    }
}
