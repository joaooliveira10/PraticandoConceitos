namespace PraticandoConceitos;

public class Calculadora
{
    public double Somar(double n1, double n2) => n1 + n2;
    public double Subtrair(double n1, double n2) => n1 - n2;
    public double Multiplicar(double n1, double n2) => n1 * n2;
    public double Dividir(double n1, double n2) => n2 != 0 ? n1 / n2 : throw new DivideByZeroException();
    public double CalcularMedia(double n1, double n2) => (n1 + n2) / 2;

    public double ExecutarOperacao()
    {
        Console.WriteLine("=== CALCULADORA ===");
        Console.WriteLine("1 - Soma");
        Console.WriteLine("2 - Subtração");
        Console.WriteLine("3 - Multiplicação");
        Console.WriteLine("4 - Divisão");
        Console.WriteLine("5 - Média");
        Console.Write("Escolha a operação: ");

        if (!int.TryParse(Console.ReadLine(), out int operacao) || operacao < 1 || operacao > 5)
        {
            Console.WriteLine("Operação inválida!");
            return 0;
        }

        Console.Write("Digite o primeiro número: ");
        if (!double.TryParse(Console.ReadLine(), out double n1))
        {
            Console.WriteLine("Número inválido!");
            return 0;
        }

        Console.Write("Digite o segundo número: ");
        if (!double.TryParse(Console.ReadLine(), out double n2))
        {
            Console.WriteLine("Número inválido!");
            return 0;
        }

        double resultado = operacao switch
        {
            1 => Somar(n1, n2),
            2 => Subtrair(n1, n2),
            3 => Multiplicar(n1, n2),
            4 => Dividir(n1, n2),
            5 => CalcularMedia(n1, n2),
            _ => 0
        };

        Console.WriteLine($"Resultado: {resultado}");
        return resultado;
    }
}