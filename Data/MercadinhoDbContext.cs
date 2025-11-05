using Microsoft.EntityFrameworkCore;
using SistemaDeGestaoMercadinho.Models;

namespace SistemaDeGestaoMercadinho.Data
{
    public class MercadinhoDbContext : DbContext
    {
        public MercadinhoDbContext(DbContextOptions<MercadinhoDbContext> options) : base(options)
        {
        }

        public DbSet<Produto> Produtos { get; set; }
        public DbSet<Fornecedor> Fornecedores { get; set; }
        public DbSet<Categoria> Categorias { get; set; }
    }
}
