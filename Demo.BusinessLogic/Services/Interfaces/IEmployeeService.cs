using Demo.BusinessLogic.DTOS.EmployeeDTOS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.BusinessLogic.Services.Interfaces
{
    public interface IEmployeeService
    {
        //Get All
        IEnumerable<EmployeeDto> GetAllEmployees(string? EmployeeSearchName,bool withTracking = false);

        //Get By Id
        EmployeeDetailsDto? GetEmployeeById(int id);

        //Create Employee
        int CreateEmployee(CreateEmployeeDto
            employeeDto);

        //Update Employee
        int UpdateEmployee(UpdatedEmployeeDto employeeDto);

        //Delete Employee
        bool DeleteEmployee(int id);
    }
}
