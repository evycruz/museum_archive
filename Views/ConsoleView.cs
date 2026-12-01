using MuseumArchive.Domain.Entities;
using MuseumArchive.Domain.Enums;
using MuseumArchive.Exceptions;
using MuseumArchive.Repositories;

namespace MuseumArchive.Views;

public class ConsoleView
{
    private readonly AcervoRepository repository;

    public ConsoleView(AcervoRepository repository) => this.repository = repository;

    public void Executar()
    {
        bool continuar = true;
        while (continuar)
        {
            Console.WriteLine("\n========== MUSEUM ARCHIVE ==========");
            Console.WriteLine("1 - Cadastrar artefato");
            Console.WriteLine("2 - Consultar artefato por ID");
            Console.WriteLine("3 - Listar todos os artefatos");
            Console.WriteLine("4 - Alterar status");
            Console.WriteLine("5 - Adicionar laudo de restauração");
            Console.WriteLine("6 - Registrar movimentação");
            Console.WriteLine("7 - Remover artefato");
            Console.WriteLine("8 - Relatório estatístico");
            Console.WriteLine("0 - Sair");
            Console.Write("Escolha: ");

            switch (Console.ReadLine())
            {
                case "1": Cadastrar(); break;
                case "2": Consultar(); break;
                case "3": Listar(); break;
                case "4": AlterarStatus(); break;
                case "5": AdicionarLaudo(); break;
                case "6": RegistrarMovimentacao(); break;
                case "7": Remover(); break;
                case "8": Console.WriteLine(repository.GerarRelatorioEstatistico()); break;
                case "0": continuar = false; break;
                default: Console.WriteLine("Opção inválida."); break;
            }
        }
        Console.WriteLine("Aplicação encerrada.");
    }

    private void Cadastrar()
    {
        try
        {
            Console.WriteLine("\nTipo: 1-Pintura | 2-Arqueologia | 3-Paleontologia");
            string tipo = LerObrigatorio("Tipo: ");
            string tombamento = LerObrigatorio("Número de tombamento: ");
            string titulo = LerObrigatorio("Título: ");
            DateTime aquisicao = LerData("Data de aquisição (dd/MM/aaaa): ");

            Console.WriteLine("-- Dados do curador --");
            var curador = new Curador(
                LerObrigatorio("Nome: "),
                LerObrigatorio("Matrícula: "),
                LerObrigatorio("Departamento: "));

            Artefato novoArtefato = tipo switch
            {
                "1" => new Pintura(tombamento, titulo, aquisicao, curador,
                    LerObrigatorio("Técnica: "), LerObrigatorio("Suporte: ")),
                "2" => new Arqueologia(tombamento, titulo, aquisicao, curador,
                    LerObrigatorio("Sítio de escavação: "), LerObrigatorio("Cultura associada: ")),
                "3" => new Paleontologia(tombamento, titulo, aquisicao, curador,
                    LerObrigatorio("Era geológica: "), LerObrigatorio("Formação rochosa: ")),
                _ => throw new ArgumentException("Tipo de artefato inválido.")
            };

            repository.Adicionar(novoArtefato);
            Console.WriteLine("Artefato cadastrado com sucesso.");
            Console.WriteLine($"ID gerado: {novoArtefato.Id}");
            Console.WriteLine($"Status inicial: {novoArtefato.StatusAtual}");
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
        {
            Console.WriteLine($"Não foi possível cadastrar: {ex.Message}");
        }
    }

    private void Consultar()
    {
        Guid id = LerGuid("Informe o ID: ");
        Artefato? artefato = repository.ObterPorId(id);

        if (artefato is null)
        {
            Console.WriteLine("Artefato não localizado.");
            return;
        }

        ExibirDetalhes(artefato);
    }

    private void Listar()
    {
        List<Artefato> itens = repository.ListarTodos();
        if (itens.Count == 0)
        {
            Console.WriteLine("Nenhum artefato cadastrado.");
            return;
        }

        foreach (Artefato artefato in itens)
            Console.WriteLine(artefato);
    }

    private void ExibirDetalhes(Artefato artefato)
    {
        Console.WriteLine("\n---------- DETALHES ----------");
        Console.WriteLine($"ID: {artefato.Id}");
        Console.WriteLine($"Tombamento: {artefato.NumeroTombamento}");
        Console.WriteLine($"Título: {artefato.Titulo}");
        Console.WriteLine($"Aquisição: {artefato.DataAquisicao:dd/MM/yyyy}");
        Console.WriteLine($"Status: {artefato.StatusAtual}");
        Console.WriteLine($"Curador: {artefato.Responsavel}");
        Console.WriteLine($"Descrição técnica: {artefato.ObterDescricaoTecnica()}");

        Console.WriteLine($"Laudos ({artefato.LaudosRestauracao.Count}):");
        foreach (LaudoRestauracao laudo in artefato.LaudosRestauracao)
            Console.WriteLine($" - {laudo}");

        Console.WriteLine($"Movimentações ({artefato.Movimentacoes.Count}):");
        foreach (Movimentacao mov in artefato.Movimentacoes)
            Console.WriteLine($" - {mov}");
    }

    private void AlterarStatus()
    {
        Artefato? artefato = BuscarArtefato();
        if (artefato is null) return;

        Console.WriteLine("Status disponíveis:");
        foreach (StatusArtefato status in Enum.GetValues<StatusArtefato>())
            Console.WriteLine($"{(int)status} - {status}");

        if (!int.TryParse(LerObrigatorio("Novo status (número): "), out int opcao) ||
            !Enum.IsDefined(typeof(StatusArtefato), opcao))
        {
            Console.WriteLine("Status inválido.");
            return;
        }

        try
        {
            artefato.AlterarStatus((StatusArtefato)opcao);
            Console.WriteLine($"Status alterado para {artefato.StatusAtual}.");
        }
        catch (InvalidStateTransitionException ex)
        {
            Console.WriteLine($"Transição de status não permitida: {ex.Message}");
        }
    }

    private void AdicionarLaudo()
    {
        Artefato? artefato = BuscarArtefato();
        if (artefato is null) return;

        var laudo = new LaudoRestauracao(
            LerData("Data do laudo (dd/MM/aaaa): "),
            LerObrigatorio("Nome do restaurador: "),
            LerObrigatorio("Procedimento realizado: "),
            Console.ReadLine() ?? string.Empty);

        try
        {
            artefato.AlterarStatus(StatusArtefato.EmProcessoRestauracao);
            artefato.AdicionarLaudo(laudo);
            Console.WriteLine("Laudo adicionado com sucesso. São mantidos no máximo cinco laudos.");
        }
        catch (InvalidStateTransitionException ex)
        {
            Console.WriteLine($"Transição de status não permitida: {ex.Message}");
        }
    }

    private void RegistrarMovimentacao()
    {
        Artefato? artefato = BuscarArtefato();
        if (artefato is null) return;

        var movimentacao = new Movimentacao(
            LerObrigatorio("Origem: "),
            LerObrigatorio("Destino: "),
            LerData("Data do movimento (dd/MM/aaaa): "),
            LerObrigatorio("Responsável pelo transporte: "));

        artefato.AdicionarMovimentacao(movimentacao);
        Console.WriteLine("Movimentação registrada.");
    }

    private void Remover()
    {
        Guid id = LerGuid("Informe o ID do artefato que deseja remover: ");
        if (repository.Remover(id))
            Console.WriteLine("Artefato removido com sucesso.");
        else
            Console.WriteLine("Artefato não encontrado para remoção.");
    }

    private Artefato? BuscarArtefato()
    {
        Guid id = LerGuid("Informe o ID do artefato: ");
        Artefato? artefato = repository.ObterPorId(id);
        if (artefato is null)
            Console.WriteLine("Artefato não localizado.");
        return artefato;
    }

    private static string LerObrigatorio(string mensagem)
    {
        while (true)
        {
            Console.Write(mensagem);
            string? valor = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(valor))
                return valor.Trim();
            Console.WriteLine("Este campo é obrigatório.");
        }
    }

    private static DateTime LerData(string mensagem)
    {
        while (true)
        {
            Console.Write(mensagem);
            if (DateTime.TryParseExact(Console.ReadLine(), "dd/MM/yyyy",
                System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None, out DateTime data))
                return data;
            Console.WriteLine("Data inválida. Use dd/MM/aaaa.");
        }
    }

    private static Guid LerGuid(string mensagem)
    {
        while (true)
        {
            Console.Write(mensagem);
            if (Guid.TryParse(Console.ReadLine(), out Guid id))
                return id;
            Console.WriteLine("ID inválido. Informe o GUID completo exibido no cadastro/listagem.");
        }
    }
}
