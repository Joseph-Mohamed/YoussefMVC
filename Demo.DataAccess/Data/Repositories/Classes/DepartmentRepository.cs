using Demo.DataAccess.Data.Contexts;
using Demo.DataAccess.Data.Repositories.Interfaces;
using Demo.DataAccess.Models.DepartmentModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.DataAccess.Data.Repositories.Classes
{
    // Controller [PresentationLayer] ==> Service [BLL] ==> Repository [DAL] ==> DbContext [DAL] ==> Database 
    //V5!
    //C#12 .NET8 Feature Primary Constructor
    public class DepartmentRepository(ApplicationDbContext _dbContext) : GenericsRepository<Department>(_dbContext)  , IDepartmentRepository
    {


        //ApplicationDbContext dbContext = new ApplicationDbContext();
        //violate Single Responsibilty
        //violate Dependency Inversion
        //public DepartmentRepository()
        //{
        //    dbContext= new ApplicationDbContext();
        //}
        //Steps to use Dependency injection 
        //private readonly ApplicationDbContext _dbContext = dbContext; //Inside scope
        //5 CRUD Operations

        ////Get By Id
        //public Department? GetById(int id)
        //{
        //    //using ApplicationDbContext dbContext = new ApplicationDbContext ();
        //    var department = _dbContext.Departments.Find(id);
        //    return department;
        //}
        ////V6!

        ////Get All
        //public IEnumerable<Department> GetAll(bool withTracking = false)
        //{
        //    if (withTracking)
        //        return _dbContext.Departments.ToList();
        //    else
        //        return _dbContext.Departments.AsNoTracking().ToList();
        //}


        ////Add
        //public int Add(Department department)
        //{
        //    _dbContext.Departments.Add(department);//Add locally
        //    // _dbContext.Add(department);
        //    //_dbContext.Set<Department>().Add(department);
        //    return _dbContext.SaveChanges();

        //}
        //Update
        //public int Update(Department department)
        //{

        //    _dbContext.Departments.Update(department);
        //    return _dbContext.SaveChanges();// num of rows affected
        //}
        ////Remove
        //public int Remove(Department department)
        //{
        //    _dbContext.Departments.Remove(department);
        //    return _dbContext.SaveChanges();
        //}
    }
}
