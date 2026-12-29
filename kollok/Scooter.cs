using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace kollok
{
    public enum ScooterType
    {
        Electric,
        Mechanical,
        Kids,
        Sport
    }
    public class Scooter
    {
        public string Model { get; set; }
        public string BatteryCharge { get; set; }
        public int Count { get; set; }
        public ScooterType Type { get; set; }

        public Scooter()
        {
        }

        public Scooter(string model, string charge, ScooterType type, int count)
        {
            Model = model;
            BatteryCharge = charge;
            Type = type;
            Count = count;
        }

        public void Upgrade()
        {
            switch (BatteryCharge)
            {
                case "50%":
                    BatteryCharge = "75%";
                    break;
                case "75%":
                    BatteryCharge = "100%";
                    break;
                case "100%":
                    BatteryCharge = "FastCharge";
                    break;
            }
        }
    }
}
