using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using WebApplication1.viewModel;

namespace WebApplication1.Controllers
{
    [Authorize(Roles ="Admin")]
    public class RoleController : Controller
    {

        private readonly RoleManager<IdentityRole> roleManager;
        public RoleController(RoleManager<IdentityRole> roleManager)
        {
            this.roleManager = roleManager;
        }

        [HttpGet]
         public IActionResult AddRole()
        {
            return View ("AddRole");
        }
        [HttpPost]
        public async Task<IActionResult> SaveRole(RoleViewModel roleViewModel) 
        {
            if (ModelState.IsValid)
            {
                IdentityRole role = new IdentityRole();
                role.Name = roleViewModel.RoleName;
             IdentityResult result= await   roleManager.CreateAsync(role);

                if (result.Succeeded) 
                {
                    return View("AddRole");
                }
                foreach(var item in result.Errors)
                {
                    ModelState.AddModelError("", item.Description);
                }

                 
                //save in database
            }

            return View("AddRole", roleViewModel);
         }

    }
}
