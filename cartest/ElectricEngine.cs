using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace cartest
{
    internal class ElectricEngine : Engine
    {
        public override void SyncWithCar(int carSpeed)
        {
            Console.WriteLine($"Electric Engine running at car speed {carSpeed}");
        }
    }
}
