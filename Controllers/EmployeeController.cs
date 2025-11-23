using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Models;
using WebApplication1.Models.repository;
using WebApplication1.viewModel;

namespace WebApplication1.Controllers
{
    [Authorize] // you can't  go anywhere without authorization except [AllowAnonymous] 


    //coockies is set of claims
    public class EmployeeController : Controller
    {
        //Mictocontext context = new Mictocontext();
        IDepartmentRepo departmentRepo;
        IEmployeeRepo employeeRepo;
        
        public EmployeeController(IDepartmentRepo DeptRepo ,IEmployeeRepo EmpRepo )
        {
            departmentRepo = DeptRepo;
            employeeRepo=EmpRepo;

        }



        [HttpGet]
        
        public IActionResult New()
        {
            ViewData["DeptList"] = departmentRepo.GetAll();
            return View("New");

        }

        [HttpPost]
        public IActionResult SaveNew(Employee empFromRequest)
        {
            if (ModelState.IsValid)
            {
                // add error if department not selected
                if (empFromRequest.DepartmentID != 0)
                {

                    //new way  to add new one
                    employeeRepo.Add(empFromRequest);
                    employeeRepo.Save();
                    return RedirectToAction("Index");


                    ////////////////////////////////////////


                    //Old Way to Add New Employee

                    //context.employee.Add(empFromRequest);
                    //context.SaveChanges();
                    //return RedirectToAction("Index");
                }
                else
                {
                    ModelState.AddModelError("DepartmentID","Select Deparment");
                }

            }
            ViewData["DeptList"] = departmentRepo.GetAll();
            return View("New", empFromRequest);
        }





        [AllowAnonymous]
        public IActionResult Index()
        {
           
            return View("Index",employeeRepo.GetAll()); 
        }



        public IActionResult Delete(int id)
        {
            Employee emp = employeeRepo.GetById(id);
            if (emp != null) 
            {
                employeeRepo.Delete(id);
                employeeRepo.Save();
             
            }
            return RedirectToAction("Index");

        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            //Employee empMdodel = context.employee.FirstOrDefault(x => x.Id == id);

            Employee empModel = employeeRepo.GetById(id);
            List<Department> DepartmentList = departmentRepo.GetAll();

            empWithDeptListViewModel EmpViewModel=  new empWithDeptListViewModel();
            EmpViewModel.Id = empModel.Id;
            EmpViewModel.Name = empModel.Name;
            EmpViewModel.imageUrl = empModel.imageUrl;
            EmpViewModel.Salary = empModel.Salary;
            EmpViewModel.jobTitle = empModel.jobTitle;
            EmpViewModel.Address = empModel.Address;
            EmpViewModel.DepartmentID = empModel.DepartmentID;
            EmpViewModel.DeptList = DepartmentList;

            return View("Edit",EmpViewModel);
        }


        [HttpPost]
        public IActionResult saveEdit
        (int id,empWithDeptListViewModel empFromRequest)//Employee empFromRequest)
        {
            if (ModelState.IsValid)
            {
               Employee empFromDB =  employeeRepo.GetById(id); 
                   // context.employee.FirstOrDefault(x => x.Id == empFromRequest.Id);
                empFromDB.Name = empFromRequest.Name;
                empFromDB.Salary = empFromRequest.Salary;
                empFromDB.jobTitle = empFromRequest.jobTitle;
                empFromDB.imageUrl = empFromRequest.imageUrl;
                empFromDB.Address = empFromRequest.Address;
                empFromDB.DepartmentID = empFromRequest.DepartmentID;
                //empFromDB.Id = empFromRequest.Id; 
                employeeRepo.Update(empFromDB);
                employeeRepo.Save();
                return RedirectToAction("Index"); 
                
            }
            empFromRequest.DeptList = departmentRepo.GetAll();
            return View("Edit", empFromRequest);
        }
        


        public IActionResult Details(int id)
        {
            string msg = "Hello from action";
            int temp = 50;
            List<string>  branches=new List<string>();
            branches.Add("karak");
            branches.Add("Amman");
            branches.Add("Irbid");
            ViewData["msg"] = msg;
            ViewData["temp"] = temp;
            ViewData["branches"] = branches;
            ViewBag.color = "green";



            Employee empModel = employeeRepo.GetById(id);
            return View("Details",empModel);
        }




        //connect viewmodel with view to add something out of database 
        public IActionResult DetailsVM(int id)
        {
            Employee empModel = employeeRepo.GetById(id);


            List<string> branches = new List<string>();
            branches.Add("karak");
            branches.Add("Amman");
            branches.Add("Irbid");
            //declare  view model
            EmpColorBranchTempViewModel empVM =
                new EmpColorBranchTempViewModel();

            //mapping

            empVM.EmpName = empModel.Name;
            empVM.DeptName = empModel.Department.Name;
            empVM.Salary = empModel.Salary;
            empVM.color = "red";
            empVM.Temp = 50;
            empVM.msg = "Hello from view model";
            empVM.Branches = branches;

             return View("DetailsVM",empVM);

        }
    }
}
