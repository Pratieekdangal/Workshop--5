using System;

class Program
{
    static void Main()
    {
        Car car = new Car()
        {
            Brand = "Toyota",
            Speed = 120,
            Seats = 5
        };

        Motorcycle moto = new Motorcycle()
        {
            Brand = "Honda",
            Speed = 90,
            Type = "Sport"
        };

        car.Start();
        car.DisplayInfo();
        car.Stop();

        Console.WriteLine();

        moto.Start();
        moto.DisplayInfo();
        moto.Stop();
    }
}
