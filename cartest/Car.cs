using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace cartest
{
    public class Car
    {
        public int Speed { get; set; } = 0;
        private Engine engine;

        public Car(Engine engineType)
        {
            engine = engineType;
        }

        public void ChangeEngine(Engine newEngine)
        {
            engine = newEngine;
            Console.WriteLine("Engine replaced!");
        }

        
        public void Start()
        {
            Speed = 1;
            engine.SyncWithCar(Speed);
            Console.WriteLine("Car started");
        }

        
        public void Stop()
        {
            if (Speed != 0)
            {
                Console.WriteLine("Car must be speed 0 before stopping!");
                return;
            }

            Console.WriteLine("Car stopped");
        }

        
        public void Accelerate()
        {
            if (Speed < 200)
            {
                Speed += 20;

                
                engine.SyncWithCar(Speed);

                Console.WriteLine($"Speed = {Speed}");
            }
        }

        
        public void Brake()
        {
            if (Speed > 0)
            {
                Speed -= 20;
                if (Speed < 0) Speed = 0;

                engine.SyncWithCar(Speed);

                Console.WriteLine($"Speed = {Speed}");
            }
        }
    }
}
