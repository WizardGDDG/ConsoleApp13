using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Графическое решение системы неравенств");
        Console.WriteLine("Вариант 2");
        Console.WriteLine("a) x1 + x2 <= 5");
        Console.WriteLine("   3x1 - x2 <= 3");
        Console.WriteLine("   x1 >= 0, x2 >= 0");
        Console.WriteLine();

        Console.WriteLine("б) x1 - x2 <= 3");
        Console.WriteLine("   x1 + x2 <= 9");
        Console.WriteLine("   -x1 + x2 >= 3");
        Console.WriteLine("   x1 + x2 >= 1.5");
        Console.WriteLine("   x1 >= 0, x2 >= 0");
        Console.WriteLine("\n" + new string('-', 50) + "\n");

        // Решение для пункта а
        Console.WriteLine("Решения для пункта а:");
        Console.WriteLine("Точки пересечения границ:");

        // Находим точки пересечения прямых
        double x1, x2;

        // Пересечение x1 + x2 = 5 и 3x1 - x2 = 3
        SolveSystem(1, 1, 5, 3, -1, 3, out x1, out x2);
        Console.WriteLine($"1. Пересечение x1 + x2 = 5 и 3x1 - x2 = 3: ({x1:F2}, {x2:F2})");

        // Пересечение x1 + x2 = 5 с осью x1 (x2=0)
        Console.WriteLine($"2. Пересечение x1 + x2 = 5 с осью x1: (5, 0)");

        // Пересечение x1 + x2 = 5 с осью x2 (x1=0)
        Console.WriteLine($"3. Пересечение x1 + x2 = 5 с осью x2: (0, 5)");

        // Пересечение 3x1 - x2 = 3 с осью x1 (x2=0)
        Console.WriteLine($"4. Пересечение 3x1 - x2 = 3 с осью x1: (1, 0)");

        // Пересечение 3x1 - x2 = 3 с осью x2 (x1=0)
        Console.WriteLine($"5. Пересечение 3x1 - x2 = 3 с осью x2: (0, -3) - вне области x2>=0");

        Console.WriteLine("\nУгловые точки области допустимых решений:");
        Console.WriteLine("A: (0, 0)");
        Console.WriteLine("B: (1, 0)");

        // Проверяем точку (0,5) на выполнение всех неравенств
        if (3 * 0 - 5 <= 3)
            Console.WriteLine("C: (0, 5)");

        // Проверяем точку пересечения (2,3)
        if (2 + 3 <= 5 && 3 * 2 - 3 <= 3 && 2 >= 0 && 3 >= 0)
            Console.WriteLine("D: (2, 3)");

        Console.WriteLine("\n" + new string('-', 50) + "\n");

        // Решение для пункта б
        Console.WriteLine("Решения для пункта б:");
        Console.WriteLine("Точки пересечения границ:");

        // Пересечение x1 - x2 = 3 и x1 + x2 = 9
        SolveSystem(1, -1, 3, 1, 1, 9, out x1, out x2);
        Console.WriteLine($"1. Пересечение x1 - x2 = 3 и x1 + x2 = 9: ({x1:F2}, {x2:F2})");

        // Пересечение x1 - x2 = 3 и -x1 + x2 = 3
        SolveSystem(1, -1, 3, -1, 1, 3, out x1, out x2);
        Console.WriteLine($"2. Пересечение x1 - x2 = 3 и -x1 + x2 = 3: ({x1:F2}, {x2:F2})");

        // Пересечение x1 + x2 = 9 и -x1 + x2 = 3
        SolveSystem(1, 1, 9, -1, 1, 3, out x1, out x2);
        Console.WriteLine($"3. Пересечение x1 + x2 = 9 и -x1 + x2 = 3: ({x1:F2}, {x2:F2})");

        // Пересечение x1 + x2 = 1.5 с осями
        Console.WriteLine($"4. Пересечение x1 + x2 = 1.5 с осью x1: (1.5, 0)");
        Console.WriteLine($"5. Пересечение x1 + x2 = 1.5 с осью x2: (0, 1.5)");

        Console.WriteLine("\nУгловые точки области допустимых решений:");
        Console.WriteLine("A: (0, 3) - пересечение -x1 + x2 = 3 с осью x2");
        Console.WriteLine("B: (3, 6) - пересечение x1 + x2 = 9 и -x1 + x2 = 3");
        Console.WriteLine("C: (6, 3) - пересечение x1 - x2 = 3 и x1 + x2 = 9");
        Console.WriteLine("D: (3, 0) - пересечение x1 - x2 = 3 с осью x1");
        Console.WriteLine("E: (1.5, 0) - пересечение x1 + x2 = 1.5 с осью x1");
        Console.WriteLine("F: (0, 1.5) - пересечение x1 + x2 = 1.5 с осью x2");

        Console.WriteLine("\nПроверка угловых точек на все ограничения:");
        CheckPoint(0, 3, "A");
        CheckPoint(3, 6, "B");
        CheckPoint(6, 3, "C");
        CheckPoint(3, 0, "D");
        CheckPoint(1.5, 0, "E");
        CheckPoint(0, 1.5, "F");

        Console.WriteLine("\nДля графического построения используйте координаты:");
        Console.WriteLine("Пункт а: треугольник с вершинами (0,0), (1,0), (2,3)");
        Console.WriteLine("Пункт б: пятиугольник с вершинами (0,3), (3,6), (6,3), (3,0), (1.5,0) и (0,1.5)");
    }

    static void SolveSystem(double a1, double b1, double c1, double a2, double b2, double c2, out double x, out double y)
    {
        double det = a1 * b2 - a2 * b1;
        if (Math.Abs(det) < 0.0001)
        {
            x = y = double.NaN;
            return;
        }

        x = (c1 * b2 - c2 * b1) / det;
        y = (a1 * c2 - a2 * c1) / det;
    }

    static void CheckPoint(double x1, double x2, string name)
    {
        bool check1 = x1 - x2 <= 3;
        bool check2 = x1 + x2 <= 9;
        bool check3 = -x1 + x2 >= 3;
        bool check4 = x1 + x2 >= 1.5;
        bool check5 = x1 >= 0;
        bool check6 = x2 >= 0;

        Console.WriteLine($"Точка {name} ({x1}, {x2}): {(check1 && check2 && check3 && check4 && check5 && check6 ? "входит" : "не входит")}");
    }
}