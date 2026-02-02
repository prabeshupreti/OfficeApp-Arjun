using Microsoft.EntityFrameworkCore;
using OfficeApp.Models;

namespace OfficeApp
{
    public class AppDbContext(DbContextOptions<AppDbContext> options):DbContext(options)
    {
        public DbSet<Department> Departments { get; set; }
    }
}
