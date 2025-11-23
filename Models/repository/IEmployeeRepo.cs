namespace WebApplication1.Models.repository
{
    public interface IEmployeeRepo
    {


        public void Add(Employee obj);

        public void Update(Employee obj);

        public void Delete(int id);


        public List<Employee> GetAll();

        public Employee GetById(int id);

        public void Save();

        public List<Employee> GetByDeptId(int DeptId);
       
    }
}
