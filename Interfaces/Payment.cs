using System;

namespace ShoppingCart.Interfaces;

// <summary>
// Represents a payment method interface that defines a method for processing payments.
// </summary>
interface IPayment
{
    public void Pay(double amount);
}