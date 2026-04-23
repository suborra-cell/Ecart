using System;
using ShoppingCart.Interfaces;

namespace ShoppingCart.Implementation;

class UPI : IPayment
{
    public void Pay(double amount)
    {
        Console.WriteLine($"Paid {amount} using UPI");
    }
}