namespace atividade9._9
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int soma = 0;
            int numero = 1;

            while (numero <= 100)
            {
                soma += numero; // soma = soma + numero
                numero++;       // incrementa o número
            }

            Console.WriteLine("A soma dos números de 1 a 100 é: " + soma);
        }
    }
}
