using Demo.DataAccess.Models.IdentityModule;
using Demo.Presentation.ViewModels.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Demo.Presentation.Controllers
{
    public class UserController(UserManager<ApplicationUser> _userManager, IWebHostEnvironment _env) : Controller
    {
        //Service --> Services [UserManager]
        //Index , Details, Edit, Delete , [Create user register]
        #region Index
        [HttpGet]
        public IActionResult Index(string searchValue)
        {
            //Service , get all users
            var usersQuery = _userManager.Users.AsQueryable();
            if (!string.IsNullOrEmpty(searchValue))
             usersQuery = usersQuery.Where(u => u.Email.ToLower().Contains(searchValue.ToLower()));
            var users = usersQuery.Select(u => new UserViewModel()
            {
                Id = u.Id,
                Email = u.Email,
                FirstName = u.FirstName,
                LastName = u.LastName
                //Roles
            }).ToList();
            foreach (var user in users)
              user.Roles = _userManager.GetRolesAsync(_userManager.FindByIdAsync(user.Id).Result).Result; 
            
            return View(users);
        }

        #endregion

        #region Details
        [HttpGet]//BaseUrl/User/Details/{id}
        public IActionResult Details(string? id)
        {
            if(id is null ) return BadRequest();
            var user = _userManager.FindByIdAsync(id).Result;
            if(user is null) return NotFound();
            //ApplicationUser --> UserViewModel
            var userVM = new UserViewModel()
            {
                Id = user.Id,
                Email = user.Email,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Roles = _userManager.GetRolesAsync(user).Result
            };
            return View(userVM);
        }

        #endregion


        #region Edit
        [HttpGet]
        public IActionResult Edit(string? id)
        {
            if (id is null) return BadRequest();//400
            var user = _userManager.FindByIdAsync(id).Result;
            if (user is null) return NotFound();//404
            return View(new UserViewModel()
            {
                Id = user.Id,
                Email = user.Email,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Roles = _userManager.GetRolesAsync(user).Result
            });
        }
        [HttpPost]
        public IActionResult Edit (UserViewModel userViewModel, string id)
        {
            if(!ModelState.IsValid) return View(userViewModel);
            if(id != userViewModel.Id) return BadRequest();
            string message = "";
            try 
            { 
            
                var user = _userManager.FindByIdAsync(id).Result;
                if (user is null) return NotFound();
                
                user.FirstName = userViewModel.FirstName;
                user.LastName = userViewModel.LastName;
                user.Email = userViewModel.Email;
                var result = _userManager.UpdateAsync(user).Result;
                if (result.Succeeded)
                    return RedirectToAction(nameof(Index));
                else
                    message = "User can not be updated";


            }
            catch(Exception ex)
            {
                message= _env.IsDevelopment() ? ex.Message : "User can't be updated because problem happen";
            }
            ModelState.AddModelError("", message);
            return View(userViewModel);
        }
        #endregion


        #region Delete
        [HttpPost]
        public IActionResult Delete (string id)
        {
            var user = _userManager.FindByIdAsync(id).Result;
            if (user is null) return NotFound();
            string message = "";
            try
            {
                var result = _userManager.DeleteAsync(user).Result;
                if (result.Succeeded)
                    return RedirectToAction(nameof(Index));
                else
                    message = "The User can not be deleted";
            }
            catch (Exception ex)
            {
                message = _env.IsDevelopment() ? ex.Message : "An error Happen When Delete the user";
            }
            ModelState.AddModelError("", message);
            return RedirectToAction(nameof(Index));
        }
        #endregion



    }
}
