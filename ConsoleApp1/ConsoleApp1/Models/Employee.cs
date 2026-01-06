

namespace ConsoleApp1.Models
{
    public class Employee : BaseEntity
    {
        public string FullName { get; set; }
        public string Adress { get; set; }
        public string Email { get; set; }
        public int Age { get; set; }
        public int Salary { get; set; }
    }
}
