using System;

class UPI : IPayment
{
    public void Pay(double amount)
    {
        Console.WriteLine($"Paid {amount} using UPI");
    }
}