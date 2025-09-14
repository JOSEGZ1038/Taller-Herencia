using System;

namespace Taller_H
{
	public class Triangle : Rectangle
	{
		private double _c, _h;
		public double C
		{
			get => _c;
			set => _c = value;
		}
		public double H
		{
			get => _h;
			set => _h = value;
		}
		public Triangle(string name, double a, double b, double c, double h) : base(a, b)
		{
			Name = name;
			_c = c;
			_h = h;
		}

		public Triangle(double a, double b, double c, double h) : base(a, b)
		{
			_c = c;
			_h = h;
		}

		public override double GetArea()
		{
			return (B * _h) / 2;
		}

		public override double GetPerimeter()
		{
			return A + B + _c;
		}

		private bool ValidateC()
		{
			return _c > 0;
		}

		private bool ValidateH()
		{
			return _h > 0;
		}
	}
}
