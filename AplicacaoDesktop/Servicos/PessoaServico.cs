using System.Net.Http;
using System.Net.Http.Json;
using AplicacaoDesktop.Modelos;


namespace AplicacaoDesktop.Servicos;
public class PessoaServico
{
    private readonly HttpClient _http;
    public PessoaServico()
    {
        _http = new HttpClient();

        _http.BaseAddress =
            new Uri("http://localhost:5236/api/");
    }
    public async Task<List<Pessoa>> Listar()
    {
        var resposta =
            await _http.GetFromJsonAsync<List<Pessoa>>("pessoas");


        return resposta ?? new List<Pessoa>();
    }
    public async Task Criar(Pessoa pessoa)
    {
        await _http.PostAsJsonAsync(
            "pessoas",
            pessoa
        );
    }
    public async Task Atualizar(Pessoa pessoa)
    {
        await _http.PutAsJsonAsync(
            $"pessoas/{pessoa.Id}",
            pessoa
        );
    }
    public async Task Excluir(Guid id)
    {
        await _http.DeleteAsync(
            $"pessoas/{id}"
        );
    }
}