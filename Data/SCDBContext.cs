using CollegeWiseStudentMultiple.Models;
using Microsoft.EntityFrameworkCore;

namespace CollegeWiseStudentMultiple.Data
{
    public class SCDBContext : DbContext
    {
        public SCDBContext(DbContextOptions options) : base(options)
        {
            
        }
        public DbSet< Student>Students { get; set; }
        public DbSet<College>  Colleges { get; set; }
    }
    
}
