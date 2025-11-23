using System.ComponentModel.DataAnnotations;

namespace WebApplication1.viewModel
{
    public class RegisterViewModel
    {
        public string UserName { get; set; }

        [DataType(DataType.Password)]
        public string Password { get; set; }



        [Compare("Password")] //to check if password==confirm password
        [Display(Name ="Confirm Password")]
        public string ConfirmPassword { get; set; }
        public string Address { get; set; }
    }
}
