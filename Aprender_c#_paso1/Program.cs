using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aprender_c__paso1
{
    internal class Program
    {
        private static int edad;

        static void Main(string[] args)
        {
            /*Console.WriteLine("Hola,mundo");
            Console.WriteLine("Presione cualquier tecla para cerrar...");
            Console.ReadKey();/*

            //(//) Esto es un comentario de una sola línea
            ///* Esto es un comentario
            /* de múltiples líneas */

            /*Console.WriteLine("Ingrese un numero:");
            int numero = Convert.ToInt32(Console.ReadLine()); // Convertir string a int
            Console.WriteLine("El numero su segundo numero: ");
            int numero2 = Convert.ToInt32(Console.ReadLine());
            int suma = numero + numero2; // Sumar dos números
            Console.WriteLine("La suma es: " + suma); // Mostrar resultado*/

            /* los tipos de datos en c# son:
             int: para números enteros
             float: para números con decimales (menos precisión que double)
             double: para números con decimales (más precisión que float)
             char: para un solo carácter
             string: para una cadena de caracteres
             bool: para valores booleanos (true o false)*/
            /*int numeroEntero = 10;
            float numeroDecimal = 10.5f; // La 'f' indica que es un float
            double numeroDoble = 20.99; // Por defecto es double
            char caracter = 'A'; // Un solo carácter entre comillas simples
            string cadena = "Hola, mundo"; // Cadena de caracteres entre comillas dobles
            bool esVerdadero = true; // Puede ser true o false
            Console.WriteLine("Número entero: " + numeroEntero);
            Console.WriteLine("Número decimal (float): " + numeroDecimal);
            Console.WriteLine("Número doble (double): " + numeroDoble);
            Console.WriteLine("Carácter: " + caracter);
            Console.WriteLine("Cadena: " + cadena);
            Console.WriteLine("Valor booleano: " + esVerdadero);*/

            // Ejercicio práctico: Solicitar al usuario su nombre y edad, y luego mostrar un mensaje personalizado.
            /* Console.WriteLine("Ingrese su nombre:");
             string nombre = Console.ReadLine(); // Leer el nombre del usuario
             Console.WriteLine("Ingrese su edad:");
             int edad = Convert.ToInt32(Console.ReadLine()); // Leer y convertir la edad del usuario
             Console.WriteLine("Hola, " + nombre + ". Tienes " + edad + " años."); // Mostrar mensaje personalizado
             Console.WriteLine("Presione cualquier tecla para cerrar...");
             Console.ReadKey(); // Esperar a que el usuario presione una tecla antes de cerrar*/

            /* esta if and else para poder hacer una comparación
            if (edad < 18)
            {
                Console.WriteLine("Eres menor de edad.");
            }
            else
            {
                Console.WriteLine("Eres mayor de edad.");
            }*/
            /* loa ciclos for y while son para repetir un bloque de código varias veces*/
            /*for (int i = 0; i < 5; i++) ;
            {
                Console.WriteLine("El valor de i es: " + i);
            }
            */
        }
}
}
