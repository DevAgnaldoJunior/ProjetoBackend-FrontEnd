
using BancoDigital.Models;
using Microsoft.EntityFrameworkCore;

namespace BancoDigital.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<ContaBancaria> Contas { get; set; }
        public DbSet<Transacao> Transacoes { get; set; }
        public DbSet<Cartao> Cartoes { get; set; }
        public DbSet<Emprestimo> Emprestimos { get; set; }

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
                    .HasColumnType("char(11)")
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

            modelBuilder.Entity<ContaBancaria>(entity =>
            {
                entity.ToTable("contas", tabela =>
                {
                    tabela.HasCheckConstraint(
                        "chk_contas_saldo", "saldo >= 0");
                });

                entity.HasKey(c => c.IdConta);

                entity.Property(c => c.IdConta)
                    .HasColumnName("id_conta");

                entity.Property(c => c.IdCliente)
                    .HasColumnName("id_cliente");

                entity.Property(c => c.Saldo)
                    .HasColumnName("saldo")
                    .HasPrecision(15, 2)
                    .HasDefaultValue(0m);

                entity.Property(c => c.DataAbertura)
                    .HasColumnName("data_abertura")
                    .HasColumnType("date");

                entity.HasOne(c => c.Titular)
                    .WithMany()
                    .HasForeignKey(c => c.IdCliente)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasDiscriminator<string>("tipo_conta")
                    .HasValue<ContaCorrente>("CORRENTE")
                    .HasValue<ContaPoupanca>("POUPANCA")
                    .HasValue<ContaEmpresarial>("EMPRESARIAL");

                entity.Property<string>("tipo_conta")
                    .HasColumnType(
                        "enum('CORRENTE','POUPANCA','EMPRESARIAL')")
                    .IsRequired();
            });

            modelBuilder.Entity<ContaCorrente>()
                .Ignore(c => c.TaxaSaque);

            modelBuilder.Entity<ContaPoupanca>()
                .Ignore(c => c.TaxaRendimento);

            modelBuilder.Entity<ContaEmpresarial>()
                .Ignore(c => c.LimiteEmprestimo);

            modelBuilder.Entity<Transacao>(entity =>
            {
                entity.ToTable("transacoes", tabela =>
                {
                    tabela.HasCheckConstraint(
                        "chk_transacoes_valor", "valor > 0");
                });

                entity.HasKey(t => t.IdTransacao);

                entity.Property(t => t.IdTransacao)
                    .HasColumnName("id_transacao");

                entity.Property(t => t.IdConta)
                    .HasColumnName("id_conta");

                entity.Property(t => t.TipoTransacao)
                    .HasColumnName("tipo_transacao")
                    .HasColumnType(
                        "enum('DEPOSITO','SAQUE','TRANSFERENCIA')")
                    .IsRequired();

                entity.Property(t => t.Valor)
                    .HasColumnName("valor")
                    .HasPrecision(15, 2);

                entity.Property(t => t.DataTransacao)
                    .HasColumnName("data_transacao")
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("CURRENT_TIMESTAMP");

                entity.Property(t => t.Descricao)
                    .HasColumnName("descricao")
                    .HasMaxLength(255);

                entity.HasOne(t => t.Conta)
                    .WithMany()
                    .HasForeignKey(t => t.IdConta)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Cartao>(entity =>
            {
                entity.ToTable("cartoes", tabela =>
                {
                    tabela.HasCheckConstraint(
                        "chk_cartoes_via", "via > 0");

                    tabela.HasCheckConstraint(
                        "chk_cartoes_limite", "limite >= 0");
                });

                entity.HasKey(c => c.IdCartao);

                entity.Property(c => c.IdCartao)
                    .HasColumnName("id_cartao");

                entity.Property(c => c.IdConta)
                    .HasColumnName("id_conta");

                entity.Property(c => c.Numero)
                    .HasColumnName("numero")
                    .HasColumnType("char(16)")
                    .IsRequired();

                entity.HasIndex(c => c.Numero).IsUnique();

                entity.Property(c => c.Via)
                    .HasColumnName("via")
                    .HasColumnType("smallint unsigned")
                    .HasDefaultValue(1);

                entity.Property(c => c.StatusCartao)
                    .HasColumnName("status_cartao")
                    .HasColumnType(
                        "enum('ATIVO','BLOQUEADO','CANCELADO')")
                    .HasDefaultValue("ATIVO");

                entity.Property(c => c.Limite)
                    .HasColumnName("limite")
                    .HasPrecision(15, 2)
                    .HasDefaultValue(0m);

                entity.HasOne(c => c.Conta)
                    .WithMany()
                    .HasForeignKey(c => c.IdConta)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Emprestimo>(entity =>
            {
                entity.ToTable("emprestimos", tabela =>
                {
                    tabela.HasCheckConstraint(
                        "chk_emprestimos_valor",
                        "valor_solicitado > 0");

                    tabela.HasCheckConstraint(
                        "chk_emprestimos_juros",
                        "taxa_juros_mensal >= 0");

                    tabela.HasCheckConstraint(
                        "chk_emprestimos_parcelas",
                        "quantidade_parcelas > 0");
                });

                entity.HasKey(e => e.IdEmprestimo);

                entity.Property(e => e.IdEmprestimo)
                    .HasColumnName("id_emprestimo");

                entity.Property(e => e.IdCliente)
                    .HasColumnName("id_cliente");

                entity.Property(e => e.ValorSolicitado)
                    .HasColumnName("valor_solicitado")
                    .HasPrecision(15, 2);

                entity.Property(e => e.TaxaJurosMensal)
                    .HasColumnName("taxa_juros_mensal")
                    .HasPrecision(6, 3);

                entity.Property(e => e.QuantidadeParcelas)
                    .HasColumnName("quantidade_parcelas")
                    .HasColumnType("smallint unsigned");

                entity.Property(e => e.DataSolicitacao)
                    .HasColumnName("data_solicitacao")
                    .HasColumnType("date");

                entity.Property(e => e.StatusEmprestimo)
                    .HasColumnName("status_emprestimo")
                    .HasColumnType(
                        "enum('SOLICITADO','APROVADO','REJEITADO','QUITADO')")
                    .HasDefaultValue("SOLICITADO");

                entity.HasOne(e => e.Cliente)
                    .WithMany()
                    .HasForeignKey(e => e.IdCliente)
                    .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}
