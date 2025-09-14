using System;

namespace Taller_H
{
    public class Square : GeometricFigure
    {
        private double _a;

        public double A
        {
            get => _a;
            set => _a = value;
        }
        public Square(string name, double a)
        {
            Name = name;
            _a = a;
        }

        public Square(double a)
        {

            _a = a;
        }

        public override double GetArea()
        {
            return _a * _a;
        }

        public override double GetPerimeter()
        {
            return 4 * _a;
        }

        private bool ValidateA()
        {
            return _a > 0;
        }
    }
}
