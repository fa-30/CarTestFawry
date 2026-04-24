namespace cartest
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Console.WriteLine("---- Gas Car Test ----");

            var car = CarFactory.CreateCar("gas");

            car.Start();
            car.Accelerate();
            car.Accelerate();
            car.Brake();
            car.Brake();
            car.Stop();

            Console.WriteLine();

            Console.WriteLine("---- Hybrid Engine Test ----");

            var car1 = CarFactory.CreateCar("hybrid");

            car1.Start();

            // Below 50 → Electric
            car1.Accelerate(); // 21
            car1.Accelerate(); // 41

            // Above 50 → Gas
            car1.Accelerate(); // 61

            car1.Brake(); 

            Console.WriteLine();

            Console.WriteLine("---- Engine Replacement Test ----");

            var car2 = CarFactory.CreateCar("electric");

            car2.Start();
            car2.Accelerate();

            Console.WriteLine("Switching to Gas Engine");

            car2.ChangeEngine(CarFactory.CreateEngine("gas"));

            car2.Accelerate();
            car2.Brake();

            Console.WriteLine();
        }
    }
}
