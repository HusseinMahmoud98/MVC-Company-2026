using BusinessLogic.Services.EmailSender;
using DataAccess.Models.IdentityModel;
using DataAccess.Models.Shared.Classes;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.General;
using NuGet.Protocol.Plugins;
using Presentation.ViewModels.AuthViewModel;
using System.Threading.Tasks;

namespace Presentation.Controllers
{
    public class AuthController(UserManager<AppUser> _userManager, SignInManager<AppUser> _signInManager, IEmailSender _emailSender)
        : Controller
    {
        #region Register
        [HttpGet]
        public IActionResult Register() =>  View();

        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel registerViewModel)
        {
            if (!ModelState.IsValid) return View(registerViewModel);

            var appUser = new AppUser()
            {
                FirstName = registerViewModel.FirstName,
                LastName = registerViewModel.LastName,
                UserName = registerViewModel.UserName,
                Email = registerViewModel.Email,
            };

            var Result = await _userManager.CreateAsync(appUser, registerViewModel.Password);

            if (Result.Succeeded)
                return RedirectToAction("Login");

            else
            {
                foreach (var error in Result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }

                return View(registerViewModel);
            }
        }
        #endregion

        #region LogIn
        [HttpGet]
        public IActionResult Login() => View();

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel loginViewModel)
        {
            if (!ModelState.IsValid) return View(loginViewModel);

            //1] Find user by email
            var user = await _userManager.FindByEmailAsync(loginViewModel.Email);

            //2] If user is found [not null] => Check password
            if (user is not null)
            {
                //3] If password is correct => SignIn
                var confirmPassword = await _userManager.CheckPasswordAsync(user, loginViewModel.Password);
                if (confirmPassword)
                {
                    var signInResult = await _signInManager.PasswordSignInAsync(user, loginViewModel.Password, loginViewModel.RememberMe, false);

                    //4] Check if account is not allowed or locked
                    if (signInResult.IsNotAllowed)
                        ModelState.AddModelError(string.Empty, $"Can't signin to the account with user name {user.UserName}");

                    if (signInResult.IsLockedOut)
                        ModelState.AddModelError(string.Empty, $"Can't signin, account with user name {user.UserName} is locked");

                    //5] If password is correct and account is not locked and allowed => SignIn
                    if (signInResult.Succeeded)
                        return RedirectToAction(nameof(HomeController.Index), "Home");
                }
            }


            ModelState.AddModelError(string.Empty, "Invalid login!");
            return View(loginViewModel);

          

        }
        #endregion

        #region LogOut
        [HttpGet]
        public async Task<IActionResult> LogOut()
        {
            await _signInManager.SignOutAsync();
            return View(nameof(Login));
        }
        #endregion

        #region ForgetPassword
        [HttpGet]
        public IActionResult ForgetPassword() => View(); //return form with one input field [Email]

        [HttpPost]
        public async Task<IActionResult> SendResetPasswordUrl(ForgetPasswordViewModel forgetPasswordViewModel)
        {
            //Check if the Model is valid
            if (!ModelState.IsValid) return View(forgetPasswordViewModel);

            //Check if the user with the emai in forgetPasswordViewModel exists
            var user = await _userManager.FindByEmailAsync(forgetPasswordViewModel.Email);

            if (user is not null)
            {
                //Create email to send the reset password link
                //Email => To, Subject, Body [Contrains the Url]
                //Url => BaseUrl/Auth/ResetPassword?Email=hussein.mahmoud.fouad98@gmail.com&Token=gskr8ty5egksd3bfk3fw
                var token = await _userManager.GeneratePasswordResetTokenAsync(user);

                var url = Url.Action("ResetPassword", "Auth", new { email = forgetPasswordViewModel.Email , token }, Request.Scheme);
                Email email = new Email()
                {
                    To = forgetPasswordViewModel.Email,
                    Subject = "Reset Password",
                    Body = url //URL ==> Reset Password Form => [New Password, Confrim Password]
                };

                //Send Email
                await _emailSender.SendEmailAsync(email);

                return RedirectToAction("CheckYourInbox");
            }

            else
            {
                ModelState.AddModelError(string.Empty, "Invalid Operation, Please try again!");
                return View(forgetPasswordViewModel);
            }
        }
        [HttpGet]
        public IActionResult CheckYourInbox() => View();

        #endregion

        #region ResetPassword
        [HttpGet]
        public IActionResult ResetPassword(string email, string token)
        {
            //pass email & token
            TempData["email"] = email;
            TempData["token"] = token;

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ResetPassword(ResetPasswordViewModel resetPasswordViewModel)
        {
            if (ModelState.IsValid)
            {
                var email = TempData["email"] as string;
                var token = TempData["token"] as string;
                var user = await _userManager.FindByEmailAsync(email);

                if (user is not null)
                {
                    var identityResult = await _userManager.ResetPasswordAsync(user, token, resetPasswordViewModel.NewPassword);
                    if (identityResult.Succeeded) return RedirectToAction(nameof(Login));
                }
            }

            ModelState.AddModelError(string.Empty, "Invalid Operation, Please try again");
            return View(resetPasswordViewModel);
        }

        #endregion
    }
}
