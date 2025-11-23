namespace WebApplication1.Models
{
    public class studentBL
    {
        List<student> students;
        public studentBL()
        {
            students = new List<student>();
            students.Add(new student() { Id=1,Name="ahmad",ImageUrl="1.jpg"});
            students.Add(new student() { Id = 2, Name = "karam", ImageUrl = "1.jpg" });
            students.Add(new student() { Id = 3, Name = "Abood", ImageUrl = "2.jpg" });
            students.Add(new student() { Id = 4, Name = "ramy", ImageUrl = "2.jpg" });
        }

        public List<student> GetAll()
        {
            return students;
        }

        public student GetById(int id)
        {
            return students.FirstOrDefault(x => x.Id == id);
        }

        
    }
}
