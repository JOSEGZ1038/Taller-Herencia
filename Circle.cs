using System;

namespace Taller_H
{
	public class Circle : GeometricFigure
	{
		private double _r;
		public double R
		{
			get => _r;
			set => _r = value;
		}
		public Circle(string name, double r)
		{
			Name = name;
			_r = r;

		}

		public Circle(double r)
		{
			_r = r;
		}

		public override double GetArea()
		{
			return Math.PI * _r * _r;
		}

		public override double GetPerimeter()
		{
			return 2 * Math.PI * _r;
		}

		private bool ValidateR()
		{
			return _r > 0;
		}
	}
}
