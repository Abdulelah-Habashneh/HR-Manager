/*
 using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace WebApplication1.Models
{
    public class Mictocontext : IdentityDbContext<ApplicationUser>
    {
        // الكونستركتور المطلوب لقراءة الاتصال من Program.cs
        public Mictocontext(DbContextOptions<Mictocontext> options)
            : base(options)
        {
        }

        public DbSet<Employee> employee { get; set; }
        public DbSet<Department> department { get; set; }
    }
}

*/










//*Hashing is working here
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace WebApplication1.Models
{
    public class Mictocontext : IdentityDbContext<ApplicationUser>
    {
        public Mictocontext()
        {
        }

        // هذا هو الكونستركتور المطلوب حتى يقرأ الاتصال من Program.cs
        public Mictocontext(DbContextOptions<Mictocontext> options)
            : base(options)
        { }




        public DbSet<Employee> employee { get; set; }
        public DbSet<Department> department { get; set; }
    }
}


////////////////////////////////////////////////////////////////////////////////////
//Before ChatGpt
/*
 using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Data.Common;

namespace WebApplication1.Models
{
    //public class Mictocontext : DbContext     note:before authontication and authorization
    public class Mictocontext : IdentityDbContext<ApplicationUser> //note : i put it here to add adddress to model
    {
        public DbSet<Employee> employee { get; set; }

        public DbSet<Department> department { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Data Source=LENOVOI7G11;Initial Catalog=MicroAbd;Integrated Security=True;Connect Timeout=30;Encrypt=False;Trust Server Certificate=True;Application Intent=ReadWrite;Multi Subnet Failover=False");

            base.OnConfiguring(optionsBuilder);
        }
    }
}*/

