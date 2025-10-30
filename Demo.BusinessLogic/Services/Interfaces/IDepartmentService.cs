using Demo.BusinessLogic.DTOS.DepartmentDTO;

namespace Demo.BusinessLogic.Services.Interfaces
{
    //V7!
    public interface IDepartmentService
    {
        int AddDepartment(CreateDepartmentDto departmentDto);
        bool DeleteDepartment(int id);
        IEnumerable<DepartmentDto> GetAllDepartments();
        DepartmentDetailsDto? GetDepartmentById(int id);
        int UpdateDepartment(UpdateDepartmentDto updatedDepartmentDto);
    }
}