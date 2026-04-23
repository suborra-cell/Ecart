using System;
using System.Collections.Generic;
using ShoppingCart.Model;

namespace ShoppingCart.Implementation;

// <summary>
// Represents a shopping cart that can hold products, calculate total price, and manage items.
// </summary>
public class Cart
{
    // <summary>
    // List to hold the products added to the cart.
    // </summary>
    List<Product> items = new List<Product>();

    // Adds a product to the cart.
    public void AddProduct(Product product)
	{
		items.Add(product);
    }


    // Removes a product from the cart by its ID.
    public void RemoveProduct(int id)
	{
		Product product = items.Find(items => items.Id == id);
		if(product != null)
		{
			items.Remove(product);
		}
    }


    // Displays the contents of the cart, including product ID, name, and price.
    public void ViewCart()
	{
		foreach (var item in items)
		{
			Console.WriteLine($" {item.Id}  Product : {item.Name} - {item.Price} ");
		}
	}


    // Calculates the total price of all products in the cart.
    public double TotalPrice()
	{
		double total = 0;
		foreach (var item in items)
		{
			total += item.Price;
		}
        return total;
    }

    // Clears all items from the cart.
    public void ClearCart()
	{
		items.Clear();
		Console.WriteLine("Cart is cleared.");
    }

}
