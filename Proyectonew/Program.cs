using System;
using System.Collections.Generic;

class Programa1
{
    static void Main()
    {
        int cantidad;
        int edad;

        while (true)
        {
            Console.Write("Ingrese la cantidad de personas a registrar:");
            if (!int.TryParse(Console.ReadLine(), out cantidad) || cantidad < 1)
            {
                Console.WriteLine("valor no valido, intente nuevamente.");
            }
            else
            {
                break;
            }
        }

        List<string> nombres = new List<string>();
        List<int> edades = new List<int>();

        for (int i = 0; i < cantidad; i++)
        {
            Console.WriteLine("Persona " + (i + 1));

            Console.Write("Nombre: ");
            string nombre = Console.ReadLine() ?? "";
            nombres.Add(nombre);

            while (true)
            {
                Console.Write("Edad: ");
                if (!int.TryParse(Console.ReadLine(), out edad))
                {
                    Console.WriteLine("Edad no valida, intente nuevamente.");
                }
                else
                {
                    break;
                }
            }

            edades.Add(edad);
        }

       
        if (cantidad == 1)
        {
            Console.WriteLine("Resultado");
            Console.Write(nombres[0] + " es ");

            if (edades[0] >= 18)
                Console.WriteLine("mayor de edad.");
            else
                Console.WriteLine("menor de edad.");

            return;
        }

    
        if (cantidad > 1)
        {
            Console.WriteLine("Lista general");
            for (int i = 0; i < cantidad; i++)
            {
                Console.WriteLine(nombres[i] + " - " + edades[i] + " años");
            }

            List<string> mayores = new List<string>();
            List<int> edadesMayores = new List<int>();
            List<string> menores = new List<string>();
            List<int> edadesMenores = new List<int>();

            for (int i = 0; i < cantidad; i++)
            {
                if (edades[i] >= 18)
                {
                    mayores.Add(nombres[i]);
                    edadesMayores.Add(edades[i]);
                }
                else
                {
                    menores.Add(nombres[i]);
                    edadesMenores.Add(edades[i]);
                }
            }

            if (mayores.Count > 0)
            {
                Console.WriteLine("Mayores de edad");
                for (int i = 0; i < mayores.Count; i++)
                {
                    Console.WriteLine(mayores[i] + " - " + edadesMayores[i] + " años");
                }
            }

            if (menores.Count > 0)
            {
                Console.WriteLine("Menores de edad");
                for (int i = 0; i < menores.Count; i++)
                {
                    Console.WriteLine(menores[i] + " - " + edadesMenores[i] + " años");
                }
            }
        }
    }
}
