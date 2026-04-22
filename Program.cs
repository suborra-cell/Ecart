using System;
using System.Collections.Generic;

namespace ConsoleApp1;

    class Program
    {

        static void Main(string[] args)
        {

            List<Product> products = new List<Product>()
            {
                new Product(1, "Laptop", 50000),
                new Product(2, "Mobile", 20000),
                new Product(3, "Headphones", 2000)
            };

            Cart cart = new Cart();

            while (true)
            {
                Console.WriteLine("\n1. View Products");
                Console.WriteLine("2. Add to Cart");
                Console.WriteLine("3. Remove from Cart");
                Console.WriteLine("4. View Cart");
                Console.WriteLine("5. Place Order");
                Console.WriteLine("6. Clear Cart");
                Console.WriteLine("7. Exit");

                Console.Write("Choose option: ");
                int choice = Convert.ToInt32(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        Console.WriteLine("\n--- Products ---");
                        foreach (var p in products)
                        {
                            Console.WriteLine($"{p.Id}. {p.Name} - ₹{p.Price}");
                        }
                        break;

                    case 2:
                        Console.Write("Enter Product Id: ");
                        int addId = Convert.ToInt32(Console.ReadLine());
                        var addProduct = products.Find(p => p.Id == addId);
                        if (addProduct != null)
                            cart.AddProduct(addProduct);
                        break;

                    case 3:
                        Console.Write("Enter Product Id to remove: ");
                        int removeId = Convert.ToInt32(Console.ReadLine());
                        cart.RemoveProduct(removeId);
                        break;

                    case 4:
                        cart.ViewCart();
                        break;

                    case 5:
                        Console.WriteLine("Choose Payment method: 1.Credit Card 2.UPI");
                        int payChoice = Convert.ToInt32(Console.ReadLine());

                        IPayment payment;
                        if (payChoice == 1)
                            payment = new CreaditCard();
                        else
                            payment = new UPI();

                        payment.Pay(cart.TotalPrice());
                        Console.WriteLine("Order Placed Successfully!");
                        break;
                    case 6:
                        cart.ClearCart();
                        break;

                    case 7:
                        return;
                        break;

                }
            }

        }

    }

