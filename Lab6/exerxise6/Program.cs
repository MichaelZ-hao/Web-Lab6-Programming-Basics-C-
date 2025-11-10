using System;
namespace exerxise6
{
    class Car
    {
        private string make;
        private string model;
        private string color;
        private string registrationNumber;
        public Car(string make, string model, string color, string registrationNumber)
        {
            this.make = make;
            this.model = model;
            this.color = color;
            this.registrationNumber = registrationNumber;
        }
        public string RegistrationNumber
        {
            get{ return registrationNumber; }
        }
        public string Make
        {
            get { return make; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    make = value;
                }
            }
        }
        public string OutPut()
        {
            return "Car: " + make + " " + model + ", Color: " + color + ", Registration Number: " + registrationNumber;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Car myCar = new Car("Audi", "A6L", "Blue", "89123");
            Console.WriteLine(myCar.OutPut());
        }
    }
}
