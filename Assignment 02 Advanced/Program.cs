using Assignment_02_Advanced.Classes;

namespace Assignment_02_Advanced
{
    internal class Program
    {
        private static void PrintSearch(string title, List<Product> products)
        {
            Console.WriteLine($"--------------------------- {title} ------------------------------");
            ProductServices.PrintReport(products, p => Console.WriteLine($"{p.Name} - ${p.Price} (Stock: {p.Stock})"));
            Console.WriteLine();
        }

        public static void Main()
        {
            List<Product> catalog = new()
            {
                new Product { Id = 1, Name = "Laptop", Category = "Electronics", Price = 1200, Stock = 10 },
                new Product { Id = 2, Name = "Phone", Category = "Electronics", Price = 800, Stock = 25 },
                new Product { Id = 3, Name = "T-Shirt", Category = "Clothing", Price = 30, Stock = 100 },
                new Product { Id = 4, Name = "Jeans", Category = "Clothing", Price = 60, Stock = 50 },
                new Product { Id = 5, Name = "Chocolate", Category = "Food", Price = 5, Stock = 200 },
                new Product { Id = 6, Name = "Coffee Beans", Category = "Food", Price = 15, Stock = 80 },
                new Product { Id = 7, Name = "C# Book", Category = "Books", Price = 45, Stock = 30 },
                new Product { Id = 8, Name = "Novel", Category = "Books", Price = 20, Stock = 60 },
                new Product { Id = 9, Name = "Headphones", Category = "Electronics", Price = 150, Stock = 40 },
                new Product { Id = 10, Name = "Jacket", Category = "Clothing", Price = 120, Stock = 15 }
            };

            #region Task 01
            
            PrintSearch("Electronics", ProductServices.SearchProducts(catalog, p => p.Category == "Electronics"));
            PrintSearch("Under $50", ProductServices.SearchProducts(catalog, p => p.Price < 50));
            PrintSearch("In Stock", ProductServices.SearchProducts(catalog, p => p.Stock > 0));
            PrintSearch("Clothing Under $100", ProductServices.SearchProducts(catalog, p => p.Category == "Clothing" && p.Price < 100));

            #endregion

            #region Task 02

            Console.WriteLine("---------------------- Short Report ----------------------");
            ProductServices.PrintReport(catalog, p => Console.WriteLine($"{p.Name} - ${p.Price}"));
            Console.WriteLine();

            Console.WriteLine("---------------------- Detailed Report ----------------------");
            ProductServices.PrintReport(catalog, p => Console.WriteLine($"[{p.Category}] {p.Name} | Price: ${p.Price} | Stock: {p.Stock}"));
            Console.WriteLine();

            Console.WriteLine("---------------------- Summary List ----------------------");
            List<string> summaries = ProductServices.TransformProducts(catalog, p => $"{p.Name} (${p.Price})");
            foreach (string summary in summaries)
                Console.WriteLine(summary);
            Console.WriteLine();

            Console.WriteLine("---------------------- Price Labels ----------------------");
            List<string> labels = ProductServices.TransformProducts(catalog, p => p.Price > 100 ? "Expensive!" : "Affordable");
            for (int i = 0; i < catalog.Count; i++)
                Console.WriteLine($"{catalog[i].Name}: {labels[i]}");
            Console.WriteLine();

            Console.WriteLine("---------------------- Low-Stock Alert ----------------------");
            List<Product> lowStock = ProductServices.FilterProducts(catalog, p => p.Stock < 20);
            ProductServices.PrintReport(lowStock, p => Console.WriteLine($"[LOW STOCK] {p.Name}: only {p.Stock} left!")); 

            #endregion
        }
    }
    
}
