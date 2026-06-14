using System.Windows;
using AplicacaoDesktop.ViewModels;


namespace AplicacaoDesktop.Views;
public partial class Principal : Window
{
    public Principal()
    {
        InitializeComponent();

        DataContext =
            new PrincipalViewModel();
    }
}