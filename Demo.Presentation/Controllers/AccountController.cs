using Demo.BusinessLogic.Services.EmailSender;
using Demo.DataAccess.Models.IdentityModule;
using Demo.DataAccess.Models.Shared;
using Demo.Presentation.ViewModels.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Demo.Presentation.Controllers
{
    //[AllowAnonymous]
    //Account Controller  inherit from Controller ==> Account Controller is a controller [Inheritance]
    //Account Controller  contain/have  UserManager and SignInManager ==> Association(Aggregation or Composition)
    public class AccountController(UserManager<ApplicationUser> _userManager,
        SignInManager<ApplicationUser> _signInManager, 
        IEmailSender _emailSender) : Controller
    {
        //Register , SignIn, SignOut
        #region Register
        [HttpGet]
        public IActionResult Register() => View();

        [HttpPost]
        public IActionResult Register(RegisterViewModel registerViewModel)
        {

            if (!ModelState.IsValid) return View(registerViewModel);
            var user = new ApplicationUser
            {
               Email = registerViewModel.Email,
                UserName = registerViewModel.Username,
                FirstName = registerViewModel.FirstName,
                LastName = registerViewModel.LastName
            };
            var result =  _userManager.CreateAsync(user, registerViewModel.Password).Result;
            if (result.Succeeded)
            {
                return RedirectToAction("Login");
            }
            else
            {
                foreach (var item in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, item.Description);
                }
            }
            return View(registerViewModel);


        }
        #endregion

        #region Login
        //Get ==> return form
        [HttpGet]
        public IActionResult Login() => View();
        //Post ==> submit form
        [HttpPost]
        public IActionResult Login(LoginViewModel loginViewModel)
        {
            if (!ModelState.IsValid) return View(loginViewModel);
            //1- find user by email
            //2- if user is not null
            //3- check pasword true or false
            //4- sign in
            //5- check if account is not allowed or locked
            var user = _userManager.FindByEmailAsync(loginViewModel.Email).Result;
            if (user is not null)
            {
                var flag = _userManager.CheckPasswordAsync(user, loginViewModel.Password).Result;
                if (flag)
                {
                    //user with email exist and password is correct
                 var result = _signInManager.PasswordSignInAsync(user, loginViewModel.Password, loginViewModel.RememberMe, false).Result;
                    if (result.IsNotAllowed)
                        ModelState.AddModelError("", "Your account is not allowed");
                    if (result.IsLockedOut)
                        ModelState.AddModelError("", "Your account is locked");
                    if (result.Succeeded)
                        return RedirectToAction(nameof(HomeController.Index),"Home");
                }
               
            }
            ModelState.AddModelError("", "Invalid Login");
            return View(loginViewModel);
        }
        #endregion

        #region SignOut
        [HttpGet]
        public new IActionResult SignOut()
        {
            _signInManager.SignOutAsync().GetAwaiter().GetResult();
            return RedirectToAction(nameof(Login));
        }

        #endregion


        #region ForgotPassword
        [HttpGet]
        public IActionResult ForgotPassword() => View();//Return form with one input field (email)

        [HttpPost]
        public IActionResult SendResetPasswordUrl (ForgotPasswordViewModel forgotPasswordViewModel)
        {
            //ForgotPassword ==> Hamada@gmail.com  [user not exist]
            if (ModelState.IsValid)
            {
                 var user = _userManager.FindByEmailAsync(forgotPasswordViewModel.Email).Result;
                if (user is not null)
                {
                    //Email ==> To , Subject , Body
                    //Account/ResetPassword?Email= Mariam@gmail.com & Token=234fsdf-sdfsd-fsdfsdf-sdfsdf
                    var token = _userManager.GeneratePasswordResetTokenAsync(user).Result;
                    var url = Url.Action("ResetPassword", "Account", new { Email = forgotPasswordViewModel.Email, token = token }, Request.Scheme);
                    var email = new Email()
                    {
                        To = forgotPasswordViewModel.Email,
                        Subject = "Reset Your Password",
                        //BaseUrl/Account/ResetPassword?Email= Mariam@gmail.com
                        Body = url //==> Reset Password [Form] [New Password, ConfirmNewPassword]

                    };
                    //Send Email [shared]
                    _emailSender.SendEmail(email);
                    return RedirectToAction("CheckYourInbox");
                    //UserDefined Datatype ==> to string , Subject string , Body string
                }
                else
                {
                    ModelState.AddModelError("", "Invalid Operation Please Try Again");
                }

            }
            return View(forgotPasswordViewModel);//Form(email)
        }

        [HttpGet]
        public IActionResult CheckYourInbox() => View();
        #endregion


        #region ResetPassword
        [HttpGet]
        public IActionResult ResetPassword(string email, string token)
        {
            //Pass email, token
            TempData["email"] = email;
            TempData["token"] = token;
            return View();
            
        }
        [HttpPost]
        public IActionResult ResetPassword(ResetPasswordViewModel resetPasswordViewModel)
        {
            
            if (ModelState.IsValid)
            {
                var email = TempData["email"] as string;
                var token = TempData["token"] as string;
                var user = _userManager.FindByEmailAsync(email).Result;
                if (user is not null)
                {
                    var result = _userManager.ResetPasswordAsync(user, token, resetPasswordViewModel.NewPassword).Result;
                    if (result.Succeeded)
                        return RedirectToAction(nameof(Login));     
                }

            }
            ModelState.AddModelError("", "Invalid Operation , Please Try Again");
            return View(resetPasswordViewModel);

        }
        #endregion

    }
}
