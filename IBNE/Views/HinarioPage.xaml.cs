
using IBNE.Services;

namespace IBNE.Views;

public partial class HinarioPage : ContentPage
{
    private readonly FirebaseService _firebaseService;

    public HinarioPage(FirebaseService firebaseService)
    {
        InitializeComponent();
        _firebaseService = firebaseService;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        Carregando.IsVisible = true;
        Carregando.IsRunning = true;

        try
        {
            string url = await _firebaseService.GetHinarioUrlAsync();

            if (Uri.TryCreate(url, UriKind.Absolute, out var uri) &&
                (uri.Scheme == Uri.UriSchemeHttps ||
                 uri.Scheme == Uri.UriSchemeHttp))
            {
                HinarioWebView.Source = uri;
            }
            else
            {
                throw new InvalidOperationException(
                    "Endereço do hinário inválido.");
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(
                $"Erro ao carregar hinário: {ex}");

            Carregando.IsVisible = false;
            Carregando.IsRunning = false;

            await DisplayAlertAsync(
                "Erro",
                "Não foi possível carregar o hinário.",
                "OK");
        }
    }

    private void HinarioWebView_Navigated(
        object sender, WebNavigatedEventArgs e)
    {
        Carregando.IsVisible = false;
        Carregando.IsRunning = false;
    }
}
