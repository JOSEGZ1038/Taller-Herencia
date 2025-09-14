using System;

namespace Taller_H
{
    public class Trapeze : Triangle
    {
        private double _d;

        public double D
        {
            get => _d;
            set => _d = value;
        }
        public Trapeze(string name, double a, double b, double c, double d, double h) : base(a, b, c, h)
        {
            Name = name;
            _d = d;
        }

        public Trapeze(double a, double b, double c, double d, double h)
            : base(a, b, c, h)
        {
            _d = d;
        }

        public override double GetArea()
        {
            return (B + _d) * H / 2;
        }

        public override double GetPerimeter()
        {
            return A + B + _d + C;
        }

        private bool ValidateD()
        {
            return _d > 0;
        }
    }
}
