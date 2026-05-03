using System;
using System.Collections.Generic;

namespace Homework_8
{
    class Program
    {
        static void Main(string[] args)
        {
            Product p1 = new Product("Laptop", 999.99m, 5);
            Product p2 = new Product("Smartphone", 499.99m, 10);
            Product p3 = new Product("Book", 199.99m, 15);

            Category electronics = new Category("Electronics", new Product[] { p1, p2 });
            Category books = new Category("Books", new Product[] { p3 });
            electronics.ShowProducts();
            books.ShowProducts();
            Cart cart = new Cart();
            cart.OnProductAdded += (products) =>
            {
                Console.WriteLine("Products in cart:");
                foreach (var product in products)
                {
                    Console.WriteLine($"- {product.Name}");
                }
            };
            User user = new User("john_doe", "password123");
            if (user.Cart != null)
            {
                user.Cart.AddProduct(p1);
                user.Cart.AddProduct(p3);
            }
        }
        class Product
        {
            public string Name { get; set; }
            public decimal Price { get; set; }
            public int Quantity { get; set; }
            public Product(string name, decimal price, int quantity)
            {
                Name = name;
                Price = price;
                Quantity = quantity;
            }
        }
        class Category
        {
            public string Name { get; set; }
            public Product[] Products { get; set; }
            public Category(string name, Product[] products)
            {
                Name = name;
                Products = products;
            }
            public void ShowProducts()
            {
                Console.WriteLine($"Category: {Name}");
                foreach (var product in Products)
                {
                    Console.WriteLine($"Product: {product.Name}, Price: {product.Price}, Quantity: {product.Quantity}");
                }
            }
        }
        class Cart
        {
            private Product[] items = new Product[10];
            private int count = 0;
            public event Action<Product[]> OnProductAdded;
            public void AddProduct(Product product)
            {
                if (count < items.Length)
                {
                    items[count++] = product;

                    OnProductAdded?.Invoke(GetItems());
                }
            }
            public Product[] GetItems()
            {
                Product[] result = new Product[count];
                for (int i = 0; i < count; i++)
                    result[i] = items[i];

                return result;
            }
        }
        class User
        {
            public string Login { get; set; }
            public string Password { get; set; }
            public Cart Cart { get; set; }
            public User(string login, string password)
            {
                Login = login;
                Password = password;
                Cart = new Cart();
            }
        }
    }
}
