using System;

// Базовый класс
internal class CarPurchase
{
    private bool hasLicense;
    private bool hasBudget;

    // Конструктор по умолчанию
    public CarPurchase()
    {
        hasLicense = false;
        hasBudget = false;
    }

    // Конструктор с параметрами
    public CarPurchase(bool license, bool budget)
    {
        hasLicense = license;
        hasBudget = budget;
    }

    // Конструктор копирования
    public CarPurchase(CarPurchase other)
    {
        if (other != null)
        {
            hasLicense = other.hasLicense;
            hasBudget = other.hasBudget;
        }
    }

    // Метод конъюнкции
    public bool Conjunction()
    {
        return hasLicense && hasBudget;
    }

    // Свойства
    public bool GetHasLicense() 
    { 
        return hasLicense; 
    }
    public void SetHasLicense(bool value) 
    { 
        hasLicense = value; 
    }

    public bool GetHasBudget() 
    { 
        return hasBudget; 
    }
    public void SetHasBudget(bool value) 
    { 
        hasBudget = value;
    }

    // Перегрузка ToString
    public override string ToString()
    {
        return $"License: {hasLicense}, Budget: {hasBudget}";
    }
}

// Дочерний класс
internal class PremiumCarPurchase : CarPurchase
{
    private double additionalCost; // доп. расходы

    // Конструкторы
    public PremiumCarPurchase() : base()
    {
        additionalCost = 0.0;
    }

    public PremiumCarPurchase(bool license, bool budget, double cost) : base(license, budget)
    {
        additionalCost = (cost >= 0) ? cost : 0;
    }

    public PremiumCarPurchase(PremiumCarPurchase other) : base(other)
    {
        additionalCost = other.additionalCost;
    }

    // Свойство для additionalCost
    public double GetAdditionalCost() 
    { 
        return additionalCost; 
    }
    public void SetAdditionalCost(double value)
    {
        if (value >= 0) 
        {
            additionalCost = value;
        }
        else 
        {
            additionalCost = 0;
        }
    }

    // Метод 1: может ли позволить
    public bool CanAfford()
    {
        return GetHasBudget() && (additionalCost <= 5000);
    }

    // Метод 2: полная стоимость
    public double GetTotalCost(double basePrice)
    {
        if (basePrice < 0) 
        {
            basePrice = 0;
        }
        return basePrice + additionalCost;
    }

    // Метод 3: рекомендация
    public string GetRecommendation()
    {
        if (GetHasLicense() && GetHasBudget() && additionalCost <= 3000)
        {
            return "Рекомендуется к покупке премиум-автомобиль.";
        }
        else if (GetHasLicense() && GetHasBudget())
        {
            return "Бюджет позволяет, но доп. расходы высоки – рассмотрите стандартную комплектацию.";
        }
        else if (!GetHasLicense())
        {
            return "Необходимо получить водительское удостоверение.";
        }
        else
        {
            return "Недостаточно бюджета для премиум-автомобиля.";
        }
    }

    public override string ToString()
    {
        return base.ToString() + $", Additional Cost: {additionalCost}";
    }
}

// Тестирование
internal class Program
{
    // Безопасное чтение bool
    static bool ReadBool(string prompt)
    {
        bool result;
        while (true)
        {
            Console.Write(prompt);
            string input = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(input))
            {
                Console.WriteLine("Ошибка: ввод не может быть пустым!");
                continue;
            }

            if (bool.TryParse(input, out result))
            {
                break;
            }
            else
            {
                Console.WriteLine("Ошибка: необходимо ввести true или false!");
            }
        }
        return result;
    }

    // Безопасное чтение double
    static double ReadDouble(string prompt)
    {
        double result;
        while (true)
        {
            Console.Write(prompt);
            string input = Console.ReadLine();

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

            if (result < 0)
            {
                Console.WriteLine("Ошибка: значение не может быть отрицательным!");
                continue;
            }

            break;
        }
        return result;
    }

    private static void Main(string[] args)
    {
        // Тестирование базового класса
        // Конструктор по умолчанию
        CarPurchase car1 = new CarPurchase();
        Console.WriteLine($"car1: {car1}");
        Console.WriteLine($"Конъюнкция: {car1.Conjunction()}");

        // Конструктор с параметрами
        CarPurchase car2 = new CarPurchase(true, true);
        Console.WriteLine($"\ncar2: {car2}");
        Console.WriteLine($"Конъюнкция: {car2.Conjunction()}");

        // Конструктор копирования
        CarPurchase car3 = new CarPurchase(car2);
        Console.WriteLine($"\ncar3 (копия car2): {car3}");

        // Изменение оригинального
        car2.SetHasBudget(false);
        Console.WriteLine($"После изменения car2: {car2}");
        Console.WriteLine($"car3 остался: {car3}");

        // Тестирование дочернего класса
        // Конструктор с параметрами
        PremiumCarPurchase prem1 = new PremiumCarPurchase(true, true, 4500);
        Console.WriteLine($"prem1: {prem1}");
        Console.WriteLine($"Может позволить? {prem1.CanAfford()}");
        Console.WriteLine($"Полная стоимость при цене 20000: {prem1.GetTotalCost(20000)}");
        Console.WriteLine($"Рекомендация: {prem1.GetRecommendation()}");

        // Конструктор копирования
        Console.WriteLine();
        bool premLic = ReadBool("Введите наличие прав для премиум-автомобиля: ");
        bool premBud = ReadBool("Введите наличие бюджета для премиум-автомобиля: ");
        double addCost = ReadDouble("Введите дополнительные расходы: ");
        PremiumCarPurchase premCar = new PremiumCarPurchase(premLic, premBud, addCost);
        Console.WriteLine($"\n{premCar}");
        Console.WriteLine($"Может позволить?: {premCar.CanAfford()}");

        double basePrice = ReadDouble("Введите базовую цену автомобиля: ");
        Console.WriteLine($"Полная стоимость: {premCar.GetTotalCost(basePrice)}");
        Console.WriteLine($"Рекомендация: {premCar.GetRecommendation()}");

        // Тестирование конструктора копирования дочернего класса
        PremiumCarPurchase premCopy = new PremiumCarPurchase(premCar);
        Console.WriteLine($"\nКопия премиум-автомобиля: {premCopy}");
        premCar.SetAdditionalCost(8000);
        Console.WriteLine($"После изменения доп. расходов оригинала: {premCar}");
        Console.WriteLine($"Копия осталась прежней: {premCopy}");
    }
}
