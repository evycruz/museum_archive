using MuseumArchive.Repositories;
using MuseumArchive.Views;

namespace MuseumArchive;

internal static class Program
{
    private static void Main()
    {
        var repository = new AcervoRepository();
        var view = new ConsoleView(repository);

        Console.WriteLine("Bem-vindo ao sistema MuseumArchive.");
        Console.WriteLine("Os dados ficam em memória e serão perdidos ao encerrar a aplicação.");
        view.Executar();
    }
}
