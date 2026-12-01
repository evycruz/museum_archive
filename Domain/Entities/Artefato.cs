using MuseumArchive.Domain.Enums;
using MuseumArchive.Exceptions;

namespace MuseumArchive.Domain.Entities;

public abstract class Artefato
{
    private readonly List<LaudoRestauracao> laudosRestauracao = new();
    private readonly List<Movimentacao> movimentacoes = new();

    public Guid Id { get; }
    public string NumeroTombamento { get; }
    public string Titulo { get; }
    public DateTime DataAquisicao { get; }
    public StatusArtefato StatusAtual { get; private set; }
    public Curador Responsavel { get; }
    public IReadOnlyCollection<LaudoRestauracao> LaudosRestauracao => laudosRestauracao.AsReadOnly();
    public IReadOnlyCollection<Movimentacao> Movimentacoes => movimentacoes.AsReadOnly();

    protected Artefato(string numeroTombamento, string titulo, DateTime dataAquisicao, Curador responsavel)
    {
        Id = Guid.NewGuid();
        NumeroTombamento = string.IsNullOrWhiteSpace(numeroTombamento)
            ? throw new ArgumentException("Número de tombamento obrigatório.") : numeroTombamento;
        Titulo = string.IsNullOrWhiteSpace(titulo) ? throw new ArgumentException("Título obrigatório.") : titulo;
        DataAquisicao = dataAquisicao;
        Responsavel = responsavel ?? throw new ArgumentNullException(nameof(responsavel));
        StatusAtual = StatusArtefato.EmReservaTecnica;
    }

    public abstract string ObterDescricaoTecnica();

    public void AdicionarLaudo(LaudoRestauracao laudo)
    {
        ArgumentNullException.ThrowIfNull(laudo);
        laudosRestauracao.Add(laudo);

        if (laudosRestauracao.Count > 5)
            laudosRestauracao.RemoveAt(0);
    }

    public bool AlterarStatus(StatusArtefato novoStatus)
    {
        bool transicaoValida = StatusAtual switch
        {
            StatusArtefato.EmReservaTecnica =>
                novoStatus is StatusArtefato.EmExposicao
                    or StatusArtefato.EmEmprestimo
                    or StatusArtefato.EmAnaliseRestauracao,
            StatusArtefato.EmExposicao =>
                novoStatus == StatusArtefato.EmReservaTecnica,
            StatusArtefato.EmEmprestimo =>
                novoStatus == StatusArtefato.EmReservaTecnica,
            StatusArtefato.EmAnaliseRestauracao =>
                novoStatus == StatusArtefato.EmProcessoRestauracao,
            StatusArtefato.EmProcessoRestauracao =>
                novoStatus == StatusArtefato.EmReservaTecnica,
            _ => false
        };

        if (!transicaoValida)
            throw new InvalidStateTransitionException(
                $"Não é permitido alterar de {StatusAtual} para {novoStatus}.");

        StatusAtual = novoStatus;
        return true;
    }

    public void AdicionarMovimentacao(Movimentacao movimentacao)
    {
        ArgumentNullException.ThrowIfNull(movimentacao);
        movimentacoes.Add(movimentacao);
    }

    public override string ToString() =>
        $"{Titulo} | Tombamento: {NumeroTombamento} | Tipo: {GetType().Name} | Status: {StatusAtual} | ID: {Id}";
}
