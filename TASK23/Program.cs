// Кушев Александр БАС-2
// Лабораторная работа №6 (Задание №2 и №3)

using System;

internal class Program
{
    // Чтение вещественного числа с проверкой.
    private static double ReadDouble(string prompt)
    {
        double result;
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(input))
            {
                Console.WriteLine("Ошибка: ввод не может быть пустым!");
                continue;
            }

            if (!double.TryParse(input, out result))
            {
                Console.WriteLine("Ошибка: необходимо ввести число!");
                continue;
            }

            if (result <= 0)
            {
                Console.WriteLine("Ошибка: сторона треугольника должна быть строго больше 0!");
                continue;
            }

            break;
        }
        return result;
    }

    private static void Main()
    {
        try
        {
            Console.WriteLine("Введите длины сторон треугольника:");
            double sideA = ReadDouble("Сторона a: ");
            double sideB = ReadDouble("Сторона b: ");
            double sideC = ReadDouble("Сторона c: ");
            Console.WriteLine();

            Triangle t = new Triangle(sideA, sideB, sideC);

            Console.WriteLine($"Можно построить треугольник: {t.Exists()}");

            double area = -t;
            Console.WriteLine($"Площадь: {area:F2}");

            double perimeter = t;
            Console.WriteLine($"Периметр: {perimeter:F2}");

            bool exists = (bool)t;
            Console.WriteLine($"Явное приведение к bool: {exists}");

            Triangle t1 = new Triangle(3, 4, 5);
            Triangle t2 = new Triangle(5, 5, 6);
            Console.WriteLine($"\nt1: {t1}, площадь = {-t1:F2}");
            Console.WriteLine($"t2: {t2}, площадь = {-t2:F2}");
            Console.WriteLine($"t1 < t2 ? {t1 < t2}");
            Console.WriteLine($"t1 > t2 ? {t1 > t2}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка: {ex.Message}");
        }
    }
}
