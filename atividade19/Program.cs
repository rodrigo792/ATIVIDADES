namespace atividade19
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Digite um número inteiro: ");
            int n = int.Parse(Console.ReadLine());

            if (n < 2)
            {
                Console.WriteLine(n + " não é primo");
                return;
            }

            bool primo = true;
            for (int i = 2; i <= Math.Sqrt(n); i++)
            {
                if (n % i == 0)
                {
                    primo = false;
                    break;
                }
            }

            if (primo)
                Console.WriteLine(n + " é primo");
            else
                Console.WriteLine(n + " não é primo");
        }
    }
}
