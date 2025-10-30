using AutoMapper;
using Demo.BusinessLogic.DTOS.EmployeeDTOS;
using Demo.BusinessLogic.Services.AttachmentService;
using Demo.BusinessLogic.Services.Interfaces;
using Demo.DataAccess.Data.Repositories.Interfaces;
using Demo.DataAccess.Models.EmployeeModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.BusinessLogic.Services.Classes
{
    public class EmployeeService(IUnitOfWork _unitOfWork, IMapper _mapper, IAttachmentService _attachmentService) : IEmployeeService
    {

        public IEnumerable<EmployeeDto> GetAllEmployees(string? EmployeeSearchName,bool withTracking = false)
        {
            //return _employeeRepository.GetAll(e => new EmployeeDto()
            //{
            //    Id = e.Id,
            //    Age = e.Age,
            //    Salary = e.Salary,
            //    Name = e.Name,
            //}).Where(e => e.Age > 27);

            //var employeesDto = _employeeRepository.GetIEnumerable()
            //    .Where(e => e.IsDeleted == false)
            //    .Select(e => new EmployeeDto()
            //    {
            //        Age = e.Age,
            //        Id = e.Id,
            //        Salary = e.Salary,    
            //    });

            //var employeesDto = _employeeRepository.GetIQueryable()
            //    .Where(e => e.IsDeleted == false)
            //    .Select(e => new EmployeeDto()
            //    {
            //        Age = e.Age,
            //        Id = e.Id,
            //        Salary = e.Salary,    
            //    });
            //return employeesDto.ToList();
            IEnumerable<Employee> employees;    
            if (!string.IsNullOrEmpty(EmployeeSearchName))
            {
                employees = _unitOfWork.EmployeeRepository.GetAll(e=> e.Name.ToLower().Contains(EmployeeSearchName.ToLower()));

            }
            else
            {
                employees = _unitOfWork.EmployeeRepository.GetAll(withTracking);
            }
            //var employees = _employeeRepository.GetAll(withTracking);
            var employeesDto = _mapper.Map<IEnumerable<Employee>, IEnumerable<EmployeeDto>>(employees);
            //var employeesDto = employees.Select(e => new EmployeeDto()
            //{
            //    Email = e.Email,
            //    Age = e.Age,
            //    Id = e.Id,
            //    Name = e.Name,
            //    Salary = e.Salary,
            //    IsActive = e.IsActive,
            //    Gender = e.Gender.ToString(),
            //    EmployeeType = e.EmployeeType.ToString()

            //});
            return employeesDto;
        }



        public EmployeeDetailsDto? GetEmployeeById(int id)
        {
            var employee = _unitOfWork.EmployeeRepository.GetById(id);
            return employee is null ? null : _mapper.Map<Employee, EmployeeDetailsDto>(employee);
            //new EmployeeDetailsDto()
            //{
            //    Email = employee.Email,
            //    Address = employee.Address,
            //    Age = employee.Age,
            //    Name = employee.Name,
            //    PhoneNumber = employee.PhoneNumber,
            //    IsActive = employee.IsActive,
            //    Id = employee.Id,
            //    Salary = employee.Salary,
            //    HiringDate = DateOnly.FromDateTime(employee.HiringDate),
            //    CreatedOn = employee.CreatedOn,
            //    ModifiedOn  = employee.ModifiedOn,
            //    CreatedBy =1,
            //    ModifiedBy =1,
            //    EmployeeType = employee.EmployeeType.ToString(),
            //    Gender = employee.Gender.ToString()


            //};
        }
            
        

        public int CreateEmployee(CreateEmployeeDto employeeDto)
        {
            var employee = _mapper.Map<CreateEmployeeDto, Employee>(employeeDto);
            if (employeeDto.Image is not null)
            {
                string? imgName = _attachmentService.Upload(employeeDto.Image,"images");
                employee.ImageName = imgName;
            }
            _unitOfWork.EmployeeRepository.Add(employee);
            return _unitOfWork.SaveChanges();
        }

        public int UpdateEmployee(UpdatedEmployeeDto employeeDto)
        {
           _unitOfWork.EmployeeRepository.Update(_mapper.Map<UpdatedEmployeeDto, Employee>(employeeDto));
            return _unitOfWork.SaveChanges();
        }
        public bool DeleteEmployee(int id)
        {
            //Soft delete ==> update [IsDeleted True]
            var employee = _unitOfWork.EmployeeRepository.GetById(id);
            if (employee is null) return false;
            else
            {
                employee.IsDeleted = true;
                _unitOfWork.EmployeeRepository.Update(employee);
                return _unitOfWork.SaveChanges() > 0  ? true : false;
            }
        }




    }
}
