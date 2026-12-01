namespace MuseumArchive.Domain.Entities;

public class Paleontologia : Artefato
{
    public string EraGeologica { get; }
    public string FormacaoRochosa { get; }

    public Paleontologia(string numeroTombamento, string titulo, DateTime dataAquisicao,
        Curador responsavel, string eraGeologica, string formacaoRochosa)
        : base(numeroTombamento, titulo, dataAquisicao, responsavel)
    {
        EraGeologica = string.IsNullOrWhiteSpace(eraGeologica)
            ? throw new ArgumentException("Era geológica obrigatória.") : eraGeologica;
        FormacaoRochosa = string.IsNullOrWhiteSpace(formacaoRochosa)
            ? throw new ArgumentException("Formação rochosa obrigatória.") : formacaoRochosa;
    }

    public override string ObterDescricaoTecnica() =>
        $"Paleontologia: era geológica {EraGeologica}; formação rochosa {FormacaoRochosa}.";
}
