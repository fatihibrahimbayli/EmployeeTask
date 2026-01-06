using ConsoleApp1.Models;
using ConsoleApp1.Services;


namespace ConsoleApp1.Controllers
{
    public class EmployeeController
    {
        private readonly EmployeeService _employeeService;

        public EmployeeController()
        {
            _employeeService = new EmployeeService();
        }

        public void Showdatas()
        {
            Employee[] employees = _employeeService.GetAll();
            ShowItems(employees);
        }

        public void GetById()
        {           
            int id;
        Input: Console.WriteLine("Enter Id");
            string searchId = Console.ReadLine();
            var res = int.TryParse(searchId, out id);

            if (res)
            {
                Employee employee = _employeeService.GetById(id);
                if (employee == null)
                {
                    Console.WriteLine("Data not found");
                    goto Input;
                }
                else
                {
                    var result = $"{employee.Id} - {employee.FullName} - {employee.Adress} - {employee.Email} - {employee.Age} - {employee.Salary}";
                    Console.WriteLine(result);
                }
                    
            }
            else
            {
                Console.WriteLine("Data not found");
                goto Input;
            }

        }
        public void ShowItems(Employee[] arr)
        {
            
            foreach (var item in arr)
            {
                var result = $"{item.Id} - {item.FullName} - {item.Adress} - {item.Email} - {item.Age} - {item.Salary}";
                Console.WriteLine(result);
            }
        }
    }
 }

