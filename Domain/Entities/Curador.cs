namespace MuseumArchive.Domain.Entities;

public class Curador
{
    public Guid Id { get; }
    public string Nome { get; }
    public string Matricula { get; }
    public string Departamento { get; }

    public Curador(string nome, string matricula, string departamento)
    {
        Id = Guid.NewGuid();
        Nome = string.IsNullOrWhiteSpace(nome) ? throw new ArgumentException("Nome obrigatório.") : nome;
        Matricula = string.IsNullOrWhiteSpace(matricula) ? throw new ArgumentException("Matrícula obrigatória.") : matricula;
        Departamento = string.IsNullOrWhiteSpace(departamento) ? throw new ArgumentException("Departamento obrigatório.") : departamento;
    }

    public override string ToString() => $"{Nome} | Matrícula: {Matricula} | Departamento: {Departamento}";
}
