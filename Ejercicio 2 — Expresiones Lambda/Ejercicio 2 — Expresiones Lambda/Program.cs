using System;
using System.Collections.Generic;
using System.Linq;

namespace ExpresionesLINQ
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Ejercicio 2 — Expresiones Lambda
            List<int> numeros = new List<int>()
            {
                3, 10, 25, 7, 18, 40, 2, 30
            };

            // Obtener números mayores que 15 usando Lambda
            var mayoresQue15 = numeros.Where(n => n > 15);

            // Calcular la suma de esos números
            int suma = mayoresQue15.Sum();

            // Mostrar resultados
            Console.WriteLine("Números mayores que 15:");
            Console.WriteLine("-----------------------------------");
            foreach (var num in mayoresQue15)
            {
                Console.WriteLine(num);
            }
            Console.WriteLine("-----------------------------------");
            Console.WriteLine($"Suma de los números mayores que 15: {suma}");
        }
    }
}