// Кушев Александр БАС-2
// Лабораторная работа №6 (Задание №1)

using System;

internal class Program
{
    private static bool ReadBool(string prompt)
    {
        bool result;
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();  // допускаем null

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

            if (result < 0)
            {
                Console.WriteLine("Ошибка: значение не может быть отрицательным!");
                continue;
            }

            break;
        }
        return result;
    }

    private static void Main()
    {
        // Тестирование базового класса
        CarPurchase car1 = new CarPurchase();
        Console.WriteLine($"car1: {car1}");
        Console.WriteLine($"Конъюнкция: {car1.Conjunction()}");

        CarPurchase car2 = new CarPurchase(true, true);
        Console.WriteLine($"\ncar2: {car2}");
        Console.WriteLine($"Конъюнкция: {car2.Conjunction()}");

        CarPurchase car3 = new CarPurchase(car2);
        Console.WriteLine($"\ncar3 (копия car2): {car3}");

        car2.SetHasBudget(false);
        Console.WriteLine($"После изменения car2: {car2}");
        Console.WriteLine($"car3 остался: {car3}");

        PremiumCarPurchase prem1 = new PremiumCarPurchase(true, true, 4500);
        Console.WriteLine($"\nprem1: {prem1}");
        Console.WriteLine($"Может позволить? {prem1.CanAfford()}");
        Console.WriteLine($"Полная стоимость при цене 20000: {prem1.GetTotalCost(20000)}");
        Console.WriteLine($"Рекомендация: {prem1.GetRecommendation()}");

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

        PremiumCarPurchase premCopy = new PremiumCarPurchase(premCar);
        Console.WriteLine($"\nКопия премиум-автомобиля: {premCopy}");
        premCar.SetAdditionalCost(8000);
        Console.WriteLine($"После изменения доп. расходов оригинала: {premCar}");
        Console.WriteLine($"Копия осталась прежней: {premCopy}");
    }
}