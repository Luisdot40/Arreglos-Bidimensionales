using System;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("=== Matriz: máximo y mínimo con posiciones ===\n");

        int filas = LeerEnteroPositivo("Número de filas");
        int columnas = LeerEnteroPositivo("Número de columnas");

        int[,] m = new int[filas, columnas];

        Console.WriteLine("\nIngrese los valores enteros de la matriz:");
        for (int i = 0; i < filas; i++)
        {
            for (int j = 0; j < columnas; j++)
            {
                m[i, j] = LeerEntero($"Elemento [{i + 1},{j + 1}]");
            }
        }

        Console.WriteLine("\nMatriz ingresada:");
        ImprimirMatriz(m);

        int max = m[0, 0], min = m[0, 0];
        int maxFi = 0, maxCo = 0, minFi = 0, minCo = 0;

        for (int i = 0; i < filas; i++)
        {
            for (int j = 0; j < columnas; j++)
            {
                int val = m[i, j];
                if (val > max) { max = val; maxFi = i; maxCo = j; }
                if (val < min) { min = val; minFi = i; minCo = j; }
            }
        }

        Console.WriteLine($"\nMayor: {max} en posición [fila={maxFi + 1}, columna={maxCo + 1}] (índices 1-based).");
        Console.WriteLine($"Menor: {min} en posición [fila={minFi + 1}, columna={minCo + 1}] (índices 1-based).");
        Console.WriteLine($"(Con 0-based sería mayor en [{maxFi},{maxCo}] y menor en [{minFi},{minCo}]).");
    }

    static int LeerEnteroPositivo(string etiqueta)
    {
        while (true)
        {
            Console.Write($"{etiqueta}: ");
            string? s = Console.ReadLine();
            if (int.TryParse(s, out int val) && val > 0) return val;
            Console.WriteLine("Ingrese un entero positivo válido.");
        }
    }

    static int LeerEntero(string etiqueta)
    {
        while (true)
        {
            Console.Write($"{etiqueta}: ");
            string? s = Console.ReadLine();
            if (int.TryParse(s, out int val)) return val;
            Console.WriteLine("Ingrese un entero válido.");
        }
    }

    static void ImprimirMatriz(int[,] m)
    {
        int filas = m.GetLength(0);
        int cols = m.GetLength(1);

        int ancho = 0;
        for (int i = 0; i < filas; i++)
            for (int j = 0; j < cols; j++)
                ancho = Math.Max(ancho, m[i, j].ToString().Length);
        ancho = Math.Max(ancho, 3) + 2;

        Console.Write(string.Format("{0," + ancho + "}", ""));

        for (int j = 0; j < cols; j++) Console.Write($"C{j + 1}".PadLeft(ancho));
        Console.WriteLine();

        for (int i = 0; i < filas; i++)
        {
            Console.Write($"F{i + 1}".PadLeft(ancho));
            for (int j = 0; j < cols; j++)
                Console.Write($"{m[i, j].ToString().PadLeft(ancho)}");
            Console.WriteLine();
        }
    }
}

