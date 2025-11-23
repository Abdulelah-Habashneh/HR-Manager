using Microsoft.CodeAnalysis.FlowAnalysis.DataFlow;
using Microsoft.EntityFrameworkCore.Update.Internal;

namespace WebApplication1.Models.repository
{
    public class DepartmentRepo:IDepartmentRepo
    {
        private readonly Mictocontext context;

        public DepartmentRepo(Mictocontext context)
        {
            this.context = context;
        
        }
            


       

        public void  Add(Department obj) 
        {
            context.Add(obj);

        }

        public void Update(Department obj)
        {
            context.Update(obj);
        }

        public void Delete(int id)
        {
            Department dept=GetById(id);
            context.Remove(dept);
        }

        public List<Department> GetAll()
        {
            return context.department.ToList();
        }

        public Department GetById(int id)
        {
            return context.department.FirstOrDefault(d => d.Id == id);
        }

        public void Save()
        {
            context.SaveChanges();
        }

    }
}
