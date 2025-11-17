using GerenciamentoPagamentos.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace GerenciamentoPagamentos.Infrastructure.Data
{
    public class PagamentosDbContext : DbContext
    {
        public PagamentosDbContext(DbContextOptions<PagamentosDbContext> options)
            : base(options)
        {
        }

        public DbSet<ResponsavelFinanceiro> ResponsaveisFinanceiros => Set<ResponsavelFinanceiro>();
        public DbSet<CentroDeCusto> CentrosDeCusto => Set<CentroDeCusto>();
        public DbSet<PlanoDePagamento> PlanosDePagamento => Set<PlanoDePagamento>();
        public DbSet<Cobranca> Cobrancas => Set<Cobranca>();
        public DbSet<Pagamento> Pagamentos => Set<Pagamento>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

           
            modelBuilder.Entity<ResponsavelFinanceiro>(builder =>
            {
                builder.ToTable("ResponsaveisFinanceiros");
                builder.HasKey(r => r.Id);

                builder.Property(r => r.Nome)
                       .IsRequired()
                       .HasMaxLength(200);

                builder.HasMany(r => r.Planos)
                       .WithOne(p => p.ResponsavelFinanceiro)
                       .HasForeignKey(p => p.ResponsavelFinanceiroId);
            });

        
            modelBuilder.Entity<CentroDeCusto>(builder =>
            {
                builder.ToTable("CentrosDeCusto");
                builder.HasKey(c => c.Id);

                builder.Property(c => c.Nome)
                       .IsRequired()
                       .HasMaxLength(100);
            });

         
            modelBuilder.Entity<PlanoDePagamento>(builder =>
            {
                builder.ToTable("PlanosDePagamento");
                builder.HasKey(p => p.Id);

                builder.HasOne(p => p.CentroDeCusto)
                       .WithMany()
                       .HasForeignKey(p => p.CentroDeCustoId);

                builder.HasMany(p => p.Cobrancas)
                       .WithOne(c => c.PlanoDePagamento)
                       .HasForeignKey(c => c.PlanoDePagamentoId);
            });

      
            modelBuilder.Entity<Cobranca>(builder =>
            {
                builder.ToTable("Cobrancas");
                builder.HasKey(c => c.Id);

                builder.Property(c => c.Valor)
                       .HasColumnType("numeric(18,2)")
                       .IsRequired();

                builder.Property(c => c.DataVencimento)
                       .HasColumnType("date")
                       .IsRequired();

                builder.Property(c => c.CodigoPagamento)
                       .IsRequired()
                       .HasMaxLength(200);

                builder.Property(c => c.MetodoPagamento)
                       .IsRequired();

                builder.Property(c => c.Status)
                       .IsRequired();

                builder.HasMany(c => c.Pagamentos)
                       .WithOne(p => p.Cobranca)
                       .HasForeignKey(p => p.CobrancaId);

           
                builder.Property(c => c.CanceledAt)
                       .HasColumnType("timestamp with time zone")
                       .IsRequired(false);

                builder.Property(c => c.CancelReason)
                       .HasColumnType("text")
                       .IsRequired(false);

                builder.Property(c => c.CanceledBy)
                       .HasColumnType("text")
                       .IsRequired(false);

         
                builder.Property(c => c.RowVersion)
                       .IsRowVersion()
                       .IsConcurrencyToken();
            });

     
            modelBuilder.Entity<Pagamento>(builder =>
            {
                builder.ToTable("Pagamentos");
                builder.HasKey(p => p.Id);

                builder.Property(p => p.ValorPago)
                       .HasColumnType("numeric(18,2)")
                       .IsRequired();

                builder.Property(p => p.DataPagamento)
                       .HasColumnType("date")
                       .IsRequired();
            });
        }
    }
}
