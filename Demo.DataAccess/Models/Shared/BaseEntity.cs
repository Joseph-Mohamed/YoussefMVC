using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.DataAccess.Models.Shared
{
    //V4!
    public class BaseEntity //Include the common properties [Parent]
    {
        public int Id { get; set; }

        public int CreatedBy { get; set; } //User Id

        public DateTime? CreatedOn { get; set; } //The date time of creating the record 

        public int  ModifiedBy { get; set; }  //User Id
                                             
        public DateTime? ModifiedOn { get;set; } //The date time of modifing the record 

        public bool IsDeleted { get; set; } //Soft delete 

    }
}
