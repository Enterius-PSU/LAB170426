using System;

internal class PremiumCarPurchase : CarPurchase
{
    private double _additionalCost;

    public PremiumCarPurchase() : base()
    {
        _additionalCost = 0.0;
    }

    public PremiumCarPurchase(bool license, bool budget, double cost) : base(license, budget)
    {
        _additionalCost = (cost >= 0) ? cost : 0;
    }

    public PremiumCarPurchase(PremiumCarPurchase other) : base(other)
    {
        _additionalCost = other._additionalCost;
    }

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

    public bool CanAfford()
    {
        return GetHasBudget() && (_additionalCost <= 5000);
    }

    public double GetTotalCost(double basePrice)
    {
        if (basePrice < 0)
        {
            basePrice = 0;
        }
        return basePrice + _additionalCost;
    }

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

    public override string ToString()
    {
        return base.ToString() + $", Additional Cost: {_additionalCost}";
    }
}