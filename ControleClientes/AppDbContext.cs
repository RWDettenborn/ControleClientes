using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Microsoft.EntityFrameworkCore;

namespace ControleClientes
{
    public class AppDbContext : DbContext
    {
        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Cidade> Cidades { get; set; }
        public DbSet<Servico> Servicos { get; set; }
        public DbSet<OrdemServico> OrdensServico { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseNpgsql("Host=localhost;Database=dados;Username=postgres;Password=root");
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Cliente>()
                .HasOne(c => c.Cidade)
                .WithMany(c => c.Clientes)
                .HasForeignKey(c => c.CidadeId);

            modelBuilder.Entity<OrdemServico>()
                .HasOne(os => os.Cliente)
                .WithMany()
                .HasForeignKey(os => os.ClienteId);

            modelBuilder.Entity<OrdemServico>()
                .HasOne(os => os.Servico)
                .WithMany()
                .HasForeignKey(os => os.ServicoId);
            
        }
    }
}