using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pr11._1_Shitov
{
    class Student
    {
        public string name;
        public double rost;
        public double ves;
        public double edd;
        public double GetEat(double vs)
        {
            ves = vs;
            return ves;
        }
        public void SetEat(double food)
        {
            double x = food * 1000;
            if (food >= 5 && food < 10)
            {
                rost -= 1;
                ves += 0.7 * (x - 1600) / 1000;
            }
            else if (food >= 10)
            {
                rost -= 2;
                ves += 0.5 * (x - 1800) / 1000;
            }
            else 
            {
                ves += food - 1.6;
            }
        }
        public double GetVes()
        {
            return ves;
        }
    }

}
