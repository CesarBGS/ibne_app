using IBNE.Services;

namespace IBNE.Views;

public partial class BibliaPage : ContentPage
{
    private readonly FirebaseService _firebaseService;

    public BibliaPage(FirebaseService firebaseService)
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
            string url = await _firebaseService.GetBibliaUrlAsync();

            if (Uri.TryCreate(url, UriKind.Absolute, out var uri) &&
                (uri.Scheme == Uri.UriSchemeHttps ||
                 uri.Scheme == Uri.UriSchemeHttp))
            {
                BibliaWebView.Source = uri;
            }
            else
            {
                throw new InvalidOperationException("Endereço da Bíblia inválido.");
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(
                $"Erro ao carregar Bíblia: {ex}");

            Carregando.IsVisible = false;
            Carregando.IsRunning = false;

            await DisplayAlertAsync(
                "Erro",
                "Não foi possível carregar a Bíblia. Verifique sua conexão.",
                "OK");
        }
    }

    private void BibliaWebView_Navigated(
        object sender, WebNavigatedEventArgs e)
    {
        Carregando.IsVisible = false;
        Carregando.IsRunning = false;
    }
}