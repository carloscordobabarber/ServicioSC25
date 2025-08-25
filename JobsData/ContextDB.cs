using Domain; // donde está Job
using Microsoft.EntityFrameworkCore;

namespace JobsData
{
    public class ContextDB : DbContext
    {
        public ContextDB(DbContextOptions<ContextDB> options) : base(options) { }

        public DbSet<Job> Jobs => Set<Job>();

       
    }
}
