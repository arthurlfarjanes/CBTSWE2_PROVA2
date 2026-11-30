// Autores: Adriano Junior de Souza Almeida e Arthur Lanzilotti Farjanes

using Microsoft.EntityFrameworkCore;
using Prova2.API.Models;

namespace Prova2.API.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Produto> Produtos { get; set; }
    }
}