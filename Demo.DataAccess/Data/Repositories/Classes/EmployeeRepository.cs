using Demo.DataAccess.Data.Contexts;
using Demo.DataAccess.Data.Repositories.Interfaces;
using Demo.DataAccess.Models.DepartmentModule;
using Demo.DataAccess.Models.EmployeeModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.DataAccess.Data.Repositories.Classes
{
    public class EmployeeRepository(ApplicationDbContext _dbContext) : GenericsRepository<Employee>(_dbContext) ,IEmployeeRepository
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
        //public Employee? GetById(int id)
        //{
        //    //using ApplicationDbContext dbContext = new ApplicationDbContext ();
        //    var employee = _dbContext.Employees.Find(id);
        //    return employee;
        //}
        ////V6!

        ////Get All
        //public IEnumerable<Employee> GetAll(bool withTracking = false)
        //{
        //    if (withTracking)
        //        return _dbContext.Employees.ToList();
        //    else
        //        return _dbContext.Employees.AsNoTracking().ToList();
        //}


        ////Add
        //public int Add(Employee employee)
        //{
        //    _dbContext.Employees.Add(employee);//Add locally

        //    return _dbContext.SaveChanges();

        //}
        ////Update
        //public int Update(Employee employee)
        //{

        //    _dbContext.Employees.Update(employee);
        //    return _dbContext.SaveChanges();// num of rows affected
        //}
        ////Remove
        //public int Remove(Employee employee)
        //{
        //    _dbContext.Employees.Remove(employee);
        //    return _dbContext.SaveChanges();
        //}



    }
    }

