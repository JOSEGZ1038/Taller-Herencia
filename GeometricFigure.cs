using System;
using System.Globalization;

namespace Taller_H
{
    public abstract class GeometricFigure
    {
        public string? Name { get; set; }

        public abstract double GetArea();
        public abstract double GetPerimeter();

        public override string ToString()
        {
            return string.Format(
               "{0,-14} => Area.....: {1,12:N5}   Perimeter: {2,12:N5}",
               Name,
               GetArea(),
               GetPerimeter()
           );
        }
    }
}



