using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace MyMvcProject.Models
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<WorkServiceFormViewModel> WorkServiceForms { get; set; }
        public DbSet<Designation> Designations { get; set; }
        public DbSet<DeployedStaffMember> DeployedStaffMembers { get; set; }
        
        public DbSet<AppUser> Users { get; set; } 
    }

    public class AppUser
    {
        [Key]
        public int Id { get; set; }
        public string? Username { get; set; }
        public string? Password { get; set; }
        public string? FullName { get; set; }
        
        public string? Role { get; set; } = "User"; 
    }
    
    public class Designation
    {
        [Key]
        public int Id { get; set; }
        public string? Name { get; set; }
    }
}