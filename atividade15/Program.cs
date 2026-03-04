namespace atividade15
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int pares = 0;
            int impares = 0;

            for (int i = 1; i <= 10; i++)
            {
                Console.Write("Digite o número " + i + ": ");
                int n = int.Parse(Console.ReadLine());

                if (n % 2 == 0)
                    pares++;
                else
                    impares++;
            }

            Console.WriteLine("\nQuantidade de pares: " + pares);
            Console.WriteLine("Quantidade de ímpares: " + impares);
        }
    }
}
