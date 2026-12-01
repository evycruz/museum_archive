namespace MuseumArchive.Domain.Entities;

public class Pintura : Artefato
{
    public string Tecnica { get; }
    public string Suporte { get; }

    public Pintura(string numeroTombamento, string titulo, DateTime dataAquisicao,
        Curador responsavel, string tecnica, string suporte)
        : base(numeroTombamento, titulo, dataAquisicao, responsavel)
    {
        Tecnica = string.IsNullOrWhiteSpace(tecnica) ? throw new ArgumentException("Técnica obrigatória.") : tecnica;
        Suporte = string.IsNullOrWhiteSpace(suporte) ? throw new ArgumentException("Suporte obrigatório.") : suporte;
    }

    public override string ObterDescricaoTecnica() =>
        $"Pintura: técnica {Tecnica}; suporte {Suporte}.";
}
