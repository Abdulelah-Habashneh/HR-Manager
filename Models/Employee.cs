using Newtonsoft.Json.Serialization;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Models
{
    public class Employee
    {
        public int Id { get; set; }




        [Display(Name ="Full Name")]
        [Required]
        [MaxLength(25,ErrorMessage ="name must me smaller than 25 letters")]
        [MinLength(1)]
        public string Name { get; set; }


        [Required]
        [Range(1000, 100000,ErrorMessage ="Salary must be 1000-10000")]
        public int Salary { get; set; }

        public string jobTitle { get; set; }

        public string imageUrl { get; set; }


        public string Address { get; set; }

        [ForeignKey("Department")]
        [Display(Name="Department ")]
        public int DepartmentID { get; set; }

        public Department? Department { get; set; } 

    }
}
