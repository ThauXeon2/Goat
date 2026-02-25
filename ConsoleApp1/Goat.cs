using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    public class Goat
    {
        string Name { get; set; }
        string Color { get; set; }
        double Weight { get; set; }
        int Age { get; set; }
        public Goat(string[] data)
        {
            Name = data[0];
            Color = data[1];
            Weight = double.Parse(data[2]);
            Age = int.Parse(data[3]);
        }
        public double FightingPower()
        {
            if (Age < 7 && Age>-1)
            {
                if (Age > -1 && Age<3 || Age>4 && Age<7)
                {
                    return Weight * 3;
                }
                else if(Age>2 && Age < 5)
                {
                    return Weight * 5;
                }
                else
                {
                    Console.WriteLine($"Hiba");
                    return 0;
                }
            }
            else
            {
                Console.WriteLine($"Hiba");
                return 0;
            }
        }
        public double DailyIntake()
        {
            return Weight * 0.05;
        }
        public bool Feed(double food)
        {
            if (food >= DailyIntake())
            {
                Weight += Weight * 0.01;
                return true;
            }
            else if (food < DailyIntake())
            {
                Weight -= Weight * 0.005;
                return false;
            }
            else
            {
                Console.WriteLine($"Hiba");
                return false;
            }
        }
        public bool Fight( Goat opponent)
        {
            if (FightingPower() > opponent.FightingPower())
            {
                Console.WriteLine($"{Name} erősebb");
                return true;
            }
            else if (FightingPower() < opponent.FightingPower())
            {
                Console.WriteLine($"{opponent.Name} erősebb");
                return false;
            }
            else
            {
                Console.WriteLine($"Hiba");
                return false;
            }
        }

        public override string ToString()
        {
            return $"Név: {Name},\nSzíne: {Color},\nSúlya: {Weight},\nÉletkora: {Age}";
        }
    }
}
