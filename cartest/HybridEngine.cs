using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace cartest
{
    public class HybridEngine : Engine
    {
        private GasEngine gas = new GasEngine();
        private ElectricEngine electric = new ElectricEngine();

        public override void SyncWithCar(int carSpeed)
        {
            if (carSpeed < 50)
            {
                electric.SyncWithCar(carSpeed);
                Console.WriteLine("Hybrid and Using Electric Engine");
            }
            else
            {
                gas.SyncWithCar(carSpeed);
                Console.WriteLine("Hybrid and Using Gas Engine");
            }
        }

    }
}
