using Demo.BusinessLogic.DTOS;
using Demo.BusinessLogic.DTOS.DepartmentDTO;
using Demo.BusinessLogic.Services.Classes;
using Demo.BusinessLogic.Services.Interfaces;
using Demo.Presentation.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Linq.Expressions;

namespace Demo.Presentation.Controllers
{
    //V7!
    [Authorize] //Anyone is authenticated is authorized
    public class DepartmentController(IDepartmentService _departmentService,
        IWebHostEnvironment _env,
        ILogger<DepartmentController> _logger
        ) : Controller
    {
        //private readonly IDepartmentService _departmentService = departmentService;

        //BaseUrl / Department / Index
        #region Index
        //ViewData , ViewBag ==> View Storage ==> Deal wth the same storage
        //Extra info [Extra data]
        //1) Send Controller ==> View
        //2) Send View ==> Partial View
        //3) Send View ==> Layout
        //ViewData [Safe] [.NET 3.5]
        //ViewBag [Unsafe] [.NET 4.0] ==> Dynamic
        [HttpGet]
        public IActionResult Index()
        {
            //ViewData["Message"] = "Hello from view data";
            //ViewBag.Message01 = "Hello from view bag";
            ViewData["Message"] = new DepartmentDto() { Name="Test" };
            ViewBag.Message = new DepartmentDto() { Name="Test" };
            var departments = _departmentService.GetAllDepartments();
            return View(departments);
        }
        #endregion


        #region Create
        //Return view [Form]
        [HttpGet]
        public IActionResult Create()
        {
            return View();//Same name as action [Create]
        }

        [HttpPost]//Submit Form
        //[ValidateAntiForgeryToken] //Attribute ==> Action Filter
        public IActionResult Create(DepartmentViewModel departmentViewModel)
        {
            if (ModelState.IsValid)//Server side validation
            {
                //Department ==> ManagerId [Employees 1-5]
                //Attribute ManagerId ==> [range(1-100)]
                //ManagerId >= 6
                try
                {
                    int result = _departmentService.AddDepartment(new CreateDepartmentDto()
                    {
                        Name = departmentViewModel.Name,
                        Code = departmentViewModel.Code,
                        Description = departmentViewModel.Description,
                        DateOfCreation = departmentViewModel.CreatedOn
                    });
                    string message;
                    if (result > 0)
                    
                        //return View("Index", _departmentService.GetAllDepartments());
                        message = "Department created successfully";
                    else
                        message = "Department can not be created";
                   TempData["Message"] = message;
                        //ModelState.AddModelError(String.Empty, "Department can not be created");
                        //return View(departmentDto);
                    
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    //Development ==> action , Log error in console , View
                    if (_env.IsDevelopment())
                    {
                        _logger.LogError($"Department can not be created because : {ex.Message} ");
                        //return View(departmentDto);
                    }
                    else
                    {
                        _logger.LogError($"Department can not be created because : {ex} ");
                        //return View(departmentDto);
                        return View("ErrorView",ex);

                    }
                    //Production ==> action , Log error in file , db , Return View (error)                }
                }
            }

            return View(departmentViewModel);
        }
        #endregion


        #region Details
        [HttpGet]
        public IActionResult Details (int? id)
        {
            if (!id.HasValue) return BadRequest(); //400
            var department = _departmentService.GetDepartmentById(id.Value);
            if(department is null) return NotFound();//404
            return View(department);
        }
        #endregion

        #region Edit
        [HttpGet]
        public IActionResult Edit(int? id)
        { 
        if(!id.HasValue) return BadRequest();//400
            var department = _departmentService.GetDepartmentById(id.Value);
            if(department is null) return NotFound();//404
            var departmentVM = new DepartmentViewModel()
            {
           
                Code = department.Code,
                Description = department.Description,
                Name = department.Name,
                CreatedOn = department.CreatedOn.HasValue? department.CreatedOn.Value : default //1/1/0001

            };
            return View(departmentVM);
            //return View(department);
        
        }

        [HttpPost]
        public IActionResult Edit([FromRoute] int? id  ,DepartmentViewModel departmentVM)
        {
            if (!ModelState.IsValid) return View(departmentVM);
            try
            {
                if (!id.HasValue) return BadRequest();//400                                         
                var updatedDepartmentDto = new UpdateDepartmentDto()
                {
                    Id = id.Value,
                    Code = departmentVM.Code,
                    Description = departmentVM.Description,
                    Name = departmentVM.Name,
                    DateOfCreation = departmentVM.CreatedOn
                };
                int result = _departmentService.UpdateDepartment(updatedDepartmentDto);
                if (result > 0)
                {
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    ModelState.AddModelError(String.Empty, "Department can not be updated");
                  
                }
            }
            catch (Exception ex)
            {
                if (_env.IsDevelopment())
                {
                    _logger.LogError($"Department can not be updated because : {ex.Message} ");
                    
                }
                else
                {
                    _logger.LogError($"Department can not be updated because : {ex} ");
                    //return View(departmentVM);
                    return View("ErrorView",ex);
                }
            }
            return View(departmentVM);
        }
        #endregion

        #region Delete
        //Get ==> render the view 
        //[HttpGet]
        //public IActionResult Delete(int? id)
        //{
        //    if (!id.HasValue) return BadRequest();//400
        //    var department = _departmentService.GetDepartmentById(id.Value);
        //    if (department is null) return NotFound();//404
        //    return View(department);
        //}

        //Post ==> delete the record
        [HttpPost]
        public IActionResult Delete(int id) //500
        {
            if (id == 0) return BadRequest();//400
            try
            {
                bool isDeleted = _departmentService.DeleteDepartment(id);
                if (isDeleted)
                {
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    ModelState.AddModelError(String.Empty, "Department can not be deleted");
                    


                }
            }
            catch (Exception ex)
            {
                if (_env.IsDevelopment())
                {
                    _logger.LogError($"Department can not be deleted because : {ex.Message} ");
                    ModelState.AddModelError(String.Empty, "Department can not be Created");

                }
                else
                {
                    //File , Db
                    _logger.LogError($"Department can not be deleted because : {ex} ");
                    //return View(departmentVM);
                    return View("ErrorView",ex);
                }
                
               
            }
            return RedirectToAction(nameof(Delete), new { id });


        }

        #endregion

    }
}
