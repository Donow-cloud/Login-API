using Microsoft.EntityFrameworkCore;

namespace UsuariosAPI.Models
{
    public class UsuarioContext : DbContext
    {
        public UsuarioContext(DbContextOptions<UsuarioContext> options) : base(options) { }
        public DbSet<Usuario> Usuarios { get; set; }
        
    }
}