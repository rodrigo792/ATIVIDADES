namespace atividade14
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Digite um número inteiro: ");
            int n = int.Parse(Console.ReadLine());

            Console.WriteLine("Números pares de 0 até " + n + ":");
            for (int i = 0; i <= n; i += 2)
            {
                Console.Write(i + " ");
            }
            Console.WriteLine();
        }
    }
}
