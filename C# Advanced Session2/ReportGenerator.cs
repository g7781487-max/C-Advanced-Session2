using System;
using System.Collections.Generic;

namespace ShopMaster
{
    public static class ReportGenerator
    {
        #region 3.1 - Print Reports
        // Action<Product>: takes a Product and returns nothing.
        // Used because the caller only wants to do something (print) with each product.
        public static void PrintReport(List<Product> products, Action<Product> action)
        {
            foreach (Product product in products)
                action(product);
        }
        #endregion

        #region 3.2 - Transform Products
        // Func<Product, string>: takes a Product and returns a string.
        // Used because each product is converted into a new value.
        public static List<string> TransformProducts(List<Product> products, Func<Product, string> transform)
        {
            List<string> result = new List<string>();

            foreach (Product product in products)
                result.Add(transform(product));

            return result;
        }
        #endregion

        #region 3.3 - Filter Products
        // Predicate<Product>: takes a Product and always returns bool.
        // Used because it is the built-in delegate made for testing a condition.
        public static List<Product> FilterProducts(List<Product> products, Predicate<Product> condition)
        {
            List<Product> result = new List<Product>();

            foreach (Product product in products)
            {
                if (condition(product))
                    result.Add(product);
            }

            return result;
        }
        #endregion
    }
}