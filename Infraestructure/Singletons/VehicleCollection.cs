using Best_Practices.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Best_Practices.Infraestructure.Singletons
{
    public class VehicleCollection
    {
        private static VehicleCollection _instance;

        public static VehicleCollection GetInstance()
        {
            
            if(_instance == null)
            {
                _instance = new VehicleCollection();
            }
            return _instance;
            
        }
        public ICollection<Vehicle> Vehicles { get; set; }

        public VehicleCollection()
        {
            Vehicles = new List<Vehicle>();
        }
    }
}
