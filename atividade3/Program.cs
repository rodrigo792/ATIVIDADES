namespace atividade3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Digite o valor de A: ");
            int A = int.Parse(Console.ReadLine());

            Console.Write("Digite o valor de B: ");
            int B = int.Parse(Console.ReadLine());

            Console.Write("Digite o valor de C: ");
            int C = int.Parse(Console.ReadLine());

            int R = (A + B) * (A + B);
            int S = (B + C) * (B + C);
            int D = R + S;

            Console.WriteLine("\nResultado:");
            Console.WriteLine("R = " + R);
            Console.WriteLine("S = " + S);
            Console.WriteLine("D = " + D);
        }
    }
}
