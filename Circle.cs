using System;
using System.Runtime.CompilerServices;

namespace Testing
{
    public class Circle : Form
    {
        public Circle(double g, double h) : base(g, h)
        {
            
        }

        public override double GetScope()
        {
            double r = H / 2;
            return 2 * Math.PI * r;
        }
        
    }
}