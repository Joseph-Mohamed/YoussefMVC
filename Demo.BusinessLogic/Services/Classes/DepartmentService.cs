using Demo.BusinessLogic.DTOS.DepartmentDTO;
using Demo.BusinessLogic.Factories;
using Demo.BusinessLogic.Services.Interfaces;
using Demo.DataAccess.Data.Repositories.Interfaces;


namespace Demo.BusinessLogic.Services.Classes
{
    //V6!
    public class DepartmentService(IUnitOfWork _unitOfWork) : IDepartmentService
    {
        //private readonly IDepartmentRepository _departmentRepository = departmentRepository;

        //method ==> Repository
        //public void Test (int id)
        //{
        //    var result = _departmentRepository.GetById( id );
        //}

        //V7
        //Get All ==> Id , Code , Name , Description , DateofCreation [Date part only]
        public IEnumerable<DepartmentDto> GetAllDepartments()
        {
            //Get All repository
            var departments = _unitOfWork.DepartmentRepository.GetAll();
            // Mapping ==> Department to DepartmentDto by extension method
            return departments.Select(d => d.ToDepartmentDto());
            // Mapping ==> Department to DepartmentDto 
            //return departments.Select(d => new DepartmentDto()
            //{

            //    DeptId = d.Id,
            //    Code = d.Code,
            //    Name = d.Name,
            //    Description = d.Description,
            //    DateOfCreation = d.CreatedOn.HasValue ? DateOnly.FromDateTime(d.CreatedOn.Value) : default 
            //    // 01/01/0001 ==> default value of date only



            //});
        }
        //Get By Id
        public DepartmentDetailsDto? GetDepartmentById(int id)
        {
            var department = _unitOfWork.DepartmentRepository.GetById(id);
            //if (department is null)
            //    return null;
            //Extension method mapping
            //if (department is null)
            //    return null;
            //return department.ToDepartmentDetailsDto();
            return department is null ? null : department.ToDepartmentDetailsDto();


            //Mapping types:-
            //AutoMapper ==> Package [AutoMapper]
            //Extension method mapping
            //Constructor mapping 



            //Mapping ==> Department to DepartmentDetailsDto

            //Constructor Mapping
            //return new DepartmentDetailsDto(department);

            //Manual mapping
            //return new DepartmentDetailsDto()
            //{
            //    Id = department.Id,
            //    Code = department.Code,
            //    Description = department.Description,
            //    Name = department.Name,
            //    CreatedBy = department.CreatedBy,
            //    IsDeleted = department.IsDeleted,
            //    ModifiedBy = department.ModifiedBy,
            //    CreatedOn = department.CreatedOn.HasValue ? DateOnly.FromDateTime(department.CreatedOn.Value) : default,
            //    ModifiedOn = department.ModifiedOn.HasValue ? DateOnly.FromDateTime(department.ModifiedOn.Value) : default,

            //};
        }
        //Add
        public int AddDepartment(CreateDepartmentDto departmentDto)
        {
            var department = departmentDto.ToEntity();
            _unitOfWork.DepartmentRepository.Add(department);
            return _unitOfWork.SaveChanges();
        }
        //Update
        public int UpdateDepartment(UpdateDepartmentDto updatedDepartmentDto)
        {
            _unitOfWork.DepartmentRepository.Update(updatedDepartmentDto.ToEntity());
            return _unitOfWork.SaveChanges();

        }

        //Delete
        public bool DeleteDepartment(int id)
        {
            var department = _unitOfWork.DepartmentRepository.GetById(id);
            if (department is null)
                return false;
             _unitOfWork.DepartmentRepository.Remove(department);
            return _unitOfWork.SaveChanges() > 0 ? true : false;
        }

    }
}
