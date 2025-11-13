namespace PraticandoConceitos;

public class Apresentacao
{
    public static string BoasVindas()
    {
        Console.WriteLine("Olá, tudo bem com voce, antes de começarmos, digite o seu nome: "); 
        string Nome = Console.ReadLine();
        Console.WriteLine("Agora digite seu sobrenome: ");
        string Sobrenome = Console.ReadLine();
        Console.Clear();
        string NomeSobrenome = Nome + " " + Sobrenome;
        Console.WriteLine($"Olá, {NomeSobrenome}! Seja muito bem-vindo!");
        
        
        return NomeSobrenome;
    }
    
}