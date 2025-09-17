// See https://aka.ms/new-console-template for more information
Console.WriteLine("Digite uma frase");
string frase = Console.ReadLine();

string[] palavras = frase.Split(new char[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);

Console.WriteLine("Número de palavras: " + palavras.Length);

Console.WriteLine("\nAS palavras digitadas foram:");
foreach (string palavra in palavras)
{
    Console.WriteLine("-" + palavra);

}









