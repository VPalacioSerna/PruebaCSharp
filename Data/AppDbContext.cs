using Microsoft.EntityFrameworkCore;
using PruebaCSharp.Models;

namespace PruebaCSharp.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)  
    {  
    }  
    
    public DbSet<User> Users { get; set; }
    public DbSet<Space>  Spaces { get; set; }
    public DbSet<Reservation>  Reservations { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        //User
        modelBuilder.Entity<User>(entity =>
        {
            //restriccion email
            entity.HasIndex(u => u.Email)
                .IsUnique(); 
            //restriccion documento
            entity.HasIndex(p => p.Document)
                .IsUnique();
        });
        
        //Space
        modelBuilder.Entity<Space>(entity =>
        {
            entity.Property(s => s.TypeSpace)
                .HasConversion<string>()
                .HasMaxLength(20);
        });
        
        //Reservation
        modelBuilder.Entity<Reservation>(entity =>
        {
            entity.Property(r => r.State)
                .HasConversion<string>()
                .HasMaxLength(20);
            
            //FK usuario -> reservaciones
            entity.HasOne(r => r.User)
                .WithMany(u => u.Reservations)
                .HasForeignKey(r => r.UserId)
                .OnDelete(DeleteBehavior.Restrict);
            
            //FK espacio -> reservaciones
            entity.HasOne(s => s.Space)
                .WithMany(s => s.Reservations)
                .HasForeignKey(r => r.SpaceId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}