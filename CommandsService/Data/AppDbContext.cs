using CommandsService.Models;
using Microsoft.EntityFrameworkCore;

namespace CommandsService.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> opt) : base(opt)
        {

        }
        public DbSet<Platform> Platforms { get; set; }
        public DbSet<Command> Commmands { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder
                .Entity<Platform>()
                .HasMany(p => p.Commands)
                .WithOne(p => p.PLatform)
                .HasForeignKey(p => p.PLatformId);

            modelBuilder
                .Entity<Command>()
                .HasOne(p => p.PLatform)
                .WithMany(p => p.Commands)
                .HasForeignKey(p => p.PLatformId);
        }
    }
}