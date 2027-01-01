using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_02_Advanced.Classes
{
    internal class ProductServices
    {

        // Func<Product, bool>: takes a product and returns bool {ture/ false}
        // The filter is passed by the caller, so new searches need no changes 
        public static List<Product> SearchProducts(List<Product> products, Func<Product, bool> filter)
        {
            List<Product> result = new();

            foreach (Product product in products)
            {
                if (filter(product))
                    result.Add(product);
            }

            return result;
        }

        // Task 3.1

        // Action<Product>: takes a product and no return
        // Used because i need only prints and nothing to return
        public static void PrintReport(List<Product> products, Action<Product> action)
        {
            foreach (Product product in products)
                action(product);
        }

        // Task 3.2

        // Func<Product, string>: takes a product and returns a new value string
        public static List<string> TransformProducts(List<Product> products, Func<Product, string> transform)
        {
            List<string> result = new();

            foreach (Product product in products)
                result.Add(transform(product));

            return result;
        }

        // Task 3.3

        // Predicate<Product>: built-in delegate for a condition that returns bool
        public static List<Product> FilterProducts(List<Product> products, Predicate<Product> condition)
        {
            List<Product> result = new();

            foreach (Product product in products)
            {
                if (condition(product))
                    result.Add(product);
            }

            return result;
        }
    }
}
