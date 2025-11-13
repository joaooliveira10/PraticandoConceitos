namespace PraticandoConceitos;

class Program
{
    static void Main()
    {
        Apresentacao.BoasVindas();
        
        Console.WriteLine("Qual recurso você gostaria de utilizar?");
        Console.WriteLine("1 - Calculadora");
        Console.WriteLine("2 - Contador de Palavras");
        Console.WriteLine("3 - Validador de Placas");
        Console.WriteLine("4 - Calendario");
        Console.Write("Digite o número correspondente ao recurso desejado: ");
        string escolha = Console.ReadLine();
        switch (escolha)
        {
            case "1":
                Calculadora calculadora = new Calculadora();
                calculadora.ExecutarOperacao();
                break;
            case "2":
                ContaPalavra contaPalavra = new ContaPalavra();
                contaPalavra.ContarPalavras();
                break;
            case "3":
                ValidadorDePlacas.ValidarPlaca();
                break;
            case "4":
                Calendario calendario = new Calendario();
                calendario.ExibirCalendario();
                break;
            default:
                Console.WriteLine("Opção inválida. Encerrando o programa.");
                break;
        }

    }
    
}


