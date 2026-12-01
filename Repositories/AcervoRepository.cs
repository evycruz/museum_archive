using MuseumArchive.Domain.Entities;

namespace MuseumArchive.Repositories;

public class AcervoRepository
{
    private readonly List<Artefato> artefatos = new();
    
    public void Adicionar(Artefato artefato)
    {
        ArgumentNullException.ThrowIfNull(artefato);

        foreach (Artefato item in artefatos)
        {
            if (item.Id == artefato.Id)
                throw new InvalidOperationException("Já existe um artefato com esse ID.");
            if (item.NumeroTombamento.Equals(artefato.NumeroTombamento, StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("Já existe um artefato com esse número de tombamento.");
        }

        artefatos.Add(artefato);
    }

    public Artefato? ObterPorId(Guid id)
    {
        foreach (Artefato artefato in artefatos)
        {
            if (artefato.Id == id)
                return artefato;
        }
        return null;
    }

    public bool Remover(Guid id)
    {
        Artefato? encontrado = null;
        int indice = -1;

        int atual = 0;
        foreach (Artefato artefato in artefatos)
        {
            if (artefato.Id == id)
            {
                encontrado = artefato;
                indice = atual;
                break;
            }
            atual++;
        }

        if (encontrado is null || indice < 0)
            return false;

        artefatos.RemoveAt(indice);
        return true;
    }

    public List<Artefato> ListarTodos() => new(artefatos);

    public string GerarRelatorioEstatistico()
    {
        int totalPinturas = 0;
        int totalArqueologia = 0;
        int totalPaleontologia = 0;
        int artefatosRestauradosUltimos12Meses = 0;
        int totalMovimentacoes = 0;
        DateTime limite = DateTime.Today.AddMonths(-12);

        foreach (Artefato artefato in artefatos)
        {
            if (artefato is Pintura)
                totalPinturas++;
            else if (artefato is Arqueologia)
                totalArqueologia++;
            else if (artefato is Paleontologia)
                totalPaleontologia++;

            bool teveLaudoRecente = false;
            foreach (LaudoRestauracao laudo in artefato.LaudosRestauracao)
            {
                if (laudo.DataLaudo.Date >= limite && laudo.DataLaudo.Date <= DateTime.Today)
                    teveLaudoRecente = true;
            }

            if (teveLaudoRecente)
                artefatosRestauradosUltimos12Meses++;

            totalMovimentacoes += artefato.Movimentacoes.Count;
        }

        int totalArtefatos = artefatos.Count;
        double mediaMovimentacoes = totalArtefatos == 0
            ? 0
            : (double)totalMovimentacoes / totalArtefatos;

        return
            "========== RELATÓRIO ESTATÍSTICO DO ACERVO ==========\n" +
            $"Total de artefatos: {totalArtefatos}\n" +
            $"Pinturas: {totalPinturas}\n" +
            $"Arqueologia: {totalArqueologia}\n" +
            $"Paleontologia: {totalPaleontologia}\n" +
            $"Artefatos com restauração nos últimos 12 meses: {artefatosRestauradosUltimos12Meses}\n" +
            $"Total de movimentações: {totalMovimentacoes}\n" +
            $"Média manual de movimentações por artefato: {mediaMovimentacoes:F2}\n" +
            "====================================================";
    }
}
