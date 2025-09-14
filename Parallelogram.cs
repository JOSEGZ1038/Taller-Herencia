using System;

namespace Taller_H
{
    public class Parallelogram : Rectangle
    {
        private double _h;

        public double H
        {
            get => _h;
            set => _h = value;
        }
        public Parallelogram(string name, double a, double b, double h) : base(a, b)
        {
            Name = name;
            _h = h;
        }

        public Parallelogram(double a, double b, double h) : base(a, b)
        {
            _h = h;
        }

        public override double GetArea()
        {
            return B * _h;
        }

        public override double GetPerimeter()
        {
            return 2 * (A + B);
        }

        private bool ValidateH()
        {
            return _h > 0;
        }
    }
}
