using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace cartest
{
    public class GasEngine : Engine
    {
        public override void SyncWithCar(int carSpeed)
        {
            Console.WriteLine($"Gas Engine running at car speed {carSpeed}");
        }
    }
}
