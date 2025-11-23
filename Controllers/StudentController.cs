using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class StudentController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult showAll()
        {
            studentBL studentBL = new studentBL();
            List<student> studentListModel = studentBL.GetAll();

            return View("showAll",studentListModel);
        }
        public IActionResult Details(int id)
        {
            studentBL studentBL = new studentBL();
            student studentModel = studentBL.GetById(id);
              return View("showDetails", studentModel);//view showdateilas=>model student

        }
    }
}
