namespace MuseumArchive.Domain.Entities;

public class LaudoRestauracao
{
    public DateTime DataLaudo { get; }
    public string Restaurador { get; }
    public string ProcedimentoRealizado { get; }
    public string Observacoes { get; }

    public LaudoRestauracao(DateTime dataLaudo, string restaurador, string procedimentoRealizado, string observacoes)
    {
        DataLaudo = dataLaudo;
        Restaurador = string.IsNullOrWhiteSpace(restaurador) ? throw new ArgumentException("Restaurador obrigatório.") : restaurador;
        ProcedimentoRealizado = string.IsNullOrWhiteSpace(procedimentoRealizado)
            ? throw new ArgumentException("Procedimento obrigatório.") : procedimentoRealizado;
        Observacoes = observacoes ?? string.Empty;
    }

    public override string ToString() =>
        $"{DataLaudo:dd/MM/yyyy} | {Restaurador} | {ProcedimentoRealizado} | {Observacoes}";
}
