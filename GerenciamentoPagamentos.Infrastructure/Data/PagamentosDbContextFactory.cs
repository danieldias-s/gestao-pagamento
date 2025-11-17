using GerenciamentoPagamentos.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

public class PagamentosDbContextFactory : IDesignTimeDbContextFactory<PagamentosDbContext>
{
    public PagamentosDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<PagamentosDbContext>();
        optionsBuilder.UseNpgsql("Host = localhost; Port = 5432; Database = pagamentos_db; Username = postgres; Password = 12345");

        return new PagamentosDbContext(optionsBuilder.Options);
    }
}
