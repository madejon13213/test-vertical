using Microsoft.EntityFrameworkCore;
using TestVertical.Core.Entities;

namespace TestVertical.Infrastructure;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    // Esto le dice a EF Core que cree una tabla llamada "Usuarios" basada en la entidad Usuario
    public DbSet<User> Users { get; set; }
}