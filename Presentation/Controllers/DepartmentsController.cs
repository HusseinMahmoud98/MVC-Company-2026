using BusinessLogic.Dtos.DepartmentDtos;
using BusinessLogic.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.Blazor;
using Presentation.ViewModels.DepartmentsViewModel;
using System.Threading.Tasks;

namespace Presentation.Controllers
{
    [Authorize]
    public class DepartmentsController(IDepartmentService _departmentService,
        ILogger<DepartmentsController> _Logger,
        IWebHostEnvironment _environment) : Controller
    {
        //BaseUrl/Departments/Index
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var departments = await _departmentService.GetAllDepartmentsAsync();

            return View(departments);
        }

        #region Create Department
        [HttpGet]
        public IActionResult Create() => View();

        [HttpPost]
        //[ValidateAntiForgeryToken] //Action filter to prevent any or use option overload to AddControllerWithViews(); in program.cs
        public IActionResult Create(DepartmentViewModel departmentViewModel)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var createDepartmentDto = new CreateDepartmentDto()
                    {
                       Code = departmentViewModel.Code,
                       Name = departmentViewModel.Name,
                       Description = departmentViewModel.Description,
                       CreatedOn = departmentViewModel.CreatedOn
                    };

                    var Result = _departmentService.CreateDepartment(createDepartmentDto);

                    string Message;


                    if (Result > 0)
                        Message = $@"""{departmentViewModel.Name}"" Department Is Created Successfully";
                    else
                        Message = $@"""{departmentViewModel.Name}"" Department Can't Be Created";

                    TempData["Message"] = Message;


                    return RedirectToAction(nameof(Index));

                    //else
                    //{
                    //    ModelState.AddModelError(string.Empty, "Department can't be created!");
                    //}

                }
                catch (Exception ex)
                {
                    //Log Exception
                    //1. Development => Log Error In Console (By Default) And Return Same View With Error Message
                    //2. Deployement => Log Error In File | Table In Database And Return Error View
                    if (_environment.IsDevelopment())
                    {
                        //1. Development => Log Error In Console (By Default) And Return Same View With Error Message
                        ModelState.AddModelError(string.Empty, ex.Message);
                    }
                    else
                    {
                        //2. Deployement => Log Error In File | Table In Database And Return Error View
                        _Logger.LogError(ex.Message);
                        //return View(nameof(Create), createDepartmentDto); //will be changed to error view later
                    }
                }
            }

            return View(nameof(Create), departmentViewModel);
        }
        #endregion

        #region Details Of Department
        [HttpGet]
        public async Task<IActionResult> Details(int? id)
        {
            if (!id.HasValue) return BadRequest();

            var department = await _departmentService.GetDepartmentById(id.Value);

            if (department is null) return NotFound();

            return View(department);
        }
        #endregion

        #region Edit Department
        [HttpGet]
        public async Task<IActionResult> EditAsync(int? id)
        {
            if (!id.HasValue) return BadRequest();

            var departmentDetailsDto = await _departmentService.GetDepartmentById(id.Value);

            if (departmentDetailsDto is null) return NotFound();

            var departmentEditViewModel = new DepartmentViewModel()
            {
                Code = departmentDetailsDto.Code,
                Name = departmentDetailsDto.Name,
                Description = departmentDetailsDto.Description,
                CreatedOn = departmentDetailsDto.CreatedOn.HasValue? departmentDetailsDto.CreatedOn.Value : default
            };

            return View(departmentEditViewModel);

        }

        //make sure that id is from route and hidden in the form view so that no 1 can edit it
        [HttpPost]
        public IActionResult Edit([FromRoute]int id, DepartmentViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                try
                {

                    var updateDepartmentDto = new UpdateDepartmentDto()
                    {
                        Id = id,
                        Code = viewModel.Code,
                        Name = viewModel.Name,
                        Description = viewModel.Description,
                        CreatedOn = viewModel.CreatedOn
                    };

                    int Result = _departmentService.UpdateDepartment(updateDepartmentDto);

                    if (Result > 0)
                        return RedirectToAction(nameof(Index));

                    else
                    {
                        ModelState.AddModelError(string.Empty, "Department Not Updated");
                    }
                }
                catch (Exception ex)
                {
                    //Log Exception
                    //1. Development => Log Error In Console (By Default) And Return Same View With Error Message
                    //2. Deployement => Log Error In File | Table In Database And Return Error View
                    if (_environment.IsDevelopment())
                    {
                        //1. Development => Log Error In Console (By Default) And Return Same View With Error Message
                        ModelState.AddModelError(string.Empty, ex.Message);
                    }
                    else
                    {
                        //2. Deployement => Log Error In File | Table In Database And Return Error View
                        _Logger.LogError(ex.Message);
                        return View("ErrorView", ex);
                    }
                }
            }

            return View(viewModel);
        }
        #endregion

        #region Delete Department
        ////This action is not needed in the pop-up method as well as the Delete view 
        //[HttpGet]
        //public async Task<IActionResult> Delete(int? id)
        //{
        //    if (!id.HasValue) return BadRequest();

        //    var departmentDetailsDto = await _departmentService.GetDepartmentById(id.Value);

        //    if (departmentDetailsDto is null) return NotFound();

        //    return View(departmentDetailsDto);
        //}

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            if (id == 0) return BadRequest();
            try
            {
                bool IsDeleted = await _departmentService.DeleteDepartmentAsync(id);

                if (IsDeleted)
                    return RedirectToAction(nameof(Index));

                else
                {
                    ModelState.AddModelError(string.Empty, "Department Is not deleted");
                    return RedirectToAction(nameof(Delete), new { id }); 
                }
            }
            
            catch(Exception ex)
            {
                //Log Exception
                //1. Development => Log Error In Console (By Default) And Return Same View With Error Message
                //2. Deployement => Log Error In File | Table In Database And Return Error View
                if (_environment.IsDevelopment())
                {
                    //1. Development => Log Error In Console (By Default) And Return Same View With Error Message
                    ModelState.AddModelError(string.Empty, ex.Message);
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    //2. Deployement => Log Error In File | Table In Database And Return Error View
                    _Logger.LogError(ex.Message);
                    return View("ErrorView", ex);
                }
            }
        }

        #endregion
    }
}
