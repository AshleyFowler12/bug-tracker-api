using BugTrackerApi.Models;
using Microsoft.EntityFrameworkCore;

namespace BugTrackerApi.Data
{
    public class BugContext : DbContext
    {

        public BugContext(DbContextOptions<BugContext> options) : base(options) 
        {  
        }
        
        public DbSet<Bug> Bugs { get; set; }


    }
}
