
using IBNE.Models;
using IBNE.Services;
using Microsoft.Maui.Controls.Shapes;
using System.Globalization;

namespace IBNE.Views;

public partial class EventosPage : ContentPage
{
    private readonly FirebaseService _firebaseService;

    public EventosPage(FirebaseService firebaseService)
    {
        InitializeComponent();
        _firebaseService = firebaseService;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await CarregarEventosAsync();
    }

    private async Task CarregarEventosAsync()
    {
        try
        {
            ListaEventos.Children.Clear();
            MensagemLabel.Text = "Carregando eventos...";

            List<Evento> eventos =
                await _firebaseService.GetEventosAsync();

            ListaEventos.Children.Clear();

            if (eventos.Count == 0)
            {
                MensagemLabel.Text =
                    "Nenhum evento disponível no momento.";
                return;
            }

            foreach (Evento evento in eventos)
            {
                ListaEventos.Children.Add(
                    CriarCardEvento(evento));
            }

            MensagemLabel.Text = string.Empty;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(
                $"Erro ao carregar eventos: {ex}");

            MensagemLabel.Text =
                $"Erro ao carregar eventos: {ex.Message}";
        }
    }

    private View CriarCardEvento(Evento evento)
    {
        var conteudo = new VerticalStackLayout
        {
            Spacing = 10
        };

        // Imagem opcional
        if (Uri.TryCreate(
            evento.ImagemUrl,
            UriKind.Absolute,
            out var imagemUri))
        {
            var imagem = new Image
            {
                Source = ImageSource.FromUri(imagemUri),
                HeightRequest = 180,
                Aspect = Aspect.AspectFill
            };

            conteudo.Children.Add(imagem);
        }

        // Título
        conteudo.Children.Add(new Label
        {
            Text = evento.Titulo,
            FontSize = 20,
            FontAttributes = FontAttributes.Bold,
            TextColor = Color.FromArgb("#0B3048")
        });

        // Data e horário
        string dataFormatada = evento.Data;

        if (DateTime.TryParseExact(
            evento.Data,
            "yyyy-MM-dd",
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out DateTime data))
        {
            dataFormatada = data.ToString("dd/MM/yyyy");
        }

        conteudo.Children.Add(new Label
        {
            Text = $"📅 {dataFormatada}  •  🕒 {evento.Horario}",
            FontSize = 14,
            TextColor = Color.FromArgb("#1684B9")
        });

        // Local
        if (!string.IsNullOrWhiteSpace(evento.Local))
        {
            conteudo.Children.Add(new Label
            {
                Text = $"📍 {evento.Local}",
                FontSize = 14,
                TextColor = Color.FromArgb("#555555")
            });
        }

        // Responsáveis
        if (evento.Responsaveis.Count > 0)
        {
            conteudo.Children.Add(new Label
            {
                Text = $"Responsáveis: {string.Join(", ", evento.Responsaveis)}",
                FontSize = 14,
                TextColor = Color.FromArgb("#555555")
            });
        }

        // Descrição opcional
        if (!string.IsNullOrWhiteSpace(evento.Descricao))
        {
            conteudo.Children.Add(new Label
            {
                Text = evento.Descricao,
                FontSize = 14,
                TextColor = Color.FromArgb("#666666"),
                LineBreakMode = LineBreakMode.WordWrap
            });
        }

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
}
