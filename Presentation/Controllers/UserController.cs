using DataAccess.Models.IdentityModel;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.Blazor;
using Presentation.ViewModels.UsersViewModel;
using System.Data;
using System.Threading.Tasks;

namespace Presentation.Controllers
{
    public class UserController(UserManager<AppUser> _userManager, IWebHostEnvironment _environment) : Controller
    {
        #region Index
        [HttpGet]
        public async Task<IActionResult> Index(string SearchValue)
        {
            var usersQuery = _userManager.Users.AsQueryable();
            var usersViewModelList = new List<UserViewModel>();


            if (!string.IsNullOrEmpty(SearchValue))
            {
                usersQuery = usersQuery.Where(U => U.Email.ToLower().Contains(SearchValue.ToLower()));
            }

            var usersList = await usersQuery.ToListAsync();

            foreach (var user in usersList)
            {
                var roles = await _userManager.GetRolesAsync(user);

                usersViewModelList.Add(new UserViewModel
                {
                    Id = user.Id,
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    Email = user.Email,
                    PhoneNumber = user.PhoneNumber,
                    Roles = roles
                });
            }






            //var usersViewModel = new UsersViewModel()
            //{
            //    Id = User.Id,
            //    Fname = User.FirstName,
            //    Lname = User.LastName,
            //    Email = User.Email,
            //    PhoneNumber = User.PhoneNumber,
            //    Roles = _userManager.GetRolesAsync(User).Result
            //};

            //return View(new List<UsersViewModel> { usersViewModel });


            return View(usersViewModelList);

        }

        #endregion

        #region Details
        [HttpGet]
        public async Task<IActionResult> Details(string id)
        {
            if (id is null) return BadRequest();

            var user = await _userManager.FindByIdAsync(id);

            if (user is null) return NotFound();

            var roles = await _userManager.GetRolesAsync(user);

            var userViewModel = new UserViewModel()
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                Roles = roles
            };

            return View(userViewModel);
        }
        #endregion

        #region Edit
        [HttpGet]
        public async Task<IActionResult> Edit(string id)
        {
            if (id is null) return BadRequest();

            var user = await _userManager.FindByIdAsync(id);

            if (user is null) return NotFound();

            var roles = await _userManager.GetRolesAsync(user);

            var userViewModel = new UserViewModel()
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                //Roles = roles
            };

            return View(userViewModel);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(UserViewModel userViewModel, string id)
        {
            if (!ModelState.IsValid) return View(userViewModel);
            if (userViewModel.Id != id) return BadRequest();

            try
            {
                var user = await _userManager.FindByIdAsync(id);
                if (user is null) return NotFound();

                //Update user's data
                user.FirstName = userViewModel.FirstName;
                user.LastName = userViewModel.LastName;
                user.Email = userViewModel.Email;
                user.PhoneNumber = userViewModel.PhoneNumber;
                var identityResult = await _userManager.UpdateAsync(user);

                if (identityResult.Succeeded)
                    return RedirectToAction(nameof(Index));

            }
            catch (Exception ex)
            {
                var message = _environment.IsDevelopment() ? ex.Message : "Sorry, user can't be updated!";
                ModelState.AddModelError("", message);
            }

            return View(userViewModel);
        }
        #endregion

        #region Delete
        public async Task<IActionResult> Delete(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if(user is null) return NotFound();
            string message ;

            try 
            {
                var identityResult = await _userManager.DeleteAsync(user);

                if (identityResult.Succeeded)
                    return RedirectToAction(nameof(Index));

                else
                    message = "User can't be deleted";
            }
            catch(Exception ex)
            {
                message = _environment.IsDevelopment() ? ex.Message : "Can't delete the user";
            }

            ModelState.AddModelError(string.Empty, message);
            return RedirectToAction(nameof(Index));
        }
        #endregion
    }
}
