using Demo.DataAccess.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.BusinessLogic.DTOS.DepartmentDTO
{
    //V7!
    public class DepartmentDetailsDto
    {
        public int Id { get; set; }

        public int CreatedBy { get; set; } //User Id

        public DateOnly? CreatedOn { get; set; } //The date time of creating the record 

        public int ModifiedBy { get; set; }  //User Id

        public DateOnly? ModifiedOn { get; set; } //The date time of modifing the record 

        public bool IsDeleted { get; set; } //Soft delete 
        public string Name { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
        public string? Description { get; set; }

       //Constructor Mapping
        //public DepartmentDetailsDto(Department department) {
        //        Id = department.Id;
        //       Code = department.Code;
        //    Description = department.Description;
        //    Name = department.Name;
        //    CreatedBy = department.CreatedBy;
        //    IsDeleted = department.IsDeleted;
        //    ModifiedBy = department.ModifiedBy;
        //    CreatedOn = department.CreatedOn.HasValue ? DateOnly.FromDateTime(department.CreatedOn.Value) : default;
        //    ModifiedOn = department.ModifiedOn.HasValue ? DateOnly.FromDateTime(department.ModifiedOn.Value) : default;
        
        //}
    }
}
