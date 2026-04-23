using System;

namespace ShoppingCart.Model;

// <summary>
// Represents a product with an ID, name, and price.
// </summary>
public class Product
{

    public int Id { get; private set; }
    public string Name { get; private set; }
    public double Price { get; private set; }

    public Product(int id, string name, double price)
    {
        Name = name;
        Price = price;
        Id = id;
    }

}
