using Microsoft.Build.Framework;
using WebApplication1.Models;
using System.ComponentModel.DataAnnotations;
using RequiredAttribute = System.ComponentModel.DataAnnotations.RequiredAttribute;


namespace WebApplication1.viewModel
{
    public class LoginUserViewModel
    {

        [Required(ErrorMessage = "الاسم مطلوب")]
        public string Name { get; set; }

        [DataType(DataType.Password)]
        public String Password { get; set; }

        [Display(Name="Remember Me")]
        public bool RememberMe { get; set; }
    }
}
