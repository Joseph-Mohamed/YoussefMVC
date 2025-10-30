using Demo.BusinessLogic.DTOS.DepartmentDTO;
using Demo.BusinessLogic.DTOS.EmployeeDTOS;
using Demo.BusinessLogic.Services.Classes;
using Demo.BusinessLogic.Services.Interfaces;
using Demo.DataAccess.Models.EmployeeModule;
using Demo.DataAccess.Models.Shared;
using Demo.Presentation.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace Demo.Presentation.Controllers
{
    public class EmployeeController(IEmployeeService _employeeService, IWebHostEnvironment _env,
        ILogger<EmployeeController> _logger) : Controller
    {
        #region Index
        //Master action
        //BaseUrl/Employee/Index ==> Send data Controller to View
        [HttpGet]
        public IActionResult Index(string? EmployeeSearchName)
        {
            var employees = _employeeService.GetAllEmployees(EmployeeSearchName);
            return View(employees);
        }
        #endregion


        #region Create
        [HttpGet]
        public IActionResult Create() //CLR Action Injection
        {
            
            return View();

        }

        [HttpPost]//Submit Form
        public IActionResult Create(EmployeeViewModel employeeViewModel)
        {
            if (ModelState.IsValid)//Server side validation
            {
                //Department ==> ManagerId [Employees 1-5]
                //Attribute ManagerId ==> [range(1-100)]
                //ManagerId >= 6
                try
                {
                    int result = _employeeService.CreateEmployee(new CreateEmployeeDto()
                    {
                        Name = employeeViewModel.Name,
                        Age = employeeViewModel.Age,
                        Address = employeeViewModel.Address,
                        IsActive = employeeViewModel.IsActive,
                        DepartmentId = employeeViewModel.DepartmentId,
                        Salary = employeeViewModel.Salary,
                        Email = employeeViewModel.Email,
                        EmployeeType = employeeViewModel.EmployeeType,
                        Gender = employeeViewModel.Gender,
                        PhoneNumber = employeeViewModel.PhoneNumber,
                        HiringDate = employeeViewModel.HiringDate,
                        Image = employeeViewModel.Image
                    });
                    if (result > 0)
                        return RedirectToAction(nameof(Index));

                    else
                        ModelState.AddModelError(String.Empty, "Employee can not be created");
                }
                catch (Exception ex)
                {
                    //Development ==> action , Log error in console , View
                    if (_env.IsDevelopment())
                    {
                        _logger.LogError($"Employee can not be created because : {ex.Message} ");

                    }
                    else
                    {
                        _logger.LogError($"Employee can not be created because : {ex} ");

                        return View("ErrorView", ex);

                    }
                    //Production ==> action , Log error in file , db , Return View (error)                }
                }
            }

            return View(employeeViewModel);
        }
        #endregion



        #region Details
        [HttpGet]

        public IActionResult Details(int? id)
        {
            if (!id.HasValue) return BadRequest();
            var employee = _employeeService.GetEmployeeById(id.Value);
            return (employee is null) ? NotFound() : View(employee);
        }

        #endregion


        #region Edit
        [HttpGet]
        public IActionResult Edit(int? id)
        {
            if (!id.HasValue) return BadRequest();
            var employee = _employeeService.GetEmployeeById(id.Value);
            if (employee is null) return NotFound();
            var employeeViewModel = new EmployeeViewModel()//DepartmentId
            {
                Id = employee.Id,
                Name = employee.Name,
                Age = employee.Age,
                Address = employee.Address,
                IsActive = employee.IsActive,
                Email = employee.Email,
                Salary = employee.Salary,
                PhoneNumber = employee.PhoneNumber,
                HiringDate = employee.HiringDate,
                Gender = Enum.Parse<Gender>(employee.Gender),
                EmployeeType = Enum.Parse<EmployeeType>(employee.EmployeeType),
                DepartmentId = employee.DepartmentId
            };
            return View(employeeViewModel);

        }

        [HttpPost]
        public IActionResult Edit([FromRoute] int? id, EmployeeViewModel employeeViewModel)
        {
            if (!id.HasValue || id != employeeViewModel.Id) return BadRequest();
            if (!ModelState.IsValid) return View(employeeViewModel);
            try
            {
                int result = _employeeService.UpdateEmployee(new UpdatedEmployeeDto(){
                    Address = employeeViewModel.Address,
                    Age = employeeViewModel.Age,
                    IsActive = employeeViewModel.IsActive,
                    Gender = employeeViewModel.Gender,
                    EmployeeType = employeeViewModel.EmployeeType,
                    Email = employeeViewModel.Email,
                   
                    Name = employeeViewModel.Name,
                    HiringDate = employeeViewModel.HiringDate,
                    Salary = employeeViewModel.Salary,
                    DepartmentId = employeeViewModel.DepartmentId,
                    PhoneNumber = employeeViewModel.PhoneNumber,
                    Id = id.Value
                });
                if (result > 0)
                    return RedirectToAction(nameof(Index));
                else
                    ModelState.AddModelError(String.Empty, "Employee can not be updated");
                return View(employeeViewModel);

            }
            catch (Exception ex)
            {
                if (_env.IsDevelopment())
                {
                    _logger.LogError($"Employee can not be updated because : {ex.Message} ");
                    return View(employeeViewModel);
                }
                else
                {
                    _logger.LogError($"Employee can not be updated because : {ex} ");
                    return View("ErrorView", ex);
                }
            }

        }

        #endregion



        #region Delete
        [HttpPost]
        public IActionResult Delete(int id)
        {
            if (id == 0) return BadRequest();//400
            try
            {
                bool isDeleted = _employeeService.DeleteEmployee(id);
                if (isDeleted)
                {
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    ModelState.AddModelError(String.Empty, "Employee can not be deleted");
                }
            }
            catch (Exception ex)
            {
                if (_env.IsDevelopment())
                {
                    _logger.LogError($"Employee can not be deleted because : {ex.Message} ");
                    ModelState.AddModelError(String.Empty, "Employee can not be Created");
                }
                else
                {
                    //File , Db
                    _logger.LogError($"Employee can not be deleted because : {ex} ");
                    //return View(departmentVM);
                    return View("ErrorView", ex);
                }
            }
            return RedirectToAction(nameof(Delete), new {id});
        }
        #endregion
    }
}