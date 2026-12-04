
using Microsoft.EntityFrameworkCore;
using BancoDigital.Models;

namespace BancoDigital.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Cliente> Clientes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Cliente>(entity =>
            {
                entity.ToTable("clientes");

                entity.HasKey(c => c.IdCliente);

                entity.Property(c => c.IdCliente)
                    .HasColumnName("id_cliente");

                entity.Property(c => c.Nome)
                    .HasColumnName("nome")
                    .HasMaxLength(120)
                    .IsRequired();

                entity.Property(c => c.Cpf)
                    .HasColumnName("cpf")
                    .HasMaxLength(11)
                    .IsFixedLength()
                    .IsRequired();

                entity.HasIndex(c => c.Cpf).IsUnique();

                entity.Property(c => c.Endereco)
                    .HasColumnName("endereco")
                    .HasMaxLength(255)
                    .IsRequired();

                entity.Property(c => c.DataNascimento)
                    .HasColumnName("data_nascimento")
                    .HasColumnType("date");
            });
        }
    }
}
