using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace Task_Mangment_System.Data
{
   
        public class ApplicationDbContext : DbContext
        {
            public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
            {

            }

            public DbSet<Employee> Employees { get; set; } 
        }
    }

