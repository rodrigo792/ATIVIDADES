namespace atividade12
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int contador = 1;
            int soma = 0;

            do
            {
                Console.Write("Digite o número " + contador + ": ");
                int numero = int.Parse(Console.ReadLine());

                soma += numero;
                contador++;

            } while (contador <= 5);

            Console.WriteLine("Soma total: " + soma);
        }
    }
}
