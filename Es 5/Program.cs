namespace Es_5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Es 5

            int[,] matrice = { { 5, 3 }, { 7, 4 }, { 1, 12 } };
            int x = 2;
            bool controllo = false;

            for (int i = 0; i < matrice.GetLength(0); i++)
            {
                for (int j = 0; j < matrice.GetLength(1); j++)
                {
                    if (matrice[i,j] == x)
                    {
                        controllo=true;

                        j = matrice.GetLength(1);
                        i = matrice.GetLength(0);

                    }
                }
            }

            if (controllo == true)
            {
                Console.WriteLine("Il numero c'è");
            }
            else
            {
                Console.WriteLine("Il numero non c'è");
            }
        }
    }
}
