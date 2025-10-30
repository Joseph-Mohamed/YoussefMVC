using Demo.DataAccess.Models.DepartmentModule;
using Demo.DataAccess.Models.EmployeeModule;

namespace Demo.DataAccess.Data.Repositories.Interfaces
{
    public interface IEmployeeRepository: IGenericRepository<Employee>
    {
        //int Add(Employee employee);
        //IEnumerable<Employee> GetAll(bool withTracking = false);
        //Employee? GetById(int id);
        //int Remove(Employee employee);
        //int Update(Employee employee);
    }
}
