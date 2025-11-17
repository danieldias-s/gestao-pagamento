using GerenciamentoPagamentos.Infrastructure.Data;
using GerenciamentoPagamentos.Infrastructure.Repositories;
using GerenciamentoPagamentos.Application.Services;
using GerenciamentoPagamentos.Application.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;



var builder = WebApplication.CreateBuilder(args);


var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");


builder.Services.AddDbContext<PagamentosDbContext>(options =>
    options.UseNpgsql(connectionString));


builder.Services.AddScoped<IResponsavelRepository, ResponsavelRepository>();
builder.Services.AddScoped<ICentroDeCustoRepository, CentroDeCustoRepository>();
builder.Services.AddScoped<IPlanoDePagamentoRepository, PlanoDePagamentoRepository>();
builder.Services.AddScoped<ICobrancaRepository, CobrancaRepository>();
builder.Services.AddScoped<IPagamentoRepository, PagamentoRepository>();


builder.Services.AddScoped<ResponsavelAppService>();
builder.Services.AddScoped<PlanoDePagamentoAppService>();
builder.Services.AddScoped<CobrancaAppService>();
builder.Services.AddScoped<CentroDeCustoAppService>();



builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();



var app = builder.Build();


if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
