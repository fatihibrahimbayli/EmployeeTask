using ConsoleApp1.Data;
using ConsoleApp1.Models;
using ConsoleApp1.Services.Interfaces;


namespace ConsoleApp1.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly AppDbContext _context;

        public EmployeeService()
        {
            _context = new AppDbContext();
        }

         public Employee[] GetAll()
        {
            var employees = _context.GetAllEmployees();
            return employees;
        }

         public Employee GetById(int id)
        {
            var emp = _context.GetAllEmployees().FirstOrDefault(m=>m.Id==id);
            return emp;
        }

       
    }
}
