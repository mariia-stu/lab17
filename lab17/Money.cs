using System;

namespace lab17
{
    public class Money : Pair
    {
        public long Hryvnia { get; set; }
        public byte Kopiyky { get; set; }

        public Money(long h, byte k)
        {
            Hryvnia = h;
            Kopiyky = k;
        }

        public override Pair Add(Pair other)
        {
            Money m = other as Money;

            long h = Hryvnia + m.Hryvnia;
            int k = Kopiyky + m.Kopiyky;

            if (k >= 100)
            {
                h += k / 100;
                k = k % 100;
            }

            return new Money(h, (byte)k);
        }

        public override Pair Subtract(Pair other)
        {
            Money m = other as Money;

            long h = Hryvnia - m.Hryvnia;
            int k = Kopiyky - m.Kopiyky;

            if (k < 0)
            {
                h--;
                k += 100;
            }

            return new Money(h, (byte)k);
        }

        public override string Display()
        {
            return $"{Hryvnia} грн {Kopiyky} коп";
        }
    }
}