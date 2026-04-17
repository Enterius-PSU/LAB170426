// Кушев Александр БАС-2
// Лабораторная работа №6 (Задание №2 и №3)

using System;

internal sealed class Triangle
{
    private double _a;
    private double _b;
    private double _c;

    // По умолчанию.
    public Triangle()
    {
        _a = _b = _c = 1.0;
    }

    // С параметрами.
    public Triangle(double sideA, double sideB, double sideC)
    {
        SetSides(sideA, sideB, sideC);
    }

    // С копированием.
    public Triangle(Triangle other)
    {
        if (other != null)
        {
            _a = other._a;
            _b = other._b;
            _c = other._c;
        }
    }

    // Задавание сторон треугольника.
    public void SetSides(double sideA, double sideB, double sideC)
    {
        if (sideA > 0 && sideB > 0 && sideC > 0)
        {
            _a = sideA;
            _b = sideB;
            _c = sideC;
        }
        else
        {
            throw new ArgumentException("Все стороны должны быть положительными числами!");
        }
    }

    // Get, Set для стороны A треугольника.
    public double GetA()
    {
        return _a;
    }

    public void SetA(double value)
    {
        if (value > 0)
        {
            _a = value;
        }
        else
        {
            throw new ArgumentException("Сторона должна быть положительной!");
        }
    }

    // Get, Set для стороны A треугольника.
    public double GetB()
    {
        return _b;
    }

    public void SetB(double value)
    {
        if (value > 0)
        {
            _b = value;
        }
        else
        {
            throw new ArgumentException("Сторона должна быть положительной!");
        }
    }

    // Get, Set для стороны A треугольника.
    public double GetC()
    {
        return _c;
    }

    public void SetC(double value)
    {
        if (value > 0)
        {
            _c = value;
        }
        else
        {
            throw new ArgumentException("Сторона должна быть положительной!");
        }
    }

    // Существует ли треугольник с данными сторонами?
    public bool Exists()
    {
        return (_a + _b > _c) && (_a + _c > _b) && (_b + _c > _a);
    }

    // Расчет площади.
    private double CalculateArea()
    {
        if (!Exists())
        {
            return 0;
        }
        double p = (_a + _b + _c) / 2;
        return Math.Sqrt(p * (p - _a) * (p - _b) * (p - _c));
    }

    // Вывод.
    public override string ToString()
    {
        return $"Triangle: a={_a}, b={_b}, c={_c}, exists={Exists()}";
    }

    // Расчет площади через унарный оператор.
    public static double operator -(Triangle t)
    {
        if (t == null)
        {
            return 0;
        }
        return t.CalculateArea();
    }

    // Неявный расчет периметра треугольника.
    public static implicit operator double(Triangle t)
    {
        if (t == null)
        {
            return 0;
        }
        return t._a + t._b + t._c;
    }

    // Явная проверка на существование треугольника с заданными сторонами.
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