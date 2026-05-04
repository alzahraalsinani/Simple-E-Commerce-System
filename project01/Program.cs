namespace project01
{
    class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public double Price { get; set; }
        public int Quantity { get; set; }

        public Product(int id, string name, double price, int quantity)
        {
            Id = id;
            Name = name;
            Price = price;
            Quantity = quantity;
        }

        public override string ToString()
        {

            return $"[ID: {Id}] {Name,-15} | Price: ${Price,7:N2} | Stock: {Quantity}";
        }
    }

    class Program
    {
        static List<Product> products = new List<Product>();
        static List<Product> cart = new List<Product>();

        static void Main(string[] args)
        {

            products.Add(new Product(101, "Laptop", 999.99, 10));
            products.Add(new Product(102, "Mouse", 25.50, 50));

            bool exit = false;
            while (!exit)
            {
                Console.WriteLine("\n Menu:");
                Console.WriteLine("1. Add Product");
                Console.WriteLine("2. View All Products");
                Console.WriteLine("3. Search Product");
                Console.WriteLine("4. Add to Cart");
                Console.WriteLine("5. View Cart (Recursion)");
                Console.WriteLine("6. Checkout");
                Console.WriteLine("7. Exit");
                Console.Write("Select an option: ");

                string choice = Console.ReadLine();


                try
                {
                    switch (choice)
                    {
                        case "1": AddProduct(); break;
                        case "2": ViewProducts(); break;
                        case "3": SearchMenu(); break;
                        case "4": AddToCartProcess(); break;
                        case "5":
                            Console.WriteLine("\nYour Shopping Cart");
                            ViewCartRecursive(0);
                            break;
                        case "6": Checkout(); break;
                        case "7": exit = true; break;
                        default: Console.WriteLine("Invalid choice!"); break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                }
            }
        }

        static void AddProduct()
        {
            Console.Write("Enter ID: "); int id = int.Parse(Console.ReadLine());
            Console.Write("Enter Name: "); string name = Console.ReadLine();
            Console.Write("Enter Price: "); double price = double.Parse(Console.ReadLine());
            Console.Write("Enter Quantity: "); int qty = int.Parse(Console.ReadLine());

            products.Add(new Product(id, name, price, qty));
            Console.WriteLine("Product added successfully!");
        }

        static void ViewProducts()
        {
            Console.WriteLine("\nAvailable Products:");
            products.ForEach(p => Console.WriteLine(p));
        }


        static void SearchProduct(int id)
        {
            var p = products.FirstOrDefault(x => x.Id == id);
            Console.WriteLine(p != null ? p.ToString() : "Product not found.");
        }


        static void SearchProduct(string name)
        {
            var p = products.FirstOrDefault(x => x.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
            Console.WriteLine(p != null ? p.ToString() : "Product not found.");
        }

        static void SearchMenu()
        {
            Console.Write("Search by (1) ID or (2) Name? ");
            string type = Console.ReadLine();
            if (type == "1")
            {
                Console.Write("Enter ID: ");
                SearchProduct(int.Parse(Console.ReadLine()));
            }
            else
            {
                Console.Write("Enter Name: ");
                SearchProduct(Console.ReadLine());
            }
        }

        static bool TryGetProduct(int id, out Product foundProduct)
        {
            foundProduct = products.FirstOrDefault(p => p.Id == id);
            return foundProduct != null;
        }


        static void UpdateStock(ref int stock, int amount)
        {
            if (stock >= amount) stock -= amount;
        }

        static void AddToCartProcess()
        {
            Console.Write("Enter Product ID to add to cart: ");
            int id = int.Parse(Console.ReadLine());

            if (TryGetProduct(id, out Product p)) // Using out
            {
                Console.Write($"How many {p.Name}s? ");
                int qty = int.Parse(Console.ReadLine());

                if (p.Quantity >= qty)
                {
                    int currentStock = p.Quantity;
                    UpdateStock(ref currentStock, qty); // Using ref
                    p.Quantity = currentStock;

                    cart.Add(new Product(p.Id, p.Name, p.Price, qty));
                    Console.WriteLine("Item added to cart.");
                }
                else Console.WriteLine("Insufficient quantity!");
            }
            else Console.WriteLine("Product not found.");
        }

        static void ViewCartRecursive(int index)
        {
            if (cart.Count == 0) { Console.WriteLine("Cart is empty."); return; }
            if (index >= cart.Count) return;

            Console.WriteLine(cart[index]);
            ViewCartRecursive(index + 1);
        }

        static void Checkout()
        {
            double total = 0;
            foreach (var item in cart) total += item.Price * item.Quantity;

            Console.WriteLine($"\nProcessing payment for ${total:N2}...");
            Console.WriteLine("Checkout complete. Thank you.");
            cart.Clear();
        }
    }
}
