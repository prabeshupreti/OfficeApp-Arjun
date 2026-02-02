using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OfficeApp.Models;
using OfficeApp.Services.Abstraction;

namespace OfficeApp.Controllers
{
    public class DepartmentController : Controller
    {
        private readonly IDepartmentService _departmentService;

        public DepartmentController(IDepartmentService departmentService)
        {
            _departmentService = departmentService;
        }

        public IActionResult Index()
        {
            return View(_departmentService.GetAllDepartments());
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Department department) 
        {
            if (!ModelState.IsValid)
            {
                return View(department);
            }
            else 
            {
                _departmentService.AddDepartment(department);

                return RedirectToAction(nameof(Index));
            }
        }

        public IActionResult Edit(int id) 
        {
            var department = _departmentService.GetDepartmentById(id);

            if (department is null)
            {
                return NotFound();
            }
            else 
            {
                return View(department);
            }
        }

        [HttpPost]
        public IActionResult Edit(int id, Department department) 
        {
            if (id != department.Id)
            {
                return BadRequest();
            }
            else if (_departmentService.GetDepartmentById(id) is null)
            {
                return NotFound();
            }
            else 
            {
                if (!ModelState.IsValid)
                {
                    return View(department);
                }
                else 
                {
                    try
                    {
                        _departmentService.EditDepartment(department);
                    }
                    catch (DbUpdateConcurrencyException) 
                    {
                        _departmentService.EditDepartment(department);
                    }

                    return RedirectToAction(nameof(Index));
                }
            }
        }


        public IActionResult Delete(int id) 
        {
            var department = _departmentService.GetDepartmentById(id);

            if (department is null)
            {
                return NotFound();
            }
            else 
            {
                return View(department);
            }
        }

        [HttpPost]
        [ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id) 
        {
            var department = _departmentService.GetDepartmentById(id);

            if (department is not null) 
            {
                _departmentService.DeleteDepartment(id);
            }

            return RedirectToAction(nameof(Index));
        }

        public IActionResult Details(int id) 
        {
            var department = _departmentService.GetDepartmentById(id);

            if (department is null)
            {
                return NotFound();
            }
            else
            {
                return View(department);
            }
        }
    }
}
