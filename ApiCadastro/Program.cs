using Microsoft.EntityFrameworkCore;
using ApiCadastro.Dados;

var builder = WebApplication.CreateBuilder(args);

// Adiciona Controllers
builder.Services.AddControllers();

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Banco de dados
var conexaoBanco =
    builder.Configuration
    .GetConnectionString("BancoDados");

builder.Services.AddDbContext<ContextoBanco>(options =>
    options.UseSqlServer(conexaoBanco));

builder.Services.AddCors(options =>
{
    options.AddPolicy("Permitido",
        policy =>
        {
            policy.AllowAnyOrigin()
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        }
    );
});

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();

app.UseCors("Permitido"); 

app.UseAuthorization();

app.MapControllers();

app.Run();