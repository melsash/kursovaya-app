using KursovayaApp.Models;
using System.Linq;

namespace KursovayaApp.Services
{
    public class EmployeeService
    {
        public List<Employee> Employees { get; set; } = new();

        public void AddEmployee(Employee employee)
        {
            Employees.Add(employee);
        }

        public double GetTotalWorkedHours()
        {
            return Employees.Sum(e => e.WorkedHours);
        }

        public double GetTotalSalary()
        {
            return Employees.Sum(e => e.Salary);
        }
    }
}