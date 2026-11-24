using System;
namespace TestDyA
{
    class Program
    {
        static void Main(string[] args)
        {
            string[] pueblos = {
            "Zacatlan", "Chignahuapan", "Tetela de Ocampo",
            "Cuetzalan", "Tlatlauquitepec", "Xicotepec de Juarez",
            "Pahuatlan", "Huauchinango", "Teziutlan"
        };

        int n = pueblos.Length;
        int[,] grafo = new int[n, n];

        // Origen, destino y kilometros
        int[,] carreteras = {
            {0, 1, 16}, {0, 2, 65}, {0, 5, 66},
            {0, 7, 45}, {0, 6, 60}, {1, 2, 41},
            {1, 4, 109}, {2, 3, 65}, {3, 4, 50},
            {3, 8, 73}, {4, 8, 27}, {5, 7, 21},
            {5, 6, 32}
        };

        // Conexiones en ambos sentidos
        for (int i = 0; i < carreteras.GetLength(0); i++)
        {
            int a = carreteras[i, 0];
            int b = carreteras[i, 1];
            int km = carreteras[i, 2];

            grafo[a, b] = km;
            grafo[b, a] = km;
        }

        string otra;

        do
        {
            Console.WriteLine("\n=== RUTA MAGICA - PUEBLA ===");

            for (int i = 0; i < n; i++)
                Console.WriteLine($"{i + 1}. {pueblos[i]}");

            Console.Write("Origen (1-9): ");
            int origen = int.Parse(Console.ReadLine()) - 1;

            Console.Write("Destino (1-9): ");
            int destino = int.Parse(Console.ReadLine()) - 1;

            if (origen < 0 || origen >= n ||
                destino < 0 || destino >= n)
            {
                Console.WriteLine("Seleccion invalida.");
            }
            else
            {
                int[] distancia = new int[n];
                int[] anterior = new int[n];
                bool[] visitado = new bool[n];

                for (int i = 0; i < n; i++)
                {
                    distancia[i] = 999999;
                    anterior[i] = -1;
                }

                distancia[origen] = 0;

                // Algoritmo Dijkstra
                for (int i = 0; i < n; i++)
                {
                    int actual = -1;

                    for (int j = 0; j < n; j++)
                    {
                        if (!visitado[j] &&
                            (actual == -1 ||
                            distancia[j] < distancia[actual]))
                        {
                            actual = j;
                        }
                    }

                    if (actual == -1 ||
                        distancia[actual] == 999999)
                        break;

                    visitado[actual] = true;

                    for (int vecino = 0; vecino < n; vecino++)
                    {
                        if (grafo[actual, vecino] > 0 &&
                            !visitado[vecino] &&
                            distancia[actual] +
                            grafo[actual, vecino] < distancia[vecino])
                        {
                            distancia[vecino] =
                                distancia[actual] +
                                grafo[actual, vecino];

                            anterior[vecino] = actual;
                        }
                    }
                }

                if (distancia[destino] == 999999)
                {
                    Console.WriteLine("No existe una ruta.");
                }
                else
                {
                    int[] ruta = new int[n];
                    int cantidad = 0;

                    for (int x = destino; x != -1;
                         x = anterior[x])
                    {
                        ruta[cantidad++] = x;
                    }

                    Console.WriteLine("\nRuta mas corta:");

                    for (int i = cantidad - 1; i >= 0; i--)
                    {
                        Console.Write(pueblos[ruta[i]]);

                        if (i > 0)
                        {
                            Console.Write(
                                $" --({grafo[ruta[i], ruta[i - 1]]} km)--> "
                            );
                        }
                    }

                    Console.WriteLine(
                        $"\nDistancia total: {distancia[destino]} km"
                    );
                }
            }

            Console.Write("\nConsultar otra ruta? (S/N): ");
            otra = Console.ReadLine();

        } while (otra.ToUpper() == "S");
        }
    }
}