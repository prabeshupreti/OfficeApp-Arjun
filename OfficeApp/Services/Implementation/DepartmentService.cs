using OfficeApp.Models;
using OfficeApp.Services.Abstraction;
using Microsoft.EntityFrameworkCore;

namespace OfficeApp.Services.Implementation
{
    public class DepartmentService : IDepartmentService
    {

        private readonly AppDbContext _context;

        public DepartmentService(AppDbContext context)
        {
            _context = context;
        }

        public void AddDepartment(Department department)
        {
            _context.Departments.Add(department);
            _context.SaveChanges();
        }

        public void DeleteDepartment(int id)
        {
            var department = GetDepartmentById(id);

            if (department is not null)
            {
                _context.Departments.Remove(department);
                _context.SaveChanges();
            }
        }

        public void EditDepartment(Department department)
        {
            _context.Departments.Update(department);
            _context.SaveChanges();
        }

        public List<Department> GetAllDepartments()
        {
            return _context.Departments.ToList();
        }

        public Department GetDepartmentById(int id)
        {
            return _context.Departments.AsNoTracking().FirstOrDefault(d => d.Id == id);
        }
    }
}
