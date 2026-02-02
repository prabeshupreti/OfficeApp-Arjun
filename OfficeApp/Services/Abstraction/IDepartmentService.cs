using OfficeApp.Models;

namespace OfficeApp.Services.Abstraction
{
    public interface IDepartmentService
    {
        void AddDepartment(Department department);
        void EditDepartment(Department department);
        void DeleteDepartment(int id);
        List<Department> GetAllDepartments();
        Department GetDepartmentById(int id);
    }
}
