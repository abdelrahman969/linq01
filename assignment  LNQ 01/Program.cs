


//----------------------------------------------------------------LINQ - Restriction Operators--------------------------------


//using System;
//using System.Collections.Generic;
//using System.Linq;

//class Product
//{
//    public string ProductName { get; set; }
//    public int UnitsInStock { get; set; }
//    public decimal UnitPrice { get; set; }
//}

//class Program
//{
//    static void Main()
//    {

//        List<Product> products = new List<Product>
//        {
//            new Product { ProductName = "Laptop", UnitsInStock = 0, UnitPrice = 5.00m },
//            new Product { ProductName = "Mouse", UnitsInStock = 10, UnitPrice = 2.50m },
//            new Product { ProductName = "Keyboard", UnitsInStock = 5, UnitPrice = 4.00m },
//            new Product { ProductName = "Monitor", UnitsInStock = 0, UnitPrice = 6.00m }
//        };

//        while (true)
//        {
//            Console.WriteLine("\n=== Select an Operation ===");
//            Console.WriteLine("1. Display products that are out of stock");
//            Console.WriteLine("2. Display products that are in stock and cost more than 3.00");
//            Console.WriteLine("3. Display digits whose name length is shorter than their value");
//            Console.WriteLine("4. Exit");
//            Console.Write("Enter your choice (1-4): ");

//            string choice = Console.ReadLine();

//            if (choice == "4")
//            {
//                Console.WriteLine("Exiting. Thank you!");
//                break;
//            }

//            switch (choice)
//            {
//                // 1. Find all products that are out of stock
//                case "1":
//                    Console.WriteLine("\nProducts Out of Stock:");
//                    var outOfStockProducts = products
//                        .Where(p => p.UnitsInStock == 0)
//                        .Select(p => p.ProductName);

//                    foreach (var product in outOfStockProducts)
//                    {
//                        Console.WriteLine(product);
//                    }
//                    break;

//                // 2. Find all products that are in stock and cost more than 3.00 per unit
//                case "2":
//                    Console.WriteLine("\nProducts In Stock Costing More Than 3.00:");
//                    var inStockExpensiveProducts = products
//                        .Where(p => p.UnitsInStock > 0 && p.UnitPrice > 3.00m)
//                        .Select(p => new { p.ProductName, p.UnitPrice, p.UnitsInStock });

//                    foreach (var product in inStockExpensiveProducts)
//                    {
//                        Console.WriteLine($"Product: {product.ProductName}, Price: {product.UnitPrice}, Stock: {product.UnitsInStock}");
//                    }
//                    break;

//                // 3. Return digits whose name is shorter than their value
//                case "3":
//                    Console.WriteLine("\nDigits with Name Length Shorter Than Value:");
//                    string[] Arr = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };
//                    var shortNamedDigits = Arr
//                        .Select((name, index) => new { Name = name, Value = index, Length = name.Length })
//                        .Where(x => x.Length < x.Value)
//                        .Select(x => x.Name);

//                    foreach (var digit in shortNamedDigits)
//                    {
//                        Console.WriteLine(digit);
//                    }
//                    break;

//                default:
//                    Console.WriteLine("\nInvalid choice, please try again!");
//                    break;
//            }
//        }
//    }
//}


//----------------------------------------------------------------LINQ - Element Operators --------------------------------


//using System;
//using System.Collections.Generic;
//using System.Linq;

//class Product
//{
//    public string ProductName { get; set; }
//    public int UnitsInStock { get; set; }
//    public decimal UnitPrice { get; set; }
//}

//class Program
//{
//    static void Main()
//    {
//        List<Product> products = new List<Product>
//        {
//            new Product { ProductName = "Laptop", UnitsInStock = 0, UnitPrice = 1200.00m },
//            new Product { ProductName = "Mouse", UnitsInStock = 10, UnitPrice = 25.00m },
//            new Product { ProductName = "Keyboard", UnitsInStock = 5, UnitPrice = 1500.00m },
//            new Product { ProductName = "Monitor", UnitsInStock = 0, UnitPrice = 800.00m }
//        };

//        int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

//        while (true)
//        {
//            Console.WriteLine("\n=== Select an Operation ===");
//            Console.WriteLine("1. Get first product out of stock");
//            Console.WriteLine("2. Get first product with price > 1000, or null if none");
//            Console.WriteLine("3. Retrieve the second number greater than 5");
//            Console.WriteLine("4. Exit");
//            Console.Write("Enter your choice (1-4): ");

//            string choice = Console.ReadLine();

//            if (choice == "4")
//            {
//                Console.WriteLine("Exiting. Thank you!");
//                break;
//            }

//            switch (choice)
//            {
//                case "1":
//                    var firstOutOfStock = products.FirstOrDefault(p => p.UnitsInStock == 0);
//                    if (firstOutOfStock != null)
//                    {
//                        Console.WriteLine($"\nFirst product out of stock: {firstOutOfStock.ProductName}");
//                    }
//                    else
//                    {
//                        Console.WriteLine("\nNo products out of stock.");
//                    }
//                    break;

//                case "2":
//                    var firstExpensive = products.FirstOrDefault(p => p.UnitPrice > 1000);
//                    if (firstExpensive != null)
//                    {
//                        Console.WriteLine($"\nFirst product with price > 1000: {firstExpensive.ProductName}, Price: {firstExpensive.UnitPrice}");
//                    }
//                    else
//                    {
//                        Console.WriteLine("\nNo products with price > 1000.");
//                    }
//                    break;

//                case "3":
//                    var numbersGreaterThan5 = Arr.Where(n => n > 5).OrderBy(n => n);
//                    if (numbersGreaterThan5.Count() >= 2)
//                    {
//                        int secondNumber = numbersGreaterThan5.ElementAt(1);
//                        Console.WriteLine($"\nSecond number greater than 5: {secondNumber}");
//                    }
//                    else
//                    {
//                        Console.WriteLine("\nNot enough numbers greater than 5 to get the second one.");
//                    }
//                    break;

//                default:
//                    Console.WriteLine("\nInvalid choice, please try again!");
//                    break;
//            }
//        }
//    }
//}


//----------------------------------------------------------------  LINQ - Aggregate Operators  --------------------------------


//using System;
//using System.Collections.Generic;
//using System.IO;
//using System.Linq;

//class Product
//{
//    public string Category { get; set; }
//    public string ProductName { get; set; }
//}

//class Customer
//{
//    public string CustomerName { get; set; }
//    public List<int> Orders { get; set; }
//}

//class Program
//{
//    static void Main()
//    {
//
//        List<Product> products = new List<Product>
//        {
//            new Product { Category = "Electronics", ProductName = "Laptop" },
//            new Product { Category = "Electronics", ProductName = "Mouse" },
//            new Product { Category = "Furniture", ProductName = "Chair" },
//            new Product { Category = "Furniture", ProductName = "Table" }
//        };

//        List<Customer> customers = new List<Customer>
//        {
//            new Customer { CustomerName = "Ali", Orders = new List<int> { 1, 2, 3 } },
//            new Customer { CustomerName = "Sara", Orders = new List<int> { 1, 2 } },
//            new Customer { CustomerName = "Omar", Orders = new List<int> { 1 } }
//        };

//        int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };


//string[] words = { "cat", "dog", "elephant", "rat", "rhinoceros" }; 

//        while (true)
//        {
//            Console.WriteLine("\n=== Select an Operation ===");
//            Console.WriteLine("1. Count odd numbers in array");
//            Console.WriteLine("2. Return customers and their order counts");
//            Console.WriteLine("3. Return categories and their product counts");
//            Console.WriteLine("4. Get total of numbers in array");
//            Console.WriteLine("5. Get total characters in dictionary_english.txt words");
//            Console.WriteLine("6. Get length of shortest word in dictionary_english.txt");
//            Console.WriteLine("7. Get length of longest word in dictionary_english.txt");
//            Console.WriteLine("8. Get average length of words in dictionary_english.txt");
//            Console.WriteLine("9. Exit");
//            Console.Write("Enter your choice (1-9): ");

//            string choice = Console.ReadLine();

//            if (choice == "9")
//            {
//                Console.WriteLine("Exiting. Thank you!");
//                break;
//            }

//            switch (choice)
//            {
//                case "1":
//                    int oddCount = Arr.Count(n => n % 2 != 0);
//                    Console.WriteLine($"\nNumber of odd numbers: {oddCount}");
//                    break;

//                case "2":
//                    var customerOrderCounts = customers.Select(c => new { Name = c.CustomerName, OrderCount = c.Orders.Count });
//                    Console.WriteLine("\nCustomers and their order counts:");
//                    foreach (var customer in customerOrderCounts)
//                    {
//                        Console.WriteLine($"Customer: {customer.Name}, Orders: {customer.OrderCount}");
//                    }
//                    break;

//                case "3":
//                    var categoryProductCounts = products.GroupBy(p => p.Category)
//                        .Select(g => new { Category = g.Key, ProductCount = g.Count() });
//                    Console.WriteLine("\nCategories and their product counts:");
//                    foreach (var category in categoryProductCounts)
//                    {
//                        Console.WriteLine($"Category: {category.Category}, Products: {category.ProductCount}");
//                    }
//                    break;

//                case "4":
//                    int total = Arr.Sum();
//                    Console.WriteLine($"\nTotal of numbers: {total}");
//                    break;

//                case "5":
//                    int totalCharacters = words.Sum(w => w.Length);
//                    Console.WriteLine($"\nTotal characters in words: {totalCharacters}");
//                    break;

//                case "6":
//                    int shortestLength = words.Min(w => w.Length);
//                    Console.WriteLine($"\nLength of shortest word: {shortestLength}");
//                    break;

//                case "7":
//                    int longestLength = words.Max(w => w.Length);
//                    Console.WriteLine($"\nLength of longest word: {longestLength}");
//                    break;

//                case "8":
//                    double averageLength = words.Average(w => w.Length);
//                    Console.WriteLine($"\nAverage length of words: {averageLength:F2}");
//                    break;

//                default:
//                    Console.WriteLine("\nInvalid choice, please try again!");
//                    break;
//            }
//        }
//    }
//}

//----------------------------------------------------------------  LINQ - Ordering Operators  --------------------------------


//using System;
//using System.Collections.Generic;
//using System.Linq;

//class Product
//{
//    public string ProductName { get; set; }
//    public int UnitsInStock { get; set; }
//    public decimal UnitPrice { get; set; }
//    public string Category { get; set; }
//}

//class Program
//{
//    static void Main()
//    {
//        List<Product> products = new List<Product>
//        {
//            new Product { ProductName = "Mouse", UnitsInStock = 10, UnitPrice = 25.00m, Category = "Electronics" },
//            new Product { ProductName = "Laptop", UnitsInStock = 5, UnitPrice = 1200.00m, Category = "Electronics" },
//            new Product { ProductName = "Chair", UnitsInStock = 15, UnitPrice = 50.00m, Category = "Furniture" },
//            new Product { ProductName = "Table", UnitsInStock = 8, UnitPrice = 150.00m, Category = "Furniture" }
//        };

//        string[] Arr1 = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
//        string[] Arr2 = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };

//        while (true)
//        {
//            Console.WriteLine("\n=== Select an Operation ===");
//            Console.WriteLine("1. Sort products by name");
//            Console.WriteLine("2. Case-insensitive sort of words in array");
//            Console.WriteLine("3. Sort products by units in stock (highest to lowest)");
//            Console.WriteLine("4. Sort digits by name length then alphabetically");
//            Console.WriteLine("5. Sort by word length then case-insensitive");
//            Console.WriteLine("6. Sort products by category then unit price (highest to lowest)");
//            Console.WriteLine("7. Sort by word length then case-insensitive descending");
//            Console.WriteLine("8. Reverse list of digits with second letter 'i'");
//            Console.WriteLine("9. Exit");
//            Console.Write("Enter your choice (1-9): ");

//            string choice = Console.ReadLine();

//            if (choice == "9")
//            {
//                Console.WriteLine("Exiting. Thank you!");
//                break;
//            }

//            switch (choice)
//            {
//                case "1":
//                    var sortedByName = products.OrderBy(p => p.ProductName);
//                    Console.WriteLine("\nProducts sorted by name:");
//                    foreach (var product in sortedByName)
//                    {
//                        Console.WriteLine($"Product: {product.ProductName}");
//                    }
//                    break;

//                case "2":
//                    var caseInsensitiveSort = Arr1.OrderBy(w => w, StringComparer.OrdinalIgnoreCase);
//                    Console.WriteLine("\nWords sorted case-insensitive:");
//                    foreach (var word in caseInsensitiveSort)
//                    {
//                        Console.WriteLine(word);
//                    }
//                    break;

//                case "3":
//                    var sortedByStock = products.OrderByDescending(p => p.UnitsInStock);
//                    Console.WriteLine("\nProducts sorted by stock (highest to lowest):");
//                    foreach (var product in sortedByStock)
//                    {
//                        Console.WriteLine($"Product: {product.ProductName}, Stock: {product.UnitsInStock}");
//                    }
//                    break;

//                case "4":
//                    var sortedDigits = Arr2.OrderBy(w => w.Length).ThenBy(w => w);
//                    Console.WriteLine("\nDigits sorted by length then alphabetically:");
//                    foreach (var digit in sortedDigits)
//                    {
//                        Console.WriteLine(digit);
//                    }
//                    break;

//                case "5":
//                    var sortByLengthThenCase = Arr1.OrderBy(w => w.Length).ThenBy(w => w, StringComparer.OrdinalIgnoreCase);
//                    Console.WriteLine("\nWords sorted by length then case-insensitive:");
//                    foreach (var word in sortByLengthThenCase)
//                    {
//                        Console.WriteLine(word);
//                    }
//                    break;

//                case "6":
//                    var sortedByCategoryThenPrice = products.OrderBy(p => p.Category).ThenByDescending(p => p.UnitPrice);
//                    Console.WriteLine("\nProducts sorted by category then unit price (highest to lowest):");
//                    foreach (var product in sortedByCategoryThenPrice)
//                    {
//                        Console.WriteLine($"Product: {product.ProductName}, Category: {product.Category}, Price: {product.UnitPrice}");
//                    }
//                    break;

//                case "7":
//                    var sortByLengthThenDescending = Arr1.OrderBy(w => w.Length).ThenByDescending(w => w, StringComparer.OrdinalIgnoreCase);
//                    Console.WriteLine("\nWords sorted by length then case-insensitive descending:");
//                    foreach (var word in sortByLengthThenDescending)
//                    {
//                        Console.WriteLine(word);
//                    }
//                    break;

//                case "8":
//                    var digitsWithI = Arr2.Where(w => w.Length > 1 && w[1] == 'i').Reverse();
//                    Console.WriteLine("\nReversed list of digits with second letter 'i':");
//                    foreach (var digit in digitsWithI)
//                    {
//                        Console.WriteLine(digit);
//                    }
//                    break;

//                default:
//                    Console.WriteLine("\nInvalid choice, please try again!");
//                    break;
//            }
//        }
//    }
//}


//----------------------------------------------------------------  LINQ – Transformation Operatorsrs --------------------------------


//using System;
//using System.Collections.Generic;
//using System.Linq;

//class Product
//{
//    public string ProductName { get; set; }
//    public decimal UnitPrice { get; set; }
//    public string Category { get; set; }
//}

//class Order
//{
//    public decimal OrderTotal { get; set; }
//    public DateTime OrderDate { get; set; }
//}

//class Program
//{
//    static void Main()
//    {
//        List<Product> products = new List<Product>
//        {
//            new Product { ProductName = "Laptop", UnitPrice = 1200.00m, Category = "Electronics" },
//            new Product { ProductName = "Mouse", UnitPrice = 25.00m, Category = "Electronics" },
//            new Product { ProductName = "Chair", UnitPrice = 50.00m, Category = "Furniture" }
//        };

//        List<Order> orders = new List<Order>
//        {
//            new Order { OrderTotal = 300.00m, OrderDate = new DateTime(1997, 5, 15) },
//            new Order { OrderTotal = 600.00m, OrderDate = new DateTime(1998, 10, 20) },
//            new Order { OrderTotal = 200.00m, OrderDate = new DateTime(1999, 3, 10) },
//            new Order { OrderTotal = 400.00m, OrderDate = new DateTime(2000, 1, 5) }
//        };

//        string[] words = { "aPPLE", "BlUeBeRrY", "cHeRry" };
//        int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
//        int[] numbersA = { 0, 2, 4, 5, 6, 8, 9 };
//        int[] numbersB = { 1, 3, 5, 7, 8 };

//        while (true)
//        {
//            Console.WriteLine("\n=== Select an Operation ===");
//            Console.WriteLine("1. Return sequence of product names");
//            Console.WriteLine("2. Produce uppercase and lowercase versions of words");
//            Console.WriteLine("3. Produce sequence with renamed UnitPrice as Price");
//            Console.WriteLine("4. Check if int matches its position in array");
//            Console.WriteLine("5. Return pairs where numbersA < numbersB");
//            Console.WriteLine("6. Select orders with total < 500.00");
//            Console.WriteLine("7. Select orders from 1998 or later");
//            Console.WriteLine("8. Exit");
//            Console.Write("Enter your choice (1-8): ");

//            string choice = Console.ReadLine();

//            if (choice == "8")
//            {
//                Console.WriteLine("Exiting. Thank you!");
//                break;
//            }

//            switch (choice)
//            {
//                case "1":
//                    var productNames = products.Select(p => p.ProductName);
//                    Console.WriteLine("\nProduct names:");
//                    foreach (var name in productNames)
//                    {
//                        Console.WriteLine(name);
//                    }
//                    break;

//                case "2":
//                    var upperLower = words.Select(w => new { Upper = w.ToUpper(), Lower = w.ToLower() });
//                    Console.WriteLine("\nUppercase and lowercase versions:");
//                    foreach (var item in upperLower)
//                    {
//                        Console.WriteLine($"Upper: {item.Upper}, Lower: {item.Lower}");
//                    }
//                    break;

//                case "3":
//                    var productDetails = products.Select(p => new { p.ProductName, Price = p.UnitPrice, p.Category });
//                    Console.WriteLine("\nProduct details with renamed Price:");
//                    foreach (var item in productDetails)
//                    {
//                        Console.WriteLine($"Name: {item.ProductName}, Price: {item.Price}, Category: {item.Category}");
//                    }
//                    break;

//                case "4":
//                    var positionMatch = Arr.Select((value, index) => new { Value = value, Index = index, Matches = value == index });
//                    Console.WriteLine("\nValue vs position match:");
//                    foreach (var item in positionMatch)
//                    {
//                        Console.WriteLine($"Value: {item.Value}, Index: {item.Index}, Matches: {item.Matches}");
//                    }
//                    break;

//                case "5":
//                    var pairs = from a in numbersA
//                                from b in numbersB
//                                where a < b
//                                select new { NumberA = a, NumberB = b };
//                    Console.WriteLine("\nPairs where numbersA < numbersB:");
//                    foreach (var pair in pairs)
//                    {
//                        Console.WriteLine($"({pair.NumberA}, {pair.NumberB})");
//                    }
//                    break;

//                case "6":
//                    var ordersUnder500 = orders.Where(o => o.OrderTotal < 500.00m);
//                    Console.WriteLine("\nOrders with total < 500.00:");
//                    foreach (var order in ordersUnder500)
//                    {
//                        Console.WriteLine($"Total: {order.OrderTotal}, Date: {order.OrderDate}");
//                    }
//                    break;

//                case "7":
//                    var orders1998OrLater = orders.Where(o => o.OrderDate.Year >= 1998);
//                    Console.WriteLine("\nOrders from 1998 or later:");
//                    foreach (var order in orders1998OrLater)
//                    {
//                        Console.WriteLine($"Total: {order.OrderTotal}, Date: {order.OrderDate}");
//                    }
//                    break;

//                default:
//                    Console.WriteLine("\nInvalid choice, please try again!");
//                    break;
//            }
//        }
//    }
//}