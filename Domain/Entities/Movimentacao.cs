namespace MuseumArchive.Domain.Entities;

public class Movimentacao
{
    public string Origem { get; }
    public string Destino { get; }
    public DateTime DataMovimento { get; }
    public string ResponsavelTransporte { get; }

    public Movimentacao(string origem, string destino, DateTime dataMovimento, string responsavelTransporte)
    {
        Origem = string.IsNullOrWhiteSpace(origem) ? throw new ArgumentException("Origem obrigatória.") : origem;
        Destino = string.IsNullOrWhiteSpace(destino) ? throw new ArgumentException("Destino obrigatório.") : destino;
        DataMovimento = dataMovimento;
        ResponsavelTransporte = string.IsNullOrWhiteSpace(responsavelTransporte)
            ? throw new ArgumentException("Responsável pelo transporte obrigatório.") : responsavelTransporte;
    }

    public override string ToString() =>
        $"{DataMovimento:dd/MM/yyyy} | {Origem} -> {Destino} | Transporte: {ResponsavelTransporte}";
}
