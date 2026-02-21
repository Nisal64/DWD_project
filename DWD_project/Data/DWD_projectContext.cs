using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using DWD_project.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace DWD_project.Data
{
    public class DWD_projectContext : IdentityDbContext
    {
        public DWD_projectContext (DbContextOptions<DWD_projectContext> options)
            : base(options)
        {
        }

        public DbSet<DWD_project.Models.Event> Event { get; set; } = default!;
        public DbSet<DWD_project.Models.Member> Member { get; set; } = default!;
        public DbSet<DWD_project.Models.Booking> Booking { get; set; } = default!;
        public DbSet<DWD_project.Models.Inquiry> Inquiry { get; set; } = default!;
        public DbSet<DWD_project.Models.Review> Review { get; set; } = default!;
    }
}
