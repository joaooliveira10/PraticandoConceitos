namespace PraticandoConceitos;

public class Calendario
{
    public void ExibirCalendario()
    {
        Console.WriteLine("=== CALENDÁRIO ===");
        Console.WriteLine("Qual formato de data você gostaria de ver?");
        Console.WriteLine("1 - Formato completo");
        Console.WriteLine("2 - Apenas a data (dd/MM/yyyy)");
        Console.WriteLine("3 - Apenas a hora (24h)");
        Console.WriteLine("4 - Data com mês por extenso");
        Console.Write("Escolha a operação: ");

        if (!int.TryParse(Console.ReadLine(), out int escolha) || escolha < 1 || escolha > 4)
        {
            Console.WriteLine("Escolha inválida!");
            return;
        }
        
        string resultado = FormatarData(escolha);
        Console.WriteLine($"Resultado: {resultado}");
    }

    private string FormatarData(int formato)
    {
        return formato switch
        {
            1 => DateTime.Now.ToString("F"),
            2 => DateTime.Now.ToString("dd/MM/yyyy"),
            3 => DateTime.Now.ToString("HH:mm:ss"),
            4 => DateTime.Now.ToString("dd 'de' MMMM 'de' yyyy"),
            _ => string.Empty
        };
    }
}