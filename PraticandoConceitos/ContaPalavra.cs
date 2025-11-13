namespace PraticandoConceitos;

public class ContaPalavra
{
    public string ContarPalavras()
    {
        Console.WriteLine("=== CONTADOR DE PALAVRAS ===");
        Console.WriteLine("Digite uma frase: ");
        string frase = Console.ReadLine();
        if(string.IsNullOrWhiteSpace(frase))
        {
            Console.WriteLine("A frase não pode estar vazia.");
            return string.Empty;
        }
        string[] palavras = frase.Split(new char[] { ' ', '\t', '\n' }, StringSplitOptions.RemoveEmptyEntries);
        int quantidadePalavras = palavras.Length;
        Console.WriteLine($"A frase contém {quantidadePalavras} palavras.");
        return frase;
    }
}