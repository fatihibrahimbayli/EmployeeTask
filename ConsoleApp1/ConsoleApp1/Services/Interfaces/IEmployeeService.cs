using ConsoleApp1.Models;
namespace ConsoleApp1.Services.Interfaces
{
    public interface IEmployeeService
    {
        Employee[] GetAll();
        Employee GetById(int id);
        

    }
}
