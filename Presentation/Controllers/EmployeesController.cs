using BusinessLogic.Dtos.DepartmentDtos;
using BusinessLogic.Dtos.EmployeeDtos;
using BusinessLogic.Services.AttachmentService;
using BusinessLogic.Services.Classes;
using BusinessLogic.Services.Interfaces;
using DataAccess.Models.EmployeeModel;
using DataAccess.Models.Shared.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using NuGet.Packaging.Signing;
using Presentation.ViewModels.EmployeeViewModel;

namespace Presentation.Controllers
{
    [Authorize]
    public class EmployeesController(IEmployeeService _employeeService,
        ILogger<EmployeesController> _Logger,
        IWebHostEnvironment _environment
        ) : Controller
    {
        [HttpGet]
        public async Task<IActionResult> Index(string? EmployeeSearchName)
        {
           var employeesDto = await _employeeService.GetAllEmployeesAsync(EmployeeSearchName);

            return View(employeesDto);
        }

        #region Create Employee
        [HttpGet]
        //note: clr will create _departmentService instance
        public IActionResult Create()
        {
            //ViewData["Departments"] = await _departmentService.GetAllDepartmentsAsync();
            return View();
        }

        [HttpPost]
        public IActionResult Create(EmployeeViewModel employeeViewModel)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var createEmployeeDto = new CreateEmployeeDto()
                    {
                        Name = employeeViewModel.Name,
                        Email = employeeViewModel.Email,
                        Age = employeeViewModel.Age,
                        Address = employeeViewModel.Address,
                        PhoneNumber = employeeViewModel.PhoneNumber,
                        HiringDate = employeeViewModel.HiringDate,
                        IsActive = employeeViewModel.IsActive,
                        Salary = employeeViewModel.Salary,
                        Gender = employeeViewModel.Gender,
                        EmployeeType = employeeViewModel.EmployeeType,
                        DepartmentId = employeeViewModel.DepartmentId,
                        Image = employeeViewModel.Image
                    };

                    var Result = _employeeService.CreateEmployee(createEmployeeDto);

                    if (Result > 0)
                    {
                       return RedirectToAction(nameof(Index));
                    }

                    else
                    {
                        ModelState.AddModelError(string.Empty, "Employee can't be created!");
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
                    }
                }
            }

            return View(nameof(Create), employeeViewModel);
        }
        #endregion

        #region Details Of Employee
        [HttpGet]
        public async Task<IActionResult> Details(int? id)
        {
            if (!id.HasValue) return BadRequest();

            var employeeDetailsDto = await _employeeService.GetEmployeeById(id.Value);

            return (employeeDetailsDto is null) ? NotFound() : View(employeeDetailsDto);
        }

        #endregion

        #region Edit Of Employee
        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            if (!id.HasValue) return BadRequest();

            EmployeeDetailsDto? employeeDetailsDto = await _employeeService.GetEmployeeById(id.Value);

            if (employeeDetailsDto is null) return NotFound();

            var employeeViewModel = new EmployeeViewModel()
            {
                Name = employeeDetailsDto.Name,
                Salary = employeeDetailsDto.Salary,
                Address = employeeDetailsDto.Address,
                Age = employeeDetailsDto.Age,
                Email = employeeDetailsDto.Email,
                PhoneNumber = employeeDetailsDto.PhoneNumber,
                IsActive = employeeDetailsDto.IsActive,
                HiringDate = employeeDetailsDto.HiringDate,
                Gender = Enum.Parse<Gender>(employeeDetailsDto.Gender),
                EmployeeType = Enum.Parse<EmployeeType>(employeeDetailsDto.EmployeeType),
                ImageName = employeeDetailsDto.ImageName,
                DepartmentId = employeeDetailsDto.DepartmentId
            };

            return View(employeeViewModel);
        }

        [HttpPost]
        public IActionResult Edit([FromRoute] int? id, EmployeeViewModel employeeViewModel)
        {
            if (!id.HasValue) return BadRequest();
            if (!ModelState.IsValid) return View(employeeViewModel);
            try
            {
                //string? newImageName = null;

                ////check if a new image is uplaoded
                //if (employeeViewModel.Image is not null && employeeViewModel.Image.Name != employeeViewModel.ImageName)
                //{
                //    newImageName = employeeViewModel.Image.Name;
                //}
                //else
                //{
                //    newImageName = null;
                //}



                    //string? newImageName = 
                    var updateEmployeeDto = new UpdateEmployeeDto()
                    {
                        Id = id.Value,
                        Name = employeeViewModel.Name,
                        Salary = employeeViewModel.Salary,
                        Address = employeeViewModel.Address,
                        Age = employeeViewModel.Age,
                        Email = employeeViewModel.Email,
                        PhoneNumber = employeeViewModel.PhoneNumber,
                        IsActive = employeeViewModel.IsActive,
                        HiringDate = employeeViewModel.HiringDate,
                        Gender = employeeViewModel.Gender,
                        EmployeeType = employeeViewModel.EmployeeType,
                        Image = employeeViewModel.Image,          // new file if uploaded
                        ImageName = employeeViewModel.ImageName,   // old file name from hidden field
                        DepartmentId = employeeViewModel.DepartmentId
                    };
                var result = _employeeService.UpdateEmployee(updateEmployeeDto);
                if (result > 0)
                    return RedirectToAction(nameof(Index));
                else
                {
                    ModelState.AddModelError(string.Empty, "Employee is not updated");
                    return View(employeeViewModel);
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
                    return View(employeeViewModel);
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

        #region Delete Employee
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            if (id == 0) return BadRequest();
            try
            {
                bool IsDeleted = await _employeeService.DeleteEmployeeAsync(id);

                if (IsDeleted)
                    return RedirectToAction(nameof(Index));

                else
                {
                    ModelState.AddModelError(string.Empty, "Employee Is not deleted");
                    return RedirectToAction(nameof(Delete), new { id });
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
