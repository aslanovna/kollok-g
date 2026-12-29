using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace kollok
{
     public class FileHelper
     {
        public static void Save(string path, List<RentalPoint> points)
        {
            using (StreamWriter sw = new StreamWriter(path))
            {
                foreach (RentalPoint p in points)
                {
                    sw.WriteLine("POINT;" + p.Name);
                    foreach (Scooter s in p.Scooters)
                    {
                        sw.WriteLine("SCOOTER;" + s.Model + ";" + s.BatteryCharge + ";" + s.Type + ";" + s.Count);
                    }
                }
            }
        }

        public static List<RentalPoint> Load(string path)
        {
            List<RentalPoint> list = new List<RentalPoint>();
            if (!File.Exists(path)) return list;

            RentalPoint currentPoint = null;
            string[] lines = File.ReadAllLines(path);

            foreach (string line in lines)
            {
                string[] parts = line.Split(';');
                if (parts[0] == "POINT")
                {
                    currentPoint = new RentalPoint(parts[1]);
                    list.Add(currentPoint);
                }
                else if (parts[0] == "SCOOTER" && currentPoint != null)
                {
                    string model = parts[1];
                    string charge = parts[2];
                    ScooterType type = (ScooterType)Enum.Parse(typeof(ScooterType), parts[3]);
                    int count = int.Parse(parts[4]);

                    currentPoint.AddScooter(new Scooter(model, charge, type, count));
                }
            }
            return list;
        }
    }
}
