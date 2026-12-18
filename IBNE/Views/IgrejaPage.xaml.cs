
using IBNE.Models;
using IBNE.Services;

namespace IBNE.Views;

public partial class IgrejaPage : ContentPage
{
    private readonly FirebaseService _firebaseService;
    private IgrejaInfo? _igreja;

    public IgrejaPage(FirebaseService firebaseService)
    {
        InitializeComponent();
        _firebaseService = firebaseService;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await CarregarInformacoesAsync();
    }

    private async Task CarregarInformacoesAsync()
    {

        try
        {
            _igreja = await _firebaseService.GetIgrejaAsync();

            NomeLabel.Text = _igreja.Nome;
            CidadeLabel.Text = _igreja.Cidade;
            DescricaoLabel.Text = _igreja.Descricao;
            EnderecoLabel.Text = _igreja.Endereco;

            if (!string.IsNullOrWhiteSpace(_igreja.ImagemUrl))
            {
                ImagemDestaque.Source =
                    ImageSource.FromUri(new Uri(_igreja.ImagemUrl));
            }
        }

        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(
                $"Erro ao carregar informações da igreja: {ex}");

            await DisplayAlertAsync(
                "Erro",
                "Não foi possível carregar as informações da igreja.",
                "OK");
        }
    }

    private async Task AbrirLinkAsync(string? url)
    {
        if (string.IsNullOrWhiteSpace(url))
        {
            await DisplayAlertAsync(
                "Aviso",
                "Este link ainda não foi cadastrado.",
                "OK");

            return;
        }

        try
        {
            await Launcher.Default.OpenAsync(new Uri(url));
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex);

            await DisplayAlertAsync(
                "Erro",
                "Não foi possível abrir o link.",
                "OK");
        }
    }

    private async void AbrirInsta_Tapped(
        object sender, TappedEventArgs e)
    {
        await AbrirLinkAsync(_igreja?.InstagramUrl);
    }

    private async void AbrirYoutube_Tapped(
        object sender, TappedEventArgs e)
    {
        await AbrirLinkAsync(_igreja?.YoutubeUrl);
    }

    private async void AbrirFace_Tapped(
        object sender, TappedEventArgs e)
    {
        await AbrirLinkAsync(_igreja?.FacebookUrl);
    }

    private async void MapaBtn_Clicked(
        object sender, EventArgs e)
    {
        await AbrirLinkAsync(_igreja?.MapsUrl);
    }

    private async void OnCopiarEnderecoClicked(
        object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(_igreja?.Endereco))
            return;

        await Clipboard.Default.SetTextAsync(_igreja.Endereco);

        await DisplayAlertAsync(
            "Endereço copiado",
            "O endereço foi copiado para a área de transferência.",
            "OK");
    }
}
