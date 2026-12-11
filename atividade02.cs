
class Programa
{
    static void Main()
    {
        string nome;
        int nascimento, idade;

        Console.Write("Seu nome: ");
        nome = Console.ReadLine();

        Console.Write("Ano de nascimento: ");
        nascimento = int.Parse(Console.ReadLine());

        idade = 2026 - nascimento;

        Console.WriteLine($"Olá, {nome}! Você faz {idade} anos em 2026.");
    }
}