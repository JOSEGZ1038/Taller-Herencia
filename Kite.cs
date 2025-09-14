using System;

namespace Taller_H
{
    public class Kite : Rhombus
    {
        private double _b;

        public double B
        {
            get => _b;
            set => _b = value;
        }
        public Kite(string name, double a, double d1, double d2, double b) : base(a, d1, d2)
        {
            Name = name;
            _b = b;
        }

        public Kite(double a, double d1, double d2, double b) : base(a, d1, d2)
        {

            _b = b;
        }

        public override double GetArea()
        {
            return (D1 * D2) / 2;
        }

        public override double GetPerimeter()
        {
            return 2 * (A + _b);
        }

        private bool ValidateB()
        {
            return _b > 0;
        }
    }
}