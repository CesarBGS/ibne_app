
using IBNE.Models;
using IBNE.Services;

namespace IBNE.Views;

public partial class ContribuaPage : ContentPage
{
    private readonly FirebaseService _firebaseService;
    private string _chavePix = string.Empty;

    public ContribuaPage(FirebaseService firebaseService)
    {
        InitializeComponent();
        _firebaseService = firebaseService;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await CarregarContribuicaoAsync();
    }

    private async Task CarregarContribuicaoAsync()
    {
        try
        {
            MensagemLabel.Text = "Carregando informações...";
            CopiarPixButton.IsEnabled = false;

            ContribuicaoInfo dados =
                await _firebaseService.GetContribuicaoAsync();

            _chavePix = new string(
                dados.ChavePix.Where(char.IsDigit).ToArray());

            NomeRecebedorLabel.Text = dados.NomeRecebedor;

            if (_chavePix.Length == 14)
            {
                ChavePixLabel.Text =
                    $"{_chavePix[..2]}.{_chavePix[2..5]}." +
                    $"{_chavePix[5..8]}/{_chavePix[8..12]}-" +
                    $"{_chavePix[12..14]}";

                CopiarPixButton.IsEnabled = true;
                MensagemLabel.Text = string.Empty;
            }
            else
            {
                ChavePixLabel.Text = "Chave PIX indisponível";
                MensagemLabel.Text = "Verifique o cadastro da chave PIX.";
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(
                $"Erro ao carregar contribuição: {ex}");

            ChavePixLabel.Text = "Não foi possível carregar.";
            MensagemLabel.Text = "Verifique sua conexão com a internet.";
        }
    }

    private async void CopiarPixButton_Clicked(
        object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(_chavePix))
            return;

        try
        {
            await Clipboard.Default.SetTextAsync(_chavePix);

            MensagemLabel.Text = "Chave PIX copiada com sucesso!";
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(
                $"Erro ao copiar PIX: {ex}");

            await DisplayAlertAsync(
                "Erro",
                "Não foi possível copiar a chave PIX.",
                "OK");
        }
    }
}
