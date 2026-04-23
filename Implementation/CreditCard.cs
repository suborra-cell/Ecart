using System;
using ShoppingCart.Interfaces;

namespace ShoppingCart.Implementation;

class CreditCard : IPayment
{
    public void Pay(double amount)
    {
        Console.WriteLine($"Paid {amount} using Credit Card");
    }
}