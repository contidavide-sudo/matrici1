namespace matrici1
{
    internal class Program
    {
        static int Es1(int[,]m, int som)
        {
            for (int i = 0; i < m.GetLength(0); i++)
            {
                for (int j = 0; j < m.GetLength(1); j++)
                {
                    som = som + m[i, j];
                }
            }

            return som;
        }

        static float Es2(int[,] m, int som, int cont)
        {
            for (int i = 0; i < m.GetLength(0); i++)
            {
                for (int j = 0; j < m.GetLength(1); j++)
                {
                    som = som + m[i, j];
                    cont = cont + 1;

                }
            }

            int media = som / cont;

            return media;
        }

        static int Es3(int[,] m, int minim)
        {
            for (int i = 0; i < m.GetLength(0); i++)
            {
                for (int j = 0; j < m.GetLength(1); j++)
                {
                    if (m[i, j] < minim)
                    {
                        minim = m[i, j];
                    }
                }
            }

            return minim;
        }

        static int Es4(int[,] m, int maxx)
        {
            for (int i = 0; i < m.GetLength(0); i++)
            {
                for (int j = 0; j < m.GetLength(1); j++)
                {
                    if (m[i, j] > maxx)
                    {
                        maxx = m[i, j];
                    }
                }
            }

            return maxx;  
        }

        static bool Es5(int[,] m, int x)
        {
            bool controllo = false;

            for (int i = 0; i < m.GetLength(0); i++)
            {
                for (int j = 0; j < m.GetLength(1); j++)
                {
                    if (m[i, j] == x)
                    {
                        controllo = true;

                        j = m.GetLength(1);
                        i = m.GetLength(0);

                    }
                }
            }

            return controllo;

        }

        static int[,] Copia(int[,] m)
        {
            int[,] m2 = new int[m.GetLength(0), m.GetLength(1)];

            for (int i = 0; i < m2.GetLength(0); i++)
            {
                for (int j = 0; j < m2.GetLength(1); j++)
                {
                    m2[i, j] = m[i, j];
                }
            }

            return m2;
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Es 1");

            int[,] matrice = { { 5, 3 }, { 7, 4 }, { 1, 12 } };

            int somma = 0;

            Console.WriteLine(Es1(matrice, somma));

            Console.WriteLine("Es 2");

            int somma2 = 0, contatore = 0;

            Console.WriteLine(Es2(matrice, somma2, contatore));

            Console.WriteLine("Es 3");

            int min = 1000;

            Console.WriteLine(Es3(matrice, min));

            Console.WriteLine("Es 4");

            int max = 0;

            Console.WriteLine(Es4(matrice, max));

            Console.WriteLine("Es 5");

            int x = 2;

            if (Es5(matrice, x) == true)
            {
                Console.WriteLine("Il numero c'è");
            }
            else
            {
                Console.WriteLine("Il numero non c'è");
            }

            Console.WriteLine("Es 6");

            int[,] matriceCopia = Copia(matrice);

            for (int i = 0; i < matriceCopia.GetLength(0); i++)
            {
                for (int j = 0; j < matriceCopia.GetLength(1); j++)
                {
                    Console.Write("[" + matriceCopia[i, j] + "]");
                }
                Console.WriteLine();
            }


        }
    }
}
