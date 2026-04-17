// Кушев Александр БАС-2
// Лабораторная работа №6 (Задание №1)

using System;

internal class PremiumCarPurchase : CarPurchase
{
    // Надбавка за автомобиль.
    private double _additionalCost;

    // По умолчанию.
    public PremiumCarPurchase() : base()
    {
        _additionalCost = 0.0;
    }

    // С параметрами.
    public PremiumCarPurchase(bool license, bool budget, double cost) : base(license, budget)
    {
        _additionalCost = (cost >= 0) ? cost : 0;
    }

    // С копированием.
    public PremiumCarPurchase(PremiumCarPurchase other) : base(other)
    {
        _additionalCost = other._additionalCost;
    }

    // Get, Set для надбавки за автомобиль.
    public double GetAdditionalCost()
    {
        return _additionalCost;
    }

    public void SetAdditionalCost(double value)
    {
        if (value >= 0)
        {
            _additionalCost = value;
        }
        else
        {
            _additionalCost = 0;
        }
    }

    // Может ли купить?
    public bool CanAfford()
    {
        return GetHasBudget() && (_additionalCost <= 5000);
    }

    // Получение итогового ценника.
    public double GetTotalCost(double basePrice)
    {
        if (basePrice < 0)
        {
            basePrice = 0;
        }
        return basePrice + _additionalCost;
    }

    // Рекомендации для покупателя.
    public string GetRecommendation()
    {
        if (GetHasLicense() && GetHasBudget() && _additionalCost <= 3000)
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

    // Для вывода.
    public override string ToString()
    {
        return base.ToString() + $", Additional Cost: {_additionalCost}";
    }
}