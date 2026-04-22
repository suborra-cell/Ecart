using System;
using System.Collections.Generic;

public class Cart
{

	List<Product> items = new List<Product>();

	public void AddProduct(Product product)
	{
		items.Add(product);
    }

	public void RemoveProduct(int id)
	{
		Product product = items.Find(items => items.Id == id);
		if(product != null)
		{
			items.Remove(product);
		}
    }

	public void ViewCart()
	{
		foreach (var item in items)
		{
			Console.WriteLine($" {item.Id}  Product : {item.Name} - {item.Price} ");
		}
	}

	public double TotalPrice()
	{
		double total = 0;
		foreach (var item in items)
		{
			total += item.Price;
		}
        return total;
    }
		
	public void ClearCart()
	{
		items.Clear();
		Console.WriteLine("Cart is cleared.");
    }

}
