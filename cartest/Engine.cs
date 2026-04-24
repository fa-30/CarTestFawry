using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace cartest
{
    public class Engine
    {
        public int speed { get; set; }

        public virtual void increaseSpeed()
        {
            speed += 1;
        }

        public virtual void decreaseSpeed()
        {
            if (speed > 0)
            {
                speed -= 1;
            }
        }
        public virtual void SyncWithCar(int carSpeed)
        {
            Console.WriteLine($"Engine synced with car speed: {carSpeed}");
        }
    }
}
