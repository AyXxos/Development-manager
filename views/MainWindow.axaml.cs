using Avalonia.Controls;
using LibGit2Sharp;
using System;
using System.Threading.Tasks;
using Avalonia.Interactivity;
using Avalonia;

namespace ProjectManagerApp;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();

        // Exécuter le code après le chargement complet de la fenêtre
        this.Opened += async (_, _) => await InitializeRepositoryInfo();
    }

    private async Task InitializeRepositoryInfo()
{
    var textBox = this.FindControl<TextBox>("textBox1");
    var textBlock = this.FindControl<TextBlock>("textBoxVar");

    
}

}
