using Microsoft.EntityFrameworkCore;
using NoticiasEnTiempoReal.Models;

namespace NoticiasEnTiempoReal.Infrastructure;

public class AppDbContext : DbContext
{
    public DbSet<Noticia> noticias { get; set; }
    
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) {}
    
}