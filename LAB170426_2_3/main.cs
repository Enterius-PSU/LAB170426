using System;

internal class Triangle
{
    private double a;
    private double b;
    private double c;

    // Конструктор по умолчанию
    public Triangle()
    {
        a = b = c = 1.0;
    }

    // Конструктор с параметрами
    public Triangle(double sideA, double sideB, double sideC)
    {
        SetSides(sideA, sideB, sideC);
    }

    // Конструктор копирования
    public Triangle(Triangle other)
    {
        if (other != null)
        {
            a = other.a;
            b = other.b;
            c = other.c;
        }
    }

    // Метод установки сторон с проверкой
    public void SetSides(double sideA, double sideB, double sideC)
    {
        if (sideA > 0 && sideB > 0 && sideC > 0)
        {
            a = sideA;
            b = sideB;
            c = sideC;
        }
        else
        {
            throw new ArgumentException("Все стороны должны быть положительными числами!");
        }
    }

    // Свойства
    public double GetA() 
    { 
        return a; 
    }
    public void SetA(double value)
    {
        if (value > 0) 
        {
            a = value;
        }
        else
        {
            throw new ArgumentException("Сторона должна быть положительной!");
        }
    }

    public double GetB() 
    { 
        return b; 
    }
    public void SetB(double value)
    {
        if (value > 0) 
        {
            b = value;
        }
        else
        {
            throw new ArgumentException("Сторона должна быть положительной!");  
        }
    }

    public double GetC() 
    { 
        return c; 
    }
    public void SetC(double value)
    {
        if (value > 0) 
        {
            c = value;
        }
        else 
        {
            throw new ArgumentException("Сторона должна быть положительной!");
        }
    }

    // Метод проверки существования треугольника
    public bool Exists()
    {
        return (a + b > c) && (a + c > b) && (b + c > a);
    }

    // Вычисление площади
    private double CalculateArea()
    {
        if (!Exists()) {
            return 0;
        }
        double p = (a + b + c) / 2;
        return Math.Sqrt(p * (p - a) * (p - b) * (p - c));
    }

    // Перегрузка ToString
    public override string ToString()
    {
        return $"Triangle: a={a}, b={b}, c={c}, exists={Exists()}";
    }

    // Унарный оператор - (площадь)
    public static double operator -(Triangle t)
    {
        if (t == null) 
        {
            return 0;
        }
        return t.CalculateArea();
    }

    // Неявное приведение к double (периметр)
    public static implicit operator double(Triangle t)
    {
        if (t == null) 
        {
            return 0;
        }
        return t.a + t.b + t.c;
    }

    // Явное приведение к bool (существует ли)
    public static explicit operator bool(Triangle t)
    {
        if (t == null) 
        {
            return false;
        }
        return t.Exists();
    }

    // Бинарные операторы сравнения площадей
    public static bool operator <(Triangle t1, Triangle t2)
    {
        if (ReferenceEquals(t1, null) || ReferenceEquals(t2, null))
        {
            throw new ArgumentNullException();
        }
        return t1.CalculateArea() < t2.CalculateArea();
    }

    public static bool operator >(Triangle t1, Triangle t2)
    {
        if (ReferenceEquals(t1, null) || ReferenceEquals(t2, null))
        {
            throw new ArgumentNullException();
        }
        return t1.CalculateArea() > t2.CalculateArea();
    }
}

internal class Program
{
    static double ReadDouble(string prompt)
    {
        double result;
        while (true)
        {
            Console.Write(prompt);
            string input = Console.ReadLine();

            // Проверка на null или пустую строку
            if (string.IsNullOrWhiteSpace(input))
            {
                Console.WriteLine("Ошибка: ввод не может быть пустым!");
                continue;
            }

            // Попытка преобразования в double
            if (!double.TryParse(input, out result))
            {
                Console.WriteLine("Ошибка: необходимо ввести число!");
                continue;
            }

            // Проверка на положительность
            if (result <= 0)
            {
                Console.WriteLine("Ошибка: сторона треугольника должна быть строго больше 0!");
                continue;
            }

            // Все проверки пройдены
            break;
        }
        return result;
    }
    
    private static void Main(string[] args)
    {
        try
        {
            // Ввод с клавиатуры с проверкой
            Console.WriteLine("Введите длины сторон треугольника:");
            double sideA = ReadDouble("Сторона a: ");
            double sideB = ReadDouble("Сторона b: ");
            double sideC = ReadDouble("Сторона c: ");
            Console.WriteLine();

            Triangle t = new Triangle(sideA, sideB, sideC);

            // Метод Exists
            Console.WriteLine($"Можно построить треугольник: {t.Exists()}");

            // Унарный оператор -
            double area = -t;
            Console.WriteLine($"Площадь: {area:F2}");

            // Неявное приведение к double (периметр)
            double perimeter = t;
            Console.WriteLine($"Периметр: {perimeter:F2}");

            // Явное приведение к bool
            bool exists = (bool)t;
            Console.WriteLine($"Явное приведение к bool: {exists}");

            // Сравнение двух треугольников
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
