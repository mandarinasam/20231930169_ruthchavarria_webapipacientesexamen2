using models;
namespace data;

using Microsoft.EntityFrameworkCore;

public class appdbcontext : DbContext
{
    public appdbcontext(DbContextOptions<appdbcontext> options) : base(options) { }
    public DbSet<paciente> pacientes { get; set; }
} 