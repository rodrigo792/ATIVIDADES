namespace atividade16
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Digite um número inteiro: ");
            int n = int.Parse(Console.ReadLine());

            long fatorial = 1;

            for (int i = 1; i <= n; i++)
            {
                fatorial *= i;
            }

            Console.WriteLine("Fatorial de " + n + " = " + fatorial);
        }
    }
}
