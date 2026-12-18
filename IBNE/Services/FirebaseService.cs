
using System.Text.Json;
using Microsoft.Maui.Storage;
using IBNE.Models;
using Microsoft.Maui.Controls;

namespace IBNE.Services;

public class FirebaseService
{
    private const string ProjectId = "ibne-app-7788d";
    private const string ApiKey = "SUA_API_KEY_ATUAL";

    private const string CacheKey = "igreja_institucional";

    private readonly HttpClient _httpClient;

    public FirebaseService(HttpClient httpClient)
    {
        _httpClient = httpClient;   
    }

    public async Task<IgrejaInfo> GetIgrejaAsync()
    {
        string url =
            $"https://firestore.googleapis.com/v1/projects/{ProjectId}/databases/(default)/documents/igreja/institucional?key={ApiKey}";

        try
        {
            using var timeout = new CancellationTokenSource(
                TimeSpan.FromSeconds(8));

            using var response = await _httpClient.GetAsync(
                url, timeout.Token);

            response.EnsureSuccessStatusCode();

            using var json = JsonDocument.Parse(
                await response.Content.ReadAsStringAsync(
                    timeout.Token));

            var fields = json.RootElement.GetProperty("fields");

            var igreja = new IgrejaInfo
            {
                Nome = GetString(fields, "nome"),
                Cidade = GetString(fields, "cidade"),
                Descricao = GetString(fields, "descricao"),
                Endereco = GetString(fields, "endereco"),
                Telefone = GetString(fields, "telefone"),
                ImagemUrl = GetString(fields, "imagemUrl"),
                InstagramUrl = GetString(fields, "instagramUrl"),
                YoutubeUrl = GetString(fields, "youtubeUrl"),
                FacebookUrl = GetString(fields, "facebookUrl"),
                MapsUrl = GetString(fields, "mapsUrl")
            };

            // Salva os dados mais recentes no celular.
            string dadosJson = JsonSerializer.Serialize(igreja);

            Preferences.Default.Set(CacheKey, dadosJson);

            return igreja;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(
                $"Erro ao consultar Firebase: {ex.Message}");

            // Tenta recuperar os dados salvos anteriormente.
            string dadosSalvos = Preferences.Default.Get(
                CacheKey, string.Empty);

            if (!string.IsNullOrWhiteSpace(dadosSalvos))
            {
                var igrejaSalva =
                    JsonSerializer.Deserialize<IgrejaInfo>(dadosSalvos);

                if (igrejaSalva != null)
                    return igrejaSalva;
            }

            throw new InvalidOperationException(
                "Não foi possível carregar os dados. Verifique sua conexão ou tente novamente quando houver internet.",
                ex);
        }
    }

    private static string GetString(JsonElement fields, string name)
    {
        if (fields.TryGetProperty(name, out var field) &&
            field.TryGetProperty("stringValue", out var value))
        {
            return value.GetString() ?? string.Empty;
        }

        return string.Empty;
    }



    public async Task<List<Culto>> GetCultosAsync()
    {
        string url =
            $"https://firestore.googleapis.com/v1/projects/{ProjectId}/databases/(default)/documents/cultos?pageSize=100&key={ApiKey}";

        try
        {
            using var timeout = new CancellationTokenSource(
                TimeSpan.FromSeconds(8));

            using var response = await _httpClient.GetAsync(
                url, timeout.Token);

            response.EnsureSuccessStatusCode();

            using var json = JsonDocument.Parse(
                await response.Content.ReadAsStringAsync(timeout.Token));

            var cultos = new List<Culto>();

            if (json.RootElement.TryGetProperty(
                "documents", out var documents))
            {
                foreach (var document in documents.EnumerateArray())
                {
                    var fields = document.GetProperty("fields");

                    cultos.Add(new Culto
                    {
                        Nome = GetString(fields, "nome"),
                        Dia = GetString(fields, "dia"),
                        Horario = GetString(fields, "horario"),
                        Descricao = GetString(fields, "descricao")
                    });
                }
            }

            // Salva a programação no celular.
            string dadosJson = JsonSerializer.Serialize(cultos);

            Preferences.Default.Set("cultos_cache", dadosJson);

            return cultos;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(
                $"Erro ao consultar cultos: {ex.Message}");

            // Recupera a última programação salva.
            string dadosSalvos = Preferences.Default.Get(
                "cultos_cache", string.Empty);

            if (!string.IsNullOrWhiteSpace(dadosSalvos))
            {
                var cultosSalvos =
                    JsonSerializer.Deserialize<List<Culto>>(dadosSalvos);

                if (cultosSalvos != null)
                    return cultosSalvos;
            }

            throw new InvalidOperationException(
                "Não foi possível carregar a programação dos cultos.",
                ex);
        }
    }
    public async Task<string> GetBibliaUrlAsync()
    {
        string url =
            $"https://firestore.googleapis.com/v1/projects/{ProjectId}/databases/(default)/documents/configuracoes/biblia?key={ApiKey}";

        using var response = await _httpClient.GetAsync(url);
        response.EnsureSuccessStatusCode();

        using var json = JsonDocument.Parse(
            await response.Content.ReadAsStringAsync());

        var fields = json.RootElement.GetProperty("fields");

        return GetString(fields, "url");
    }
    public async Task<string> GetHinarioUrlAsync()
    {
        string url =
            $"https://firestore.googleapis.com/v1/projects/{ProjectId}/databases/(default)/documents/configuracoes/hinario?key={ApiKey}";

        using var response = await _httpClient.GetAsync(url);
        response.EnsureSuccessStatusCode();

        using var json = JsonDocument.Parse(
            await response.Content.ReadAsStringAsync());

        var fields = json.RootElement.GetProperty("fields");

        return GetString(fields, "url");
    }

    public async Task<ContribuicaoInfo> GetContribuicaoAsync()
    {
        string url =
            $"https://firestore.googleapis.com/v1/projects/{ProjectId}/databases/(default)/documents/configuracoes/contribua?key={ApiKey}";

        using var response = await _httpClient.GetAsync(url);
        response.EnsureSuccessStatusCode();

        using var json = JsonDocument.Parse(
            await response.Content.ReadAsStringAsync());

        var fields = json.RootElement.GetProperty("fields");

        return new ContribuicaoInfo
        {
            ChavePix = GetString(fields, "chavePix"),
            TipoChave = GetString(fields, "tipoChave"),
            NomeRecebedor = GetString(fields, "nomeRecebedor"),
            QrCodeUrl = GetString(fields, "qrCodeUrl")
        };
    }


    public async Task<List<Evento>> GetEventosAsync()
    {
        string url =
            $"https://firestore.googleapis.com/v1/projects/{ProjectId}/databases/(default)/documents:runQuery?key={ApiKey}";

        var consulta = new
        {
            structuredQuery = new
            {
                from = new[]
                {
                new { collectionId = "eventos" }
            },
                where = new
                {
                    fieldFilter = new
                    {
                        field = new { fieldPath = "ativo" },
                        op = "EQUAL",
                        value = new { booleanValue = true }
                    }
                }
            }
        };

        var conteudo = JsonSerializer.Serialize(consulta);

        using var request = new StringContent(
            conteudo,
            System.Text.Encoding.UTF8,
            "application/json");

        using var response = await _httpClient.PostAsync(url, request);
        response.EnsureSuccessStatusCode();

        using var json = JsonDocument.Parse(
            await response.Content.ReadAsStringAsync());

        var eventos = new List<Evento>();

        foreach (var item in json.RootElement.EnumerateArray())
        {
            if (!item.TryGetProperty("document", out var document))
                continue;

            var fields = document.GetProperty("fields");

            var evento = new Evento
            {
                Titulo = GetString(fields, "titulo"),
                Data = GetString(fields, "data"),
                Local = GetString(fields, "local"),
                Horario = GetString(fields, "horario"),
                Responsaveis = GetStringArray(fields, "responsaveis"),
                ImagemUrl = GetString(fields, "imagemUrl"),
                Descricao = GetString(fields, "descricao"),
                Ativo = GetBoolean(fields, "ativo")
            };

            eventos.Add(evento);
        }

        return eventos
            .OrderBy(e => e.Data)
            .ToList();
    }


    private static List<string> GetStringArray(
        JsonElement fields, string name)
    {
        var resultado = new List<string>();

        if (fields.TryGetProperty(name, out var field) &&
            field.TryGetProperty("arrayValue", out var array) &&
            array.TryGetProperty("values", out var values))
        {
            foreach (var item in values.EnumerateArray())
            {
                if (item.TryGetProperty("stringValue", out var value))
                {
                    string? texto = value.GetString();

                    if (!string.IsNullOrWhiteSpace(texto))
                        resultado.Add(texto);
                }
            }
        }

        return resultado;
    }

    private static bool GetBoolean(
        JsonElement fields, string name)
    {
        return fields.TryGetProperty(name, out var field) &&
               field.TryGetProperty("booleanValue", out var value) &&
               value.GetBoolean();
    }


    public async Task<InformacoesApp> GetInformacoesAppAsync()
    {
        const string cacheKey = "informacoes_app_cache";

        string url =
            $"https://firestore.googleapis.com/v1/projects/{ProjectId}/databases/(default)/documents/configuracoes/app?key={ApiKey}";

        try
        {
            using var timeout = new CancellationTokenSource(
                TimeSpan.FromSeconds(5));

            using var response = await _httpClient.GetAsync(
                url, timeout.Token);

            response.EnsureSuccessStatusCode();

            using var json = JsonDocument.Parse(
                await response.Content.ReadAsStringAsync(timeout.Token));

            var fields = json.RootElement.GetProperty("fields");

            var info = new InformacoesApp
            {
                VersaoAtual = GetString(fields, "versaoAtual"),
                VersaoMinima = GetString(fields, "versaoMinima"),
                UrlDownloadAndroid = GetString(fields, "urlDownloadAndroid"),
                MensagemAtualizacao = GetString(fields, "mensagemAtualizacao"),

                UltimaAtualizacao = GetTimestamp(fields, "ultimaAtualizacao"),

                Aviso = GetString(fields, "aviso"),
                Novidades = GetString(fields, "novidades"),

                Imagem1Url = GetString(fields, "imagem1Url"),
                Imagem2Url = GetString(fields, "imagem2Url"),
                Imagem3Url = GetString(fields, "imagem3Url"),
                Imagem4Url = GetString(fields, "imagem4Url")
            };

            Preferences.Default.Set(
                cacheKey,
                JsonSerializer.Serialize(info));

            return info;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(
                $"Erro ao buscar informações do app: {ex}");

            string cache = Preferences.Default.Get(
                cacheKey, string.Empty);

            if (!string.IsNullOrWhiteSpace(cache))
            {
                var infoSalva =
                    JsonSerializer.Deserialize<InformacoesApp>(cache);

                if (infoSalva != null)
                    return infoSalva;
            }

            throw;
        }
    }
    private static string GetTimestamp(JsonElement fields, string name)
    {
        if (fields.TryGetProperty(name, out var field) &&
            field.TryGetProperty("timestampValue", out var value))
        {
            return value.GetString() ?? string.Empty;
        }

        return string.Empty;
    }
    public async Task<string> GetSaibaMaisUrlAsync()
    {
        string url =
            $"https://firestore.googleapis.com/v1/projects/{ProjectId}/databases/(default)/documents/configuracoes/saibaMais?key={ApiKey}";

        using var response = await _httpClient.GetAsync(url);

        string conteudo = await response.Content.ReadAsStringAsync();

        response.EnsureSuccessStatusCode();

        using var json = JsonDocument.Parse(conteudo);

        if (!json.RootElement.TryGetProperty("fields", out var fields))
            throw new Exception("O documento não possui campos.");

        if (!fields.TryGetProperty("url", out var campoUrl))
            throw new Exception("O campo 'url' não existe no documento.");

        if (!campoUrl.TryGetProperty("stringValue", out var valor))
            throw new Exception("O campo 'url' não está configurado como String.");

        return valor.GetString() ?? "";
    }

}
