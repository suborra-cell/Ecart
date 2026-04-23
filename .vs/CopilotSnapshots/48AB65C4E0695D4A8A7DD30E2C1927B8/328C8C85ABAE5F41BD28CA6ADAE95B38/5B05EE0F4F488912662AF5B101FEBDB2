using System;
using System.Collections.Generic;
using ShoppingCart.Model;
using ShoppingCart.Implementation;
using ShoppingCart.Interfaces;  

namespace ShoppingCart;

// <summary>
// Represents the main program that simulates a simple shopping cart application.
// </summary>
class Program
    {

        static void Main(string[] args)
        {
         // Initialize a list of products available for purchase
        List<Product> products = new List<Product>()
            {
                new Product(1, "Laptop", 50000),
                new Product(2, "Mobile", 20000),
                new Product(3, "Headphones", 2000)
            };

            // Initialize a new shopping cart
            Cart cart = new Cart();

            // Main loop to display menu and handle user input
            while (true)
            {
                // Display menu options
                Console.WriteLine("\n1. View Products");
                Console.WriteLine("2. Add to Cart");
                Console.WriteLine("3. Remove from Cart");
                Console.WriteLine("4. View Cart");
                Console.WriteLine("5. Place Order");
                Console.WriteLine("6. Clear Cart");
                Console.WriteLine("7. Exit");

                // Prompt user for their choice
                Console.Write("Choose option: ");
                int choice = Convert.ToInt32(Console.ReadLine());

                // Handle user choice using a switch statement
                switch (choice)
                {
                    case 1:
                        // Display available products
                        Console.WriteLine("\n--- Products ---");
                        foreach (var p in products)
                        {
                            Console.WriteLine($"{p.Id}. {p.Name} - {p.Price}");
                        }
                        break;

                    case 2:
                        // Add product to cart
                        Console.Write("Enter Product Id: ");
                        int addId = Convert.ToInt32(Console.ReadLine());
                        var addProduct = products.Find(p => p.Id == addId);
                        if (addProduct != null)
                            cart.AddProduct(addProduct);
                        break;

                    case 3:
                        // Remove product from cart
                        Console.Write("Enter Product Id to remove: ");
                        int removeId = Convert.ToInt32(Console.ReadLine());
                        cart.RemoveProduct(removeId);
                        break;

                    case 4:
                        // View cart items
                        cart.ViewCart();
                        break;

                    case 5:
                        // Place order and choose payment method
                        Console.WriteLine("Choose Payment method: 1.Credit Card 2.UPI");
                        int payChoice = Convert.ToInt32(Console.ReadLine());

                        IPayment payment;
                        if (payChoice == 1)
                            payment = new CreditCard();
                        else
                            payment = new UPI();

                        payment.Pay(cart.TotalPrice());
                        Console.WriteLine("Order Placed Successfully!");
                        break;
                    case 6:
                        // Clear the cart
                        cart.ClearCart();
                        break;

                    case 7:
                      return;

                    default: 
                        Console.WriteLine("Invalid option. Please try again.");
                        break;

                }
            }

        }

    }

