using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models;
using WebApplication1.Models.repository;

namespace WebApplication1.Controllers
{
    [Authorize]
    public class DepartmentController : Controller
    {
        // Mictocontext context = new Mictocontext();

    
        IDepartmentRepo departmentRepo;
        IEmployeeRepo employeeRepo;
        //EmployeeRepo employeeRepo;
        public DepartmentController(IDepartmentRepo DeptRepo ,IEmployeeRepo EmpRepo )
        {
            departmentRepo = DeptRepo;
            employeeRepo = EmpRepo;
        }
        public IActionResult Index()
        {
            List<Department> departmentList = departmentRepo.GetAll();

            return View("Index",departmentList);
        }
         //test for test view
        public IActionResult Test()
        {
            var departments = departmentRepo.GetAll();
            return View("Test", departments);  // هنا أرسلنا البيانات إلى Test.cshtml
        }

        // Get list of deparment in select tag

        public IActionResult DeptEmps()
        {
            return View("DeptEmps", departmentRepo.GetAll());//list <department>
        }


        // Get list of employee  by select department id
        //dont forget to put in interface and repo 
        public IActionResult GetEmpsByDeptId(int DeptId) 
        {
            List<Employee> EmpList= employeeRepo.GetByDeptId(DeptId);
            return Json(EmpList);
        }


        [HttpGet]
        public IActionResult Add()
        {
            return View("Add");
        }

        [HttpPost]
        public IActionResult SaveAdd(Department NewDeptFromRequest)
        {
           
                if (NewDeptFromRequest.Name != null)
                {
                departmentRepo.Add(NewDeptFromRequest);
                departmentRepo.Save();
                return RedirectToAction("Index");

                //old way to add
                //context.department.Add(NewDeptFromRequest);
                //context.SaveChanges();
                 //return RedirectToAction("Index");

            }
            return View("Add", NewDeptFromRequest);


            

        }

        public IActionResult Delete(int id)
        {
            Department dept=departmentRepo.GetById(id);
            if (dept != null)
            {
                departmentRepo.Delete(id);
                departmentRepo.Save();
            }
            return RedirectToAction("Index");   
        }
    }
}
