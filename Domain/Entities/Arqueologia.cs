namespace MuseumArchive.Domain.Entities;

public class Arqueologia : Artefato
{
    public string SitioEscavacao { get; }
    public string CulturaAssociada { get; }

    public Arqueologia(string numeroTombamento, string titulo, DateTime dataAquisicao,
        Curador responsavel, string sitioEscavacao, string culturaAssociada)
        : base(numeroTombamento, titulo, dataAquisicao, responsavel)
    {
        SitioEscavacao = string.IsNullOrWhiteSpace(sitioEscavacao)
            ? throw new ArgumentException("Sítio de escavação obrigatório.") : sitioEscavacao;
        CulturaAssociada = string.IsNullOrWhiteSpace(culturaAssociada)
            ? throw new ArgumentException("Cultura associada obrigatória.") : culturaAssociada;
    }

    public override string ObterDescricaoTecnica() =>
        $"Arqueologia: sítio de escavação {SitioEscavacao}; cultura associada {CulturaAssociada}.";
}
