using System;

namespace Taller_H
{
    public class Rectangle : Square
    {
        private double _b;

        public double B
        {
            get => _b;
            set => _b = value;
        }
        public Rectangle(string name, double a, double b) : base(a)
        {
            Name = name;
            _b = b;
        }

        public Rectangle(double a, double b) : base(a)
        {
            _b = b;
        }

        public override double GetArea()
        {
            return A * _b;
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
