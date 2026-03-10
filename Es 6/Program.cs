namespace Es_6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Es 6

            int[,] matrice = { { 5, 3 }, { 7, 4 }, { 1, 12 } };

            int[,] m2 = new int[matrice.GetLength(0), matrice.GetLength(1)];

            for (int i = 0; i < m2.GetLength(0); i++)
            {
                for (int j = 0; j < m2.GetLength(1); j++)
                {
                    m2[i,j] = matrice[i,j];
                }
            }

            for (int i = 0; i < m2.GetLength(0); i++)
            {
                for (int j = 0; j < m2.GetLength(1); j++)
                {
                    Console.WriteLine(matrice[i, j]);
                }
                Console.WriteLine();
            }
        }
    }
}
