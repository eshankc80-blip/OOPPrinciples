using System.ComponentModel;

namespace OOPPrinciples
{
    public abstract class ElectronicDevice
    {
        // TODO 1: private fields brand, price (encapsulation)
        private string brand = "";
        private double price ;
        // TODO 2: public properties Brand and Price (get; private set or get-only)
        public string Brand
        {
            get{return brand;}
            private set{brand = value;}
        }

        public double Price
        {
            get{return price;}
            private set{price = value;}
        }
        // TODO 3: constructor initializing Brand and Price
        public ElectronicDevice(string brand, double price)
        {
            this.brand = brand;
            this.price = price;
        }

        // TODO 4: abstract void ShowInfo();
        public abstract void ShowInfo();
    }

    public class Laptop : ElectronicDevice
    {
        public Laptop(string brand, double price) : base(brand, price)
        {
        }

        public void TurnOnBattery()
        {
            Console.WriteLine($"{Brand} laptop battery mode is on.");
        }

        public override void ShowInfo()
        {
            Console.WriteLine($"Laptop | Brand: {Brand} | Price: {Price:C}");
        }
    }
    public class Smartphone : ElectronicDevice
    {
        public Smartphone(string brand, double price) : base(brand, price)
        {
        }

        public void EnableCamera()
        {
            Console.WriteLine($"{Brand} smartphone camera enabled.");
        }

        public override void ShowInfo()
        {
            Console.WriteLine($"Smartphone | Brand: {Brand} | Price: {Price:C}");
        }
    }

}