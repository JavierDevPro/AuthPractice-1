using Microsoft.EntityFrameworkCore;
using neflitz.Domain.Entities;

namespace neflitz.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public DbSet<Movie> Movies { get; set; }
    public DbSet<Show> Shows { get; set; }
    public DbSet<User> Users { get; set; }
    
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options){}
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        modelBuilder.Entity<Movie>().HasKey(m => m.Id);

        modelBuilder.Entity<Show>().HasKey(s => s.Id);
        
        modelBuilder.Entity<User>().HasKey(s => s.Id);
    }
}