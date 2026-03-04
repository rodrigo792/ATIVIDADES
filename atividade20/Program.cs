namespace atividade20
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Digite um número: ");
            double n = double.Parse(Console.ReadLine());

            double dobro = n * 2;
            double triplo = n * 3;
            double raiz = Math.Sqrt(n);

            Console.WriteLine("\nDobro: " + dobro);
            Console.WriteLine("Triplo: " + triplo);
            Console.WriteLine("Raiz quadrada: " + raiz);
        }
    }
}
