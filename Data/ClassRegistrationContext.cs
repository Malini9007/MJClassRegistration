using Microsoft.EntityFrameworkCore;
using MJClassRegistration.Models;

namespace MJClassRegistration.Data
{
    public class ClassRegistrationContext : DbContext
    {
        public ClassRegistrationContext(
            DbContextOptions<ClassRegistrationContext> options)
            : base(options)
        {
        }

        public DbSet<GSUClass> Classes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<GSUClass>().HasData(

                new GSUClass
                {
                    CourseId = 1,
                    Name = "Internet Programming",
                    Number = "CPSC-8720-01",
                    Department = "Computer Science",
                    Credit = 3,
                    Capacity = 20
                },

                new GSUClass
                {
                    CourseId = 2,
                    Name = "Database Systems",
                    Number = "CPSC-8740-01",
                    Department = "Computer Science",
                    Credit = 3,
                    Capacity = 25
                },

                new GSUClass
                {
                    CourseId = 3,
                    Name = "Organic Chemistry",
                    Number = "CHEM-3001",
                    Department = "Chemistry",
                    Credit = 4,
                    Capacity = 30
                }
            );
        }
    }
}