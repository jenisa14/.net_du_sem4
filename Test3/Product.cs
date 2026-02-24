using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test3
{
    internal class Product
    {

        string ProductId;
        string ProductName;
        double price;

        public Product(string ProductId, string ProductName, double price)
        {
            this.ProductId = ProductId;
            this.ProductName = ProductName;
            this.price = price;

        }
        public void DisplayProductDetails()
        {

            Console.WriteLine($"ProductId:{ProductId}");
            Console.WriteLine($"ProductName:{ProductName}");
            Console.WriteLine($"price:{price}");
        }
    }
}
