using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LUSTRE_IT201WM_LABACT1_FINAL
{
    public class Vehicle
    {
        public string PlateNumber { get; set; }
        public string Type { get; set; }
        public int Hours { get; set; }
        public string Slot { get; set; }

        public Vehicle(string plate, string type, int hours, string slot)
        {
            PlateNumber = plate;
            Type = type;
            Hours = hours;
            Slot = slot;
        }

        public double CalculateTotalFee()
        {
            double rate = 0;
            if (Type == "Car") rate = 50;
            else if (Type == "Motorcycle") rate = 30;
            else if (Type == "Van") rate = 70;

            double baseFee = rate * Hours;
            double serviceCharge = 20;

            double overtime = 0;
            if (Hours > 8)
            {
                overtime = (Hours - 8) * 10;
            }

            return baseFee + serviceCharge + overtime;
        }
    }
}