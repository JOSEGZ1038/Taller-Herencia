using System;

namespace Taller_H
{
	public class Rhombus : Square
	{
		private double _d1, _d2;

		public double D1
		{
			get => _d1;
			set => _d1 = value;
		}

		public double D2
		{
			get => _d2;
			set => _d2 = value;
		}
		public Rhombus(string name, double a, double d1, double d2) : base(a)
		{
			Name = name;
			_d1 = d1;
			_d2 = d2;
		}


		public Rhombus(double a, double d1, double d2) : base(a)
		{

			_d1 = d1;
			_d2 = d2;
		}

		public override double GetArea()
		{
			return (_d1 * _d2) / 2;
		}

		public override double GetPerimeter()

		{

			return 4 * A;
		}

		private bool ValidateD1()
		{
			return _d1 > 0;
		}

		private bool ValidateD2()
		{
			return _d2 > 0;
		}
	}
}

