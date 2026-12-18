namespace IBNE.Models;

public class Evento
{
    public string Titulo { get; set; } = string.Empty;
    public string Data { get; set; } = string.Empty;
    public string Local { get; set; } = string.Empty;
    public string Horario { get; set; } = string.Empty;
    public List<string> Responsaveis { get; set; } = new();
    public string ImagemUrl { get; set; } = string.Empty;
    public string Descricao { get; set; } = string.Empty;
    public bool Ativo { get; set; }
}