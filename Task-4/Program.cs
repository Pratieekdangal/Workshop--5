using System;

class Program
{
    static void Main()
    {
        VehicleA car = new CarA();
        VehicleA bike = new BikeA();

        car.Display();
        car.StartEngine();
        car.StopEngine();

        Console.WriteLine();

        bike.Display();
        bike.StartEngine();
        bike.StopEngine();
    }
}
