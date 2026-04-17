// Кушев Александр БАС-2
// Лабораторная работа №6 (Задание №1)

using System;

internal class CarPurchase
{
    private bool _hasLicense;
    private bool _hasBudget;

    // По умолчанию.
    public CarPurchase()
    {
        _hasLicense = false;
        _hasBudget = false;
    }

    // С параметрами.
    public CarPurchase(bool license, bool budget)
    {
        _hasLicense = license;
        _hasBudget = budget;
    }

    // С копированием.
    public CarPurchase(CarPurchase other)
    {
        if (other != null)
        {
            _hasLicense = other._hasLicense;
            _hasBudget = other._hasBudget;
        }
    }

    // Есть ли лицензия и деньги на покупку.
    public bool Conjunction()
    {
        return _hasLicense && _hasBudget;
    }

    // Get, Set для получения и изменения лицензии и бюджета.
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

    // Для вывода.
    public override string ToString()
    {
        return $"License: {_hasLicense}, Budget: {_hasBudget}";
    }
}