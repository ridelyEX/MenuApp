using System;
using System.Collections.Generic;
using System.Text;

namespace MenuApp.utils
{
    internal class Utils
    {

        public static string leer()
        {
            string? leer;

            do
            {
                leer = Console.ReadLine()!.ToLower().Trim();
            } while (string.IsNullOrEmpty(leer));

            return leer;
        }

        public static string Nombre()
        {
            string? nombre;

            do
            {
                Console.WriteLine("Cuál es su nombre");
                nombre = leer().ToUpper();
            } while (string.IsNullOrEmpty(nombre));

            return nombre;
        }

        public static int Edad()
        {
            int edad;

            do
            {
                Console.WriteLine("Ingrese su edad");
                while (!int.TryParse(Console.ReadLine(), out edad))
                {
                    Console.WriteLine("Ingresa un valor correcto");
                }

                if (edad < 1)
                    Console.WriteLine("Ingrese una edad mayor a 1");

            } while (edad < 1);

            return edad;
        }

        public static void Menu()
        {
            Console.WriteLine("Bienvenido al registro y conteo de gente. Qué desea hacer");
            Console.WriteLine("1. Registrar a una persona");
            Console.WriteLine("2. Ver el conteo total de las personas registradas");
            Console.WriteLine("3. salir");
        }

        public static bool EsMayor(int edad)
        {
            return edad >= 18;
        }

        public static void Acceso(string nombre, int edad, bool mayor)
        {
            if (mayor == true)
            {
                Console.WriteLine("Bienvenido: " + nombre);
            }
            else
            {
                Console.WriteLine($"{nombre} no tiene acceso, le faltan {18 - edad} años para entrar.");
            }
        }

        public static bool Decidir()
        {
            string decidir;
            bool decision = true;
            Console.WriteLine("Desea salir? (s/n)");
            decidir = leer().ToLower().Trim();
            if (decidir == "s")
            {
                decision = false;
            }
            else
            {
                decision = true;
            }
            return decision;
        }
    }
}
