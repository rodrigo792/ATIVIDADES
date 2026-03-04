namespace atividade11
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Digite um número: ");
            int numero = int.Parse(Console.ReadLine());

            if (numero > 0)
            {
                Console.WriteLine("Número positivo");
            }
            else if (numero < 0)
            {
                Console.WriteLine("Número negativo");
            }
            else
            {
                Console.WriteLine("Zero");
            }
        }
    }
}
