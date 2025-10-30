using Demo.DataAccess.Models.IdentityModule;
using Demo.Presentation.ViewModels.Roles;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Data;

namespace Demo.Presentation.Controllers
{
    [Authorize(Roles ="Admin")]
    public class RoleController(RoleManager<IdentityRole> _roleManager, IWebHostEnvironment _env, UserManager<ApplicationUser> _userManager) : Controller
    {
        #region Index
        //1- Registration ==> UserManager
        //2- Signin ==> SignInManager
        //3- Role ==> RoleManager
        //GetAllRoles ==> IdentityRole ==> Mapping RoleViewModel
        public IActionResult Index(string searchValue)
        {
           var rolesQuery = _roleManager.Roles.AsQueryable();
              if (!string.IsNullOrEmpty(searchValue))
                rolesQuery = rolesQuery.Where(r => r.Name.ToLower().Contains(searchValue.ToLower()));
            var roles = rolesQuery.Select(r => new RoleViewModel()
            {
                Id = r.Id,
                Name = r.Name
            }).ToList();
            return View(roles);
        }
        #endregion

        #region Details
        [HttpGet]
        public IActionResult Details(string? id)
        {
            if (id == null) return BadRequest();
            var role = _roleManager.FindByIdAsync(id).Result;
            if (role == null) return NotFound();
            return View(new RoleViewModel()
            {
                Id = role.Id,
                Name = role.Name,
            });

        }

        #endregion

        #region Edit
        [HttpGet]
        public IActionResult Edit(string? id)
        {
            if (id == null) return BadRequest();
            var role = _roleManager.FindByIdAsync(id).Result;
            if (role == null) return NotFound();
            return View(new RoleViewModel()
            {
                Id = role.Id,
                Name = role.Name,
                Users = _userManager.Users.Select(u => new UserRoleViewModel()
                {
                    UserId = u.Id,
                    UserName = u.UserName!,
                    IsSelected = _userManager.IsInRoleAsync(u, role.Name!).Result
                }).ToList()
            });
        }

        [HttpPost]
        public IActionResult Edit(string id , RoleViewModel roleViewModel)
        {
            if(!ModelState.IsValid) return View(roleViewModel);
            if (id != roleViewModel.Id) return BadRequest();
            string message = "";
            try
            {
                var role = _roleManager.FindByIdAsync(id).Result;
                if (role == null) return BadRequest();
                role.Name = roleViewModel.Name;
                var result = _roleManager.UpdateAsync(role).Result;
                foreach (var userRole in roleViewModel.Users)
                {
                    var user = _userManager.FindByIdAsync(userRole.UserId).Result;
                    if (user != null)
                    {
                        if (userRole.IsSelected && !(_userManager.IsInRoleAsync(user, role.Name).Result))
                        {
                            _userManager.AddToRoleAsync(user, role.Name).GetAwaiter().GetResult();
                        }
                        else if (!userRole.IsSelected && _userManager.IsInRoleAsync(user, role.Name).Result)//CheckBox empty
                        {
                            _userManager.RemoveFromRoleAsync(user, role.Name).GetAwaiter().GetResult();
                        }

                    }
                    if (result.Succeeded)
                        return RedirectToAction("Index");
                    else
                        message = "Role can't be updated";


                }
            }
            catch (Exception ex)
            {
                message = _env.IsDevelopment() ? ex.Message : "Role can't be updated, Error Happen";
            }
            return View(roleViewModel);

        }
        #endregion


        #region Delete
        [HttpPost]
        public IActionResult Delete(string id)
        {
            var role = _roleManager.FindByIdAsync(id).Result;
            if (role is null) return NotFound();
            string message = "";
            try
            {
                var result = _roleManager.DeleteAsync(role).Result;
                if (result.Succeeded)
                    return RedirectToAction(nameof(Index));
                else
                    message = "The Role can not be deleted";
            }
            catch (Exception ex)
            {
                message = _env.IsDevelopment() ? ex.Message : "An error Happen When Delete the Role";
            }
            ModelState.AddModelError("", message);
            return RedirectToAction(nameof(Index));
        }
        #endregion

        #region Create
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(RoleViewModel roleViewModel)
        {
            
            if (ModelState.IsValid)
            {
              var result =  _roleManager.CreateAsync(new IdentityRole(){ Name = roleViewModel.Name}).Result;
                if (result.Succeeded)
                    return RedirectToAction(nameof(Index));
               
            }
            ModelState.AddModelError("", "Role can't be created");
            return View(roleViewModel);
        }
        #endregion
    }
}
