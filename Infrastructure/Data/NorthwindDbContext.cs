using ApplicationCore.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Data
{
    public class NorthwindDbContext:DbContext
    {
        DbSet<Employee> Employees { get; set; }
        public NorthwindDbContext(DbContextOptions<NorthwindDbContext> options):base(options)
        {
            
        }
    }
}
