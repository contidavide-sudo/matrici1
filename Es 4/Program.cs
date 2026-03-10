namespace Es_4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Es 4

            int[,] matrice = { { 5, 3 }, { 7, 4 }, { 1, 12 } };

            int max = 0;

            for (int i = 0; i < matrice.GetLength(0); i++)
            {
                for (int j = 0; j < matrice.GetLength(1); j++)
                {
                    if (matrice[i, j] > max)
                    {
                        max = matrice[i, j];
                    }
                }
            }

            Console.WriteLine(max);
        }
    }
}
