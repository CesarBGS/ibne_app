
using IBNE.Services;
using Microsoft.Maui.Storage;
using IBNE.Models;

namespace IBNE;

public partial class MainPage : ContentPage
{
    private readonly FirebaseService _firebaseService;
    private bool _carrosselCarregado;
    private bool _carregandoCarrossel;
    private InformacoesApp? _informacoesApp;
    private Task<InformacoesApp>? _carregamentoInfoTask;
    private bool _temporizadorCarrosselIniciado;

    public MainPage(FirebaseService firebaseService)
    {
        InitializeComponent();

        _firebaseService = firebaseService;

        // Exibe as imagens locais imediatamente.
        carousel.ItemsSource = new List<string>
    {
        "img1.png",
        "img2.png",
        "img3.png",
        "img4.png"
    };
    }
    protected override void OnAppearing()
    {
        base.OnAppearing();

        if (!_carrosselCarregado && !_carregandoCarrossel)
            _ = CarregarImagensAsync();

        if (!_temporizadorCarrosselIniciado)
        {
            _temporizadorCarrosselIniciado = true;
            IniciarCarrosselAutomatico();
        }
    }

    private async Task CarregarImagensAsync()
    {
        _carregandoCarrossel = true;

        try
        {
            var info = await ObterInformacoesAppAsync();

            var imagens = new List<string>
        {
            string.IsNullOrWhiteSpace(info.Imagem1Url) ? "img1.png" : info.Imagem1Url,
            string.IsNullOrWhiteSpace(info.Imagem2Url) ? "img2.png" : info.Imagem2Url,
            string.IsNullOrWhiteSpace(info.Imagem3Url) ? "img3.png" : info.Imagem3Url,
            string.IsNullOrWhiteSpace(info.Imagem4Url) ? "img4.png" : info.Imagem4Url
        };

            MainThread.BeginInvokeOnMainThread(() =>
            {
                carousel.ItemsSource = imagens;
                _carrosselCarregado = true;
            });

            Preferences.Default.Set(
                "ultima_sincronizacao",
                info.UltimaAtualizacao);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(
                $"Erro ao carregar carrossel: {ex.Message}");

            MainThread.BeginInvokeOnMainThread(() =>
            {
                carousel.ItemsSource = new List<string>
            {
                "img1.png",
                "img2.png",
                "img3.png",
                "img4.png"
            };

                _carrosselCarregado = true;
            });
        }
        finally
        {
            _carregandoCarrossel = false;
        }
    }

    private async void OnIgrejaClicked(
        object sender, TappedEventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(Views.IgrejaPage));
    }

    private async void OnCultosClicked(
        object sender, TappedEventArgs e)
    {
        try
        {
            await Shell.Current.GoToAsync(nameof(Views.CultosPage));
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync(
                "Erro ao abrir Cultos", ex.ToString(), "OK");
        }
    }

    private async void OnBibliaCliked(
        object sender, TappedEventArgs e)
    {
        try
        {
            await Shell.Current.GoToAsync(nameof(Views.BibliaPage));
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync(
                "Erro ao abrir Bíblia", ex.ToString(), "OK");
        }
    }

    private async void OnContribuaClicked(
        object sender, TappedEventArgs e)
    {
        try
        {
            await Shell.Current.GoToAsync(nameof(Views.ContribuaPage));
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync(
                "Erro ao abrir Contribua", ex.ToString(), "OK");
        }
    }

    private async void OnHinarioClicked(
        object sender, TappedEventArgs e)
    {
        try
        {
            await Shell.Current.GoToAsync(nameof(Views.HinarioPage));
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync(
                "Erro ao abrir Hinário", ex.ToString(), "OK");
        }
    }

    private async void OnEventosClicked(
        object sender, TappedEventArgs e)
    {
        try
        {
            await Shell.Current.GoToAsync(nameof(Views.EventosPage));
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync(
                "Erro ao abrir Eventos", ex.ToString(), "OK");
        }
    }


    private async void OnMenuClicked(object sender, EventArgs e)
    {
        string opcao = await DisplayActionSheetAsync(
            "IBNE App - Informações",
            "Fechar",
            null,
            "Versão do aplicativo",
            "Última atualização dos dados",
            "Avisos e novidades"
        );

        if (string.IsNullOrEmpty(opcao) || opcao == "Fechar")
            return;

        string versaoInstalada = AppInfo.Current.VersionString;

        try
        {
            var info = await ObterInformacoesAppAsync();

            switch (opcao)
            {
                case "Versão do aplicativo":

                    await DisplayAlertAsync(
                        "Versão do aplicativo",
                        $"Versão instalada: {versaoInstalada}\n\n" +
                        "As atualizações são disponibilizadas pela Google Play Store.",
                        "OK"
                    );

                    break;

                case "Última atualização dos dados":

                    string atualizacao =
                        string.IsNullOrWhiteSpace(info.UltimaAtualizacao)
                        ? "Data não informada."
                        : info.UltimaAtualizacao;

                    await DisplayAlertAsync(
                        "Atualização dos dados",
                        atualizacao,
                        "OK"
                    );

                    break;

                case "Avisos e novidades":

                    string aviso = string.IsNullOrWhiteSpace(info.Aviso)
                        ? "Nenhum aviso no momento."
                        : info.Aviso;

                    string novidades =
                        string.IsNullOrWhiteSpace(info.Novidades)
                        ? "Nenhuma novidade cadastrada."
                        : info.Novidades;

                    await DisplayAlertAsync(
                        "IBNE - Avisos e novidades",
                        $"{aviso}\n\nNovidades:\n{novidades}",
                        "OK"
                    );

                    break;
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(
                $"Erro ao consultar informações do aplicativo: {ex}");

            await DisplayAlertAsync(
                "Sem conexão",
                "Não foi possível consultar as informações na nuvem. Verifique sua conexão.",
                "OK"
            );
        }
    }


    private Task<InformacoesApp> ObterInformacoesAppAsync()
    {
        if (_informacoesApp != null)
            return Task.FromResult(_informacoesApp);

        return _carregamentoInfoTask ??= CarregarInformacoesAppAsync();
    }

    private async Task<InformacoesApp> CarregarInformacoesAppAsync()
    {
        try
        {
            _informacoesApp = await _firebaseService.GetInformacoesAppAsync();
            return _informacoesApp;
        }
        finally
        {
            _carregamentoInfoTask = null;
        }
    }
    private async void OnSaibaMaisClicked(
    object sender, TappedEventArgs e)
    {
        try
        {
            string url = await _firebaseService.GetSaibaMaisUrlAsync();

            if (Uri.TryCreate(url, UriKind.Absolute, out var uri) &&
                (uri.Scheme == Uri.UriSchemeHttps ||
                 uri.Scheme == Uri.UriSchemeHttp))
            {
                await Launcher.Default.OpenAsync(uri);
            }
            else
            {
                await DisplayAlertAsync(
                    "Saiba mais",
                    "O link ainda não foi configurado.",
                    "OK");
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex);

            await DisplayAlertAsync(
                "Erro",
                "Não foi possível abrir o link. Verifique sua conexão.",
                "OK");
        }
    }
    private void IniciarCarrosselAutomatico()
    {
        Dispatcher.StartTimer(
            TimeSpan.FromSeconds(5),
            () =>
            {
                if (!_carrosselCarregado ||
                    carousel.ItemsSource is not System.Collections.ICollection itens ||
                    itens.Count == 0)
                {
                    return true;
                }

                int proximoIndice = carousel.Position + 1;

                if (proximoIndice >= itens.Count)
                    proximoIndice = 0;

                carousel.Position = proximoIndice;

                return true;
            });
    }
}