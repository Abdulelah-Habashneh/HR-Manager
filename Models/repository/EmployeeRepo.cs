namespace WebApplication1.Models.repository
{
    public class EmployeeRepo:IEmployeeRepo
    {
        private readonly Mictocontext context;
        public EmployeeRepo(Mictocontext context)
        {
            this.context = context;
        }
        //public EmployeeRepo()
        //{
        //    using var _ = context = new Mictocontext();   
        //}

        public void Add(Employee obj)
        {
            context.Add(obj);
        }

        public void Update(Employee obj)
        {
            context.Update(obj);
        }

        public void Delete(int id)
        {
            Employee Emp = GetById(id);
            context.Remove(Emp);
        }

        public List<Employee> GetAll()
        {
            return context.employee.ToList();
        }

        public Employee GetById(int id) 
        {
            return context.employee.FirstOrDefault(e => e.Id == id);
        
        }

        public void Save()
        {
            context.SaveChanges();
        }

        public List<Employee> GetByDeptId(int DeptId)
        {
           
            return context.employee.Where(x=>x.DepartmentID == DeptId).ToList();
        }
    }
}
