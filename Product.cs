using System;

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
