using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace online_booking_polymorphism
{
    abstract class Product //abstraction
    {
        public string ProductName;
        public abstract void GetDiscount();
        public void ShowProduct()
        {
            Console.WriteLine("Product Name: " + ProductName);
        }
    }
    //method overriding
    class Electronics : Product
    {
        public override void GetDiscount()
        {
            Console.WriteLine("Electronics Discount: 10%");
        }
    }

    class Clothing : Product
    {
        public override void GetDiscount()
        {
            Console.WriteLine("Clothing Discount: 20%");
        }
    }
    //method overloading
    class Program
    {
        static void PlaceOrder(string product)
        {
            Console.WriteLine("Order placed for product: " + product);
        }

        static void PlaceOrder(string product, int quantity)
        {
            Console.WriteLine("Order placed for product: " + product +
                              " | Quantity: " + quantity);
        }

        interface IPayment
    {
        void Pay();
    }

    class CardPayment : IPayment
    {
        public void Pay()
        {
            Console.WriteLine("Payment done using Credit/Debit Card.");
        }
    }
    
    class UpiPayment : IPayment
    {
        public void Pay()
        {
            Console.WriteLine("Payment done using UPI.");
        }
    }

        static void Main(string[] args)
        {
                PlaceOrder("Laptop");
                PlaceOrder("T-Shirt", 2);

                Console.WriteLine("----------------------------");

                
                Product product;

                product = new Electronics();
                product.ProductName = "Smartphone";
                product.ShowProduct();
                product.GetDiscount();

                Console.WriteLine("-----------------------------");

                product = new Clothing();
                product.ProductName = "Jeans";
                product.ShowProduct();
                product.GetDiscount();
        }
    }
}
