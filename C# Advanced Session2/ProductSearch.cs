using System;
using System.Collections.Generic;

namespace ShopMaster
{
    public static class ProductSearch
    {
        #region Task 01 - Smart Product Search
        // Func<Product, bool>: takes a Product and returns true/false.
        // The caller supplies the condition, so new filters need no change here.
        public static List<Product> SearchProducts(List<Product> products, Func<Product, bool> condition)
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