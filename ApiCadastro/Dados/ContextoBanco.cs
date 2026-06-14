using Microsoft.EntityFrameworkCore;
using ApiCadastro.Entidades;


namespace ApiCadastro.Dados;
public class ContextoBanco : DbContext
{
    public ContextoBanco(DbContextOptions<ContextoBanco> options)
        : base(options)
    {

    }
    public DbSet<Pessoa> Pessoas { get; set; }
}