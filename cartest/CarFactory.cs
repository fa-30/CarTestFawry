using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace cartest
{
    public class CarFactory
    {
        public static Car CreateCar(string type)
        {
            if (type == "gas")
                return new Car(new GasEngine());

            if (type == "electric")
                return new Car(new ElectricEngine());

            if (type == "hybrid")
                return new Car(new HybridEngine());

            throw new Exception("Invalid type");
        }

        public static Engine CreateEngine(string type)
        {
            if (type == "gas") return new GasEngine();
            if (type == "electric") return new ElectricEngine();
            if (type == "hybrid") return new HybridEngine();

            throw new Exception("Invalid type");
        }
    }
}
