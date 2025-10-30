namespace coprimi
{
    internal class Program
    {
        static bool cd(int N1, int N2)

        {
            for (int i = 2; i <= N1; i++)
            {
                if (N1 % i == 0 && N2 % i == 0)
                {
                    return false;
                }
            }
            return true;
        }
        static int Somma(int N1)
        {
            int somma = 0;
            for (int i = 2; i <= N1; i++)
            {
                if (cd(i, N1) == true)
                {
                    somma = somma + i;
                }
            }
            return somma;
        }
        static void Main(string[] args)
        {
           
            Console.WriteLine(Somma(10));
        }
    }
}
