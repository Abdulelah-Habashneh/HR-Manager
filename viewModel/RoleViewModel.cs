using System.ComponentModel.DataAnnotations;

namespace WebApplication1.viewModel
{
    public class RoleViewModel
    {
        [Display(Name ="Role Name")]
        public string RoleName { get; set; }

    }
}
