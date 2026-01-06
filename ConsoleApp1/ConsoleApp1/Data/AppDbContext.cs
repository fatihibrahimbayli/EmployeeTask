using ConsoleApp1.Models;

namespace ConsoleApp1.Data
{
    internal class AppDbContext
    {
        public Employee[] GetAllEmployees()
        {
            Employee emp1 = new()
            {
                Id = 1,
                FullName = "Fatih Ibrahimbayli",
                Adress = "Hezi Aslanov",
                Email = "fatihibrahimbayli@gmail.com",
                Age = 25,
                Salary = 2000
            };
            Employee emp2 = new()
            {
                Id = 2,
                FullName = "Eli Salahov",
                Adress = "Sumqayit",
                Email = "elisalahov@gmail.com",
                Age = 18,
                Salary = 2300
            };
            Employee emp3 = new()
            {
                Id = 3,
                FullName = "Ugur Sultanov",
                Adress = "Hezi Aslanov",
                Email = "sultanovugur@gmail.com",
                Age = 22,
                Salary = 1750
            };
            Employee[] employees = [emp1, emp2, emp3];
            return employees;
            

        } 
    }
}
