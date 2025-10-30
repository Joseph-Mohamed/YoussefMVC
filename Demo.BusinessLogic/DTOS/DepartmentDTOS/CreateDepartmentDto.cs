using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.BusinessLogic.DTOS.DepartmentDTO
{
    //V7!
    public class CreateDepartmentDto
    {
        [Required (ErrorMessage = "Name is required !!")]//Name is required
        public string Name { get; set; } = string.Empty;
        [Required]
      
        public string Code {  get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateOnly DateOfCreation { get; set; }
    }
}
