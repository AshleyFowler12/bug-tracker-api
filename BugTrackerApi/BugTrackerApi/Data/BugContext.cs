using BugTrackerApi.Models;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;
using Microsoft.EntityFrameworkCore;

namespace BugTrackerApi.Data
{
    public class BugContext : DbContext
    {

        public BugContext(DbContextOptions<BugContext> options) : base(options) 
        {  
        }
        
        public DbSet<Bug> Bugs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Bug>()
                .Property(p => p.Status)
                .HasConversion<string>();

        }


    }
}
