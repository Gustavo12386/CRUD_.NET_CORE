using PrimeiraAPI.Models;

namespace PrimeiraAPI.Repositories
{
    public interface IEmployeeRepository
    {
        void Add(Employee employee);

        List<Employee> Get();

        Employee? GetById(int id);
        void Update(Employee employee);
        void Delete(Employee employee);
    }
}


