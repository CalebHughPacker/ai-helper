using Microsoft.EntityFrameworkCore;
using GoalKeeperAPI.Models;

namespace GoalKeeperAPI.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<Note> Notes { get; set; }
        public DbSet<Profile> Profiles { get; set; }
        public DbSet<ChatMessage> ChatMessages { get; set; }
    }
}
