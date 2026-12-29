using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace kollok
{
    public class RentalPoint
    {
        public string Name { get; set; }
        public List<Scooter> Scooters { get; set; }

        public RentalPoint()
        {
            Scooters = new List<Scooter>();
        }

        public RentalPoint(string name)
        {
            Name = name;
            Scooters = new List<Scooter>();
        }

        public void AddScooter(Scooter s)
        {
            Scooters.Add(s);
        }
    }
}
