using System;
using System.Collections.Generic;
using System.Linq;

namespace ExpresionesLINQ
{
    class Estudiante
    {
        public string Nombre { get; set; }
        public int Nota { get; set; }

        public Estudiante(string nombre, int nota)
        {
            Nombre = nombre;
            Nota = nota;
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            // Lista de estudiantes
            List<Estudiante> estudiantes = new List<Estudiante>()
            {
                new Estudiante("Carlos", 85),
                new Estudiante("Ana", 95),
                new Estudiante("Luis", 70),
                new Estudiante("Maria", 90),
                new Estudiante("Pedro", 60)
            };

            // Filtrar estudiantes con nota >= 80 y ordenarlos de mayor a menor
            var estudiantesFiltrados = from e in estudiantes
                                       where e.Nota >= 80
                                       orderby e.Nota descending
                                       select e;

            // Mostrar resultados en consola
            Console.WriteLine("Estudiantes con nota >= 80 (ordenados de mayor a menor):");
            Console.WriteLine("-----------------------------------");
            foreach (var est in estudiantesFiltrados)
            {
                Console.WriteLine($"Nombre: {est.Nombre}, Nota: {est.Nota}");
            }

            Console.WriteLine("-----------------------------------");
        }
    }
}

