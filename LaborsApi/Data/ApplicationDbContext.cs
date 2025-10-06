using LaborsApi.Models;
using Microsoft.EntityFrameworkCore;

namespace LaborsApi.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Labor> Labors { get; set; }
    }
}