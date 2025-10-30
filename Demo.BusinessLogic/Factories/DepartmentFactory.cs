using Demo.BusinessLogic.DTOS.DepartmentDTO;
using Demo.DataAccess.Models.DepartmentModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.BusinessLogic.Factories
{
    //V7!
    internal static class DepartmentFactory
    {
        //Extension method 
        public static DepartmentDto ToDepartmentDto (this Department d)
        {
            // Mapping ==> Department to DepartmentDto by using extension
            return new DepartmentDto()
            {
                DeptId = d.Id,
                Code = d.Code,
                Name = d.Name,
                Description = d.Description,
                DateOfCreation = d.CreatedOn.HasValue ? DateOnly.FromDateTime(d.CreatedOn.Value) : default
                // 01/01/0001 ==> default value of date only
            };
        }

        public static DepartmentDetailsDto ToDepartmentDetailsDto (this Department department)
        {
            return new DepartmentDetailsDto()
            {
                Id = department.Id,
                Code = department.Code,
                Description = department.Description,
                Name = department.Name,
                CreatedBy = department.CreatedBy,
                IsDeleted = department.IsDeleted,
                ModifiedBy = department.ModifiedBy,
                CreatedOn = department.CreatedOn.HasValue ? DateOnly.FromDateTime(department.CreatedOn.Value) : default,
                ModifiedOn = department.ModifiedOn.HasValue ? DateOnly.FromDateTime(department.ModifiedOn.Value) : default,

            };
        }

        public static Department ToEntity(this CreateDepartmentDto departmentDto)
        {
            //Mapping ==> CreateDepartmentDto to Department
            return new Department()
            {
                Description = departmentDto.Description,
                Name = departmentDto.Name,
                Code = departmentDto.Code,
                //DateOnly ==> DateTime
                CreatedOn = departmentDto.DateOfCreation.ToDateTime(new TimeOnly()),

            };
        }

        public static Department ToEntity(this UpdateDepartmentDto departmentDto)
        {
            //Mapping ==> UpdateDepartmentDto to Department
            return new Department()
            {
                Id = departmentDto.Id,
                Description = departmentDto.Description,
                Name = departmentDto.Name,
                Code = departmentDto.Code,
                //DateOnly ==> DateTime
                CreatedOn = departmentDto.DateOfCreation.ToDateTime(new TimeOnly()),

            };
        }
    }
}
