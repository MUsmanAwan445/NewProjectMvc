using Microsoft.EntityFrameworkCore;

namespace MyMvcProject.Models
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<WorkServiceFormViewModel> WorkServiceForms { get; set; }
        public DbSet<Designation> Designations { get; set; }
    }

    // --- Dropdown ke liye Naya Table ---
    public class Designation
    {
        public int Id { get; set; }
        public string? Name { get; set; }
    }
}