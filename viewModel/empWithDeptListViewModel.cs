using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Reflection.Metadata.Ecma335;
using WebApplication1.Models;

namespace WebApplication1.viewModel
{
    public class empWithDeptListViewModel
    {
        public int Id { get; set; }

        [Display(Name="Full Name")]
        public string Name { get; set; }

        public int Salary { get; set; }

        public string jobTitle { get; set; }

        public string? imageUrl { get; set; }


        public string Address { get; set; }

      
        public int DepartmentID { get; set; }

        public List<Department> DeptList { get; set; }
    }
}
