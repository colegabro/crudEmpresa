using Microsoft.EntityFrameworkCore;
using MeuProjeto.Models;

namespace crudEmpresa.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Empresa> Empresas { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Configurar CNPJ como índice único para garantir unicidade
            modelBuilder.Entity<Empresa>()
                .HasIndex(e => e.CNPJ)
                .IsUnique();

            // Você pode adicionar uma validação mais robusta para o EstadoUF (UF) aqui se quiser,
            // mas por simplicidade, faremos isso no DTO/Controller.
            // Exemplo de lista de UFs:
            // var ufs = new List<string> { "AC", "AL", "AP", ... };

            base.OnModelCreating(modelBuilder);
        }
    }
}
