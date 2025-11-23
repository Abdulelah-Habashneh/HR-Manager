using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Threading.Tasks;
using WebApplication1.Models;
using WebApplication1.viewModel;

namespace WebApplication1.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> userManager;
        private readonly SignInManager<ApplicationUser> signInManager;

        public AccountController
        (UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager)
        {
            this.userManager = userManager;
            this.signInManager = signInManager;

        }




        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View("Login");
        }
        [HttpPost]
        [ValidateAntiForgeryToken] //Protects against CSRF attacks by validating a security token generated within the page
        public async Task<IActionResult> SaveLogin(LoginUserViewModel userViewModel)
        {
            if (ModelState.IsValid)
            {
                //check fount or not 
                ApplicationUser appUser= await userManager.FindByNameAsync(userViewModel.Name);
                if (appUser != null) 
                {
                bool found = await userManager.CheckPasswordAsync(appUser,userViewModel.Password);
                    if (found)
                    {
                        //cookie
                        // add my own claims
                        List<Claim> claims = new List<Claim>();
                        claims.Add(new Claim("User Adderss",appUser.Address));
 
                        await signInManager.SignInWithClaimsAsync(appUser, userViewModel.RememberMe, claims);
 
                        // await signInManager.SignInAsync(appUser, userViewModel.RememberMe); //if i dont want add my own claims
                        return RedirectToAction("Index", "Employee");
                    }

                }
                ModelState.AddModelError("", "UserName Or Password Wrong");


                //create cookie
            }

            return View("Login", userViewModel);
        
        }


        public async Task<IActionResult> SignOut()
        {
          await  signInManager.SignOutAsync();
            return View("Login");
        }

        public async Task<IActionResult> SaveRegister(RegisterViewModel UserViewModel)
        {
            if (ModelState.IsValid)
            {
                //mapping
                ApplicationUser AppUser = new ApplicationUser();
                AppUser.Address = UserViewModel.Address;
                AppUser.UserName = UserViewModel.UserName;
                AppUser.PasswordHash = UserViewModel.Password;

                //save database

                IdentityResult result = await userManager.CreateAsync(AppUser, UserViewModel.Password);//add "UserViewModel.Password" to hash password 
                if (result.Succeeded)
                {
                    // note : Here i back to make assign to role 
                    // assign to role:
                         await userManager.AddToRoleAsync(AppUser,"Admin");
                    
                    



                    //cookie
                    //create cookie and send data(AppUser) and make it session(Flase) 
                    await signInManager.SignInAsync(AppUser, false);
                    return RedirectToAction("Index", "Employee");
                }
                foreach (var item in result.Errors)
                {
                    ModelState.AddModelError("", item.Description);
                }

            }

            return View("Register", UserViewModel);


        }
    }

}
