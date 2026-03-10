using System.Net.Http.Headers;

namespace Es_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Es 2

            int[,] matrice = { { 5, 3 }, { 7, 4 }, { 1, 12 } };

            int somma2 = 0, contatore = 0;
            float media;

            for (int i = 0; i < matrice.GetLength(0); i++)
            {
                for (int j = 0; j < matrice.GetLength(1); j++)
                {
                    somma2 = somma2 + matrice[i, j];
                    contatore = contatore + 1;

                }
            }

            media = somma2 / contatore;
            Console.WriteLine(media);
        }
    }
}
