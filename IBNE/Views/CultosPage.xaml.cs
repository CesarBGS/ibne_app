
using IBNE.Models;
using IBNE.Services;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Shapes;

namespace IBNE.Views;

public partial class CultosPage : ContentPage
{
    private readonly FirebaseService _firebaseService;

    public CultosPage(FirebaseService firebaseService)
    {
        InitializeComponent();
        _firebaseService = firebaseService;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await CarregarCultosAsync();
    }

    private async Task CarregarCultosAsync()
    {
        try
        {
            ListaCultos.Children.Clear();
            MensagemLabel.Text = "Carregando programação...";

            List<Culto> cultos =
                await _firebaseService.GetCultosAsync();

            ListaCultos.Children.Clear();

            if (cultos.Count == 0)
            {
                MensagemLabel.Text =
                    "Nenhum culto cadastrado no momento.";
                return;
            }

            foreach (Culto culto in cultos)
            {
                ListaCultos.Children.Add(CriarCardCulto(culto));
            }

            MensagemLabel.Text = string.Empty;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(
                $"Erro ao carregar cultos: {ex}");

            MensagemLabel.Text =
                "Não foi possível carregar a programação.";
        }
    }

    private View CriarCardCulto(Culto culto)
    {
        var nome = new Label
        {
            Text = culto.Nome,
            FontSize = 19,
            FontAttributes = FontAttributes.Bold,
            TextColor = Color.FromArgb("#0B3048")
        };

        var dia = new Label
        {
            Text = $"{culto.Dia} • {culto.Horario}",
            FontSize = 14,
            TextColor = Color.FromArgb("#1684B9")
        };

        var descricao = new Label
        {
            Text = culto.Descricao,
            FontSize = 14,
            TextColor = Color.FromArgb("#666666"),
            LineBreakMode = LineBreakMode.WordWrap
        };

        var conteudo = new VerticalStackLayout
        {
            Spacing = 6,
            Children = { nome, dia, descricao }
        };

        return new Border
        {
            Padding = 15,
            Stroke = Color.FromArgb("#DDDDDD"),
            StrokeThickness = 1,
            StrokeShape = new RoundRectangle
            {
                CornerRadius = new CornerRadius(12)
            },
            Content = conteudo
        };
    }

    private async void AbrirYoutube_Tapped(
        object sender, TappedEventArgs e)
    {
        try
        {
            await Launcher.Default.OpenAsync(
                new Uri("https://www.youtube.com/@igrejabatistanovaesperanca3032"));
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(
                $"Erro ao abrir YouTube: {ex.Message}");

            await DisplayAlertAsync(
                "Erro",
                "Não foi possível abrir o canal do YouTube.",
                "OK");
        }
    }
}
