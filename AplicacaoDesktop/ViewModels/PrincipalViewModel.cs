using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using AplicacaoDesktop.Modelos;
using AplicacaoDesktop.Servicos;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Diagnostics.CodeAnalysis;

namespace AplicacaoDesktop.ViewModels;

public partial class PrincipalViewModel : ObservableObject
{
    private readonly PessoaServico _servico = new();

    // PROPRIEDADES DE TELA

    [ObservableProperty] private string _nome = "";
    [ObservableProperty] private string _sobrenome = "";
    [ObservableProperty] private string _telefone = "";
    [ObservableProperty] private Pessoa? _pessoaParaEditar;
    [ObservableProperty] private bool _estouEditando;

    public ObservableCollection<Pessoa> Pessoas { get; set; } = new();

    // CONSTRUTOR 
    public PrincipalViewModel()
    {
        _ = Carregar();
    }

    [RelayCommand]
    private void Editar()
    {
        if (PessoaParaEditar == null) 
            return;

        Nome = PessoaParaEditar.Nome;
        Sobrenome = PessoaParaEditar.Sobrenome;
        Telefone = PessoaParaEditar.Telefone;

        EstouEditando = true; 
    }

    [RelayCommand]
    private async Task Salvar()
    {
        if (ValidarCamposEmBranco()) 
            return;

        if (EstouEditando && PessoaParaEditar != null)
        {
            PessoaParaEditar.Nome = Nome;
            PessoaParaEditar.Sobrenome = Sobrenome;
            PessoaParaEditar.Telefone = Telefone;

            await _servico.Atualizar(PessoaParaEditar);
        }
            else
        {
            var novaPessoa = new Pessoa { Nome = Nome, Sobrenome = Sobrenome, Telefone = Telefone };
            await _servico.Criar(novaPessoa);
        }

        await Carregar();

        Limpar();
    }

    [RelayCommand]
    private async Task Excluir()
    {
        if (PessoaParaEditar == null) 
            return;

        var confirmar = System.Windows.MessageBox.Show(
            "Deseja realmente excluir este registro?", "Confirmação",
            System.Windows.MessageBoxButton.YesNo,
            System.Windows.MessageBoxImage.Question
        );

        if(confirmar != System.Windows.MessageBoxResult.Yes)
            return;

        await _servico.Excluir(PessoaParaEditar.Id);

        Pessoas.Remove(PessoaParaEditar);

        Limpar();
    }

    [RelayCommand]
    private void Limpar()
    {
        Nome = "";
        Sobrenome = "";
        Telefone = "";
        PessoaParaEditar = null;
        EstouEditando = false; // Reseta o estado para os próximos salvamentos
    }

    private async Task Carregar()
    {
        try
        {
            var lista = await _servico.Listar();
            Pessoas.Clear();

            foreach (var pessoa in lista)
            {
                Pessoas.Add(pessoa);
            }
        }
        catch (Exception)
        {
            System.Windows.MessageBox.Show(
                "Não foi possível conectar com a API."
            );
        }
    }

    private bool ValidarCamposEmBranco()
    {
        if (string.IsNullOrWhiteSpace(Nome) || string.IsNullOrWhiteSpace(Sobrenome) || string.IsNullOrWhiteSpace(Telefone))
        {
            System.Windows.MessageBox.Show(
                "Por favor, preencha todos os campos antes de salvar.", 
                "Campos Obrigatórios", 
                System.Windows.MessageBoxButton.OK, 
                System.Windows.MessageBoxImage.Warning
            );
            return true;
        }
        return false;
    }
}
