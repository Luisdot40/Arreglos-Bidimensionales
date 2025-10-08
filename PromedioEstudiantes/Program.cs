using System;
using System.Globalization;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        const int ESTUDIANTES = 4;
        const int ASIGNATURAS = 3;

        double[,] notas = new double[ESTUDIANTES, ASIGNATURAS];
        string[] nombres = new string[ESTUDIANTES];
        string[] materias = new string[] { "Matemática", "Lengua", "Ciencia" };

        Console.WriteLine("=== Registro de Calificaciones (4 estudiantes, 3 asignaturas) ===\n");

        for (int i = 0; i < ESTUDIANTES; i++)
        {
            Console.Write($"Nombre del estudiante #{i + 1}: ");
            string? name = Console.ReadLine();
            nombres[i] = string.IsNullOrWhiteSpace(name) ? $"Estudiante {i + 1}" : name.Trim();

            for (int j = 0; j < ASIGNATURAS; j++)
            {
                notas[i, j] = LeerNota($"{nombres[i]} - {materias[j]}");
            }
            Console.WriteLine();
        }

        Console.WriteLine("\nTabla de calificaciones:");
        Console.Write($"{"Estudiante",-20}");
        for (int j = 0; j < ASIGNATURAS; j++)
            Console.Write($"{materias[j],10}");
        Console.WriteLine($"{"Promedio",12}");

        for (int i = 0; i < ESTUDIANTES; i++)
        {
            Console.Write($"{nombres[i],-20}");
            double suma = 0;
            for (int j = 0; j < ASIGNATURAS; j++)
            {
                Console.Write($"{notas[i, j],10:F2}");
                suma += notas[i, j];
            }
            double prom = suma / ASIGNATURAS;
            Console.WriteLine($"{prom,12:F2}");
        }

        Console.WriteLine("\nPromedios por asignatura:");
        for (int j = 0; j < ASIGNATURAS; j++)
        {
            double suma = 0;
            for (int i = 0; i < ESTUDIANTES; i++) suma += notas[i, j];
            double prom = suma / ESTUDIANTES;
            Console.WriteLine($"- {materias[j]}: {prom:F2}");
        }
    }

    static double LeerNota(string etiqueta)
    {
        while (true)
        {
            Console.Write($"Ingrese nota (0-100) para {etiqueta}: ");
            string? s = Console.ReadLine();
            if (double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out double v) ||
                double.TryParse(s, NumberStyles.Float, CultureInfo.CurrentCulture, out v))
            {
                if (v >= 0 && v <= 100) return v;
            }
            Console.WriteLine("Valor inválido. Intente de nuevo.");
        }
    }
}
