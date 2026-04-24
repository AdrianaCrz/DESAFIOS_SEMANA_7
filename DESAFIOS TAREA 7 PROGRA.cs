using System;
using System.Data;

class Desafio1
{
    static void Main()
    {
        string[,] tab = new string[3, 3];

        for (int a = 0; a < tab.GetLength(0); a++)
        {
            for (int b = 0; b < tab.GetLength(1); b++)
            {
                tab[a, b] = " ";
            }
        }
        string num1 = "X";

        for (int turno = 0; turno < 3; turno++)
        {
            Console.Clear();

            for (int a = 0; a < 3; a++)
            {

                Console.WriteLine("{0} | {1} | {2}", tab[a, 0], tab[a, 1], tab[a, 2]);
                if (a < 2)
                {
                    Console.WriteLine("---+---+---");
                }

            }

            Console.WriteLine("SIGUIENTE TURNO" + num1);

            Console.WriteLine("Fila (0-2):");
            int fila = int.Parse(Console.ReadLine());

            Console.WriteLine("Columna (0-2):");
            int col = int.Parse(Console.ReadLine());

            if (tab[fila, col] != " ")
            {
                Console.WriteLine("Esta ocupado el lugar, preciona una tecla por favor");
                Console.ReadKey();
                turno--;
                continue;
            }

            tab[fila, col] = num1;

            if (
                (tab[0, 0] == num1 && tab[0, 1] == num1 && tab[0, 2] == num1) | 
                (tab[1, 0] == num1 && tab[1, 1] == num1 && tab[1, 2] == num1) | 
                (tab[2, 0] == num1 && tab[2, 1] == num1 && tab[2, 2] == num1) | 

                (tab[0, 0] == num1 && tab[1, 0] == num1 && tab[2, 0] == num1) | 
                (tab[0, 1] == num1 && tab[1, 1] == num1 && tab[2, 1] == num1) | 
                (tab[0, 2] == num1 && tab[1, 2] == num1 && tab[2, 2] == num1) |

                (tab[0, 0] == num1 && tab[1, 1] == num1 && tab[2, 2] == num1) | 
                (tab[0, 2] == num1 && tab[1, 1] == num1 && tab[2, 0] == num1)

                )
            {
                Console.Clear();

                for (int a = 0; a < 3; a++)
                {
                    Console.WriteLine("{0} | {1} | {2}", tab[a, 0], tab[a, 1], tab[a, 2]);
                    if (a < 2)
                        Console.WriteLine("---+---+---");
                }

                Console.WriteLine("Ganor el jugador" + num1);
                break;
            }

            if (num1 == "X")
            {
                num1 = "O";
            }
            else
            {
                num1 = "X";
              
            }
        }

        Console.WriteLine("EL JUEGO HA TERMINADO");
        Console.ReadKey();
    }
}

//////////////

using System;


class Desafio2
{
    static void Main()
    {
        double[,] compras = new double[5, 5]
        {
                {50, 20, 10, 5, 10},
            {200, 150, 100, 50, 25},
            {500, 300, 200, 100, 50},
            {20, 30, 10, 5, 15},
            {1000, 200, 150, 100, 50}

        };

        Calculardescuento(compras);

        Console.ReadKey();
    }



    static void Calculardescuento(double[,] compras)
    {
        for (int i = 0; i < compras.GetLength(0); i++)
        {
            double total = 0;

            for (int j = 0; j < compras.GetLength(1); j++)
            {
                total = total + compras[i, j];
            }
            double descuento = 0;

            if (total >= 100 && total <= 1000)
            {
                descuento = total * 0.10;
            }

            else if (total > 1000)
            {
                descuento = total * 0.20;
            }


            double totalFinal = total - descuento;

            Console.WriteLine("Cliente" + (i + 1));
            Console.WriteLine("Total" + total);
            Console.WriteLine("Descuento:" + descuento);
            Console.WriteLine("Total a pagar:" + total);


        }
    }
}



///////////////////////////


using System;

class Deasfio3
{
    static void Main()
    {
        string[] tareas = new String[10];
        int contador = 0;
        int opcion = 0;

        do
        {
            Console.Clear();
            Console.WriteLine("MENU");
            Console.WriteLine("1. Mostrar tareas");
            Console.WriteLine("2. Agregar tarea");
            Console.WriteLine("3. Eliminar tarea");
            Console.WriteLine("4. Salir");

            Console.WriteLine("Selecciona una opcion del menu:");
            opcion = int.Parse(Console.ReadLine());

            if (opcion == 1)
            {
                Console.WriteLine("lista de tareas:");
                for (int i = 0; i < contador; i++)

                {
                    Console.WriteLine((i + 1) + "." + tareas[i]);
                }
                Console.ReadKey();
            }
            else if (opcion == 2)
            {
                if (contador < tareas.Length)
                {
                    Console.Write("Ingrese la tarea: ");
                    tareas[contador] = Console.ReadLine();
                    contador++;
                }
                else
                {
                    Console.WriteLine("Lista llena");
                    Console.ReadKey();
                }
            }

            else if (opcion == 3)
            {
                Console.Write("Numero de tarea a eliminar: ");
                int eliminar = int.Parse(Console.ReadLine());

                if (eliminar > 0 && eliminar <= contador)
                {
                    for (int i = eliminar - 1; i < contador - 1; i++)
                    {
                        tareas[i] = tareas[i + 1];
                    }
                    contador--;
                }
                else
                {
                    Console.WriteLine("Numero invalido");
                    Console.ReadKey();
                }
            }

        } while (opcion != 4);
    }
}




