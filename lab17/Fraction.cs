using System;

namespace lab17
{
    public class Fraction : Pair
    {
        public int Whole { get; set; }
        public int Numerator { get; set; }
        public int Denominator { get; set; }

        public Fraction(int whole, int num, int den)
        {
            Whole = whole;
            Numerator = num;
            Denominator = den;
        }

        public override Pair Add(Pair other)
        {
            Fraction f = other as Fraction;

            int num1 = Whole * Denominator + Numerator;
            int num2 = f.Whole * f.Denominator + f.Numerator;

            int den = Denominator * f.Denominator;
            int num = num1 * f.Denominator + num2 * Denominator;

            return new Fraction(0, num, den);
        }

        public override Pair Subtract(Pair other)
        {
            Fraction f = other as Fraction;

            int num1 = Whole * Denominator + Numerator;
            int num2 = f.Whole * f.Denominator + f.Numerator;

            int den = Denominator * f.Denominator;
            int num = num1 * f.Denominator - num2 * Denominator;

            return new Fraction(0, num, den);
        }

        public override string Display()
        {
            int whole = Numerator / Denominator;
            int remainder = Numerator % Denominator;

            if (remainder == 0)
                return whole.ToString();

            return $"{whole} {remainder}/{Denominator}";
        }
    }
}