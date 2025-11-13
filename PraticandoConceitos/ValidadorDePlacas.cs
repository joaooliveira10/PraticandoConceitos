namespace PraticandoConceitos;

public class ValidadorDePlacas
{
    public static string ValidarPlaca()
    {
        Console.WriteLine("=== VALIDADOR DE PLACAS ===");
        Console.Write("Digite a placa do veículo (formato ABC-1234): ");
        string placa = Console.ReadLine();
        
        if (string.IsNullOrWhiteSpace(placa))
        {
            Console.WriteLine("Placa inválida!");
            return string.Empty;
        }

        string padraoPlaca = @"^[A-Z a-z]{3}-\d{4}$";
        if (System.Text.RegularExpressions.Regex.IsMatch(placa, padraoPlaca))
        {
            Console.WriteLine("Placa válida!");
            Console.WriteLine("Verdadeiro");
        }
        else
        {
            Console.WriteLine("Placa inválida!");
            Console.WriteLine("Falso");
        }

        return placa;
    }
}