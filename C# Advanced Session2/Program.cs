using System;
using System.Collections.Generic;

namespace ShopMaster
{
    internal class Program
    {
        static void Main()
        {
            List<Product> catalog = ProductCatalog.GetProducts();

            #region Task 01 - Smart Product Search
            // Each lambda below matches Func<Product, bool>.
            Action<Product> printWithStock =
                p => Console.WriteLine($"{p.Name} - ${p.Price} (Stock: {p.Stock})");

            Console.WriteLine("--- Electronics ---");
            ReportGenerator.PrintReport(
                ProductSearch.SearchProducts(catalog, p => p.Category == "Electronics"), printWithStock);

            Console.WriteLine("\n--- Under $50 ---");
            ReportGenerator.PrintReport(
                ProductSearch.SearchProducts(catalog, p => p.Price < 50), printWithStock);

            Console.WriteLine("\n--- In Stock ---");
            ReportGenerator.PrintReport(
                ProductSearch.SearchProducts(catalog, p => p.Stock > 0), printWithStock);

            Console.WriteLine("\n--- Clothing Under $100 ---");
            ReportGenerator.PrintReport(
                ProductSearch.SearchProducts(catalog, p => p.Category == "Clothing" && p.Price < 100), printWithStock);
            #endregion

            #region Task 03 - Print Reports (Action)
            // Scenario 1: Short Report
            Console.WriteLine("\n--- Short Report ---");
            ReportGenerator.PrintReport(catalog,
                p => Console.WriteLine($"{p.Name} - ${p.Price}"));

            // Scenario 2: Detailed Report
            Console.WriteLine("\n--- Detailed Report ---");
            ReportGenerator.PrintReport(catalog,
                p => Console.WriteLine($"[{p.Category}] {p.Name} | Price: ${p.Price} | Stock: {p.Stock}"));
            #endregion

            #region Task 03 - Transform Products (Func)
            // Scenario 3: Summary List
            Console.WriteLine("\n--- Summary List ---");
            List<string> summaries = ReportGenerator.TransformProducts(catalog,
                p => $"{p.Name} (${p.Price})");

            foreach (string line in summaries)
                Console.WriteLine(line);

            // Scenario 4: Price Labels
            Console.WriteLine("\n--- Price Labels ---");
            List<string> labels = ReportGenerator.TransformProducts(catalog,
                p => $"{p.Name}: {(p.Price > 100 ? "Expensive!" : "Affordable")}");

            foreach (string label in labels)
                Console.WriteLine(label);
            #endregion

            #region Task 03 - Filter Products (Predicate)
            // Scenario 5: Low-Stock Alert
            Console.WriteLine("\n--- Low-Stock Alert ---");
            List<Product> lowStock = ReportGenerator.FilterProducts(catalog, p => p.Stock < 20);

            ReportGenerator.PrintReport(lowStock,
                p => Console.WriteLine($"[LOW STOCK] {p.Name}: only {p.Stock} left!"));
            #endregion
        }
    }
}