using Microsoft.EntityFrameworkCore;

namespace GestãoDeMercado.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<GestãoDeMercado.Models.Produto> Produtos { get; set; }
        public DbSet<GestãoDeMercado.Models.Categoria> Categorias { get; set; }
        public DbSet<GestãoDeMercado.Models.Fornecedor> Fornecedores { get; set; }

    }
}
