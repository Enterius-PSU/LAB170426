using System;

internal class CarPurchase
{
    private bool _hasLicense;
    private bool _hasBudget;

    public CarPurchase()
    {
        _hasLicense = false;
        _hasBudget = false;
    }

    public CarPurchase(bool license, bool budget)
    {
        _hasLicense = license;
        _hasBudget = budget;
    }

    public CarPurchase(CarPurchase other)
    {
        if (other != null)
        {
            _hasLicense = other._hasLicense;
            _hasBudget = other._hasBudget;
        }
    }

    public bool Conjunction()
    {
        return _hasLicense && _hasBudget;
    }

    public bool GetHasLicense()
    {
        return _hasLicense;
    }

    public void SetHasLicense(bool value)
    {
        _hasLicense = value;
    }

    public bool GetHasBudget()
    {
        return _hasBudget;
    }

    public void SetHasBudget(bool value)
    {
        _hasBudget = value;
    }

    public override string ToString()
    {
        return $"License: {_hasLicense}, Budget: {_hasBudget}";
    }
}