using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ApiCadastro.Dados;
using ApiCadastro.Entidades;


namespace ApiCadastro.Controladores;

[Route("api/[controller]")]
[ApiController]
public class PessoasController : ControllerBase
{
    private readonly ContextoBanco _contexto;

    public PessoasController(ContextoBanco contexto)
    {
        _contexto = contexto;
    }

    // GET: api/pessoas
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Pessoa>>> Listar()
    {
        return await _contexto.Pessoas.ToListAsync();
    }

    // GET: api/pessoas/{id}
    [HttpGet("{id}")]
    public async Task<ActionResult<Pessoa>> Buscar(Guid id)
    {
        var pessoa = await _contexto.Pessoas.FindAsync(id);

        if (pessoa == null)
        {
            return NotFound();
        }

        return pessoa;
    }

    // POST: api/pessoas
    [HttpPost]
    public async Task<ActionResult<Pessoa>> Criar(Pessoa pessoa)
    {
        pessoa.Id = Guid.NewGuid();

        _contexto.Pessoas.Add(pessoa);

        await _contexto.SaveChangesAsync();

        return CreatedAtAction(
            nameof(Buscar),
            new { id = pessoa.Id },
            pessoa
        );
    }

    // PUT: api/pessoas/{id}
    [HttpPut("{id}")]
    public async Task<IActionResult> Editar(
        Guid id,
        Pessoa pessoa
    )
    {
        if(id != pessoa.Id)
        {
            return BadRequest();
        }

        _contexto.Entry(pessoa).State =
            EntityState.Modified;

        await _contexto.SaveChangesAsync();

        return NoContent();
    }

    // DELETE: api/pessoas/{id}
    [HttpDelete("{id}")]
    public async Task<IActionResult> Excluir(Guid id)
    {
        var pessoa = await _contexto.Pessoas.FindAsync(id);

        if(pessoa == null)
        {
            return NotFound();
        }

        _contexto.Pessoas.Remove(pessoa);

        await _contexto.SaveChangesAsync();

        return NoContent();
    }

}