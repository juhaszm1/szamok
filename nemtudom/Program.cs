using System;
using System.Collections.Generic;

namespace nemtudom
{
    public class szamokkezelo
    {
        public List<int> szamoklistaja;

        public szamokkezelo(List<int> bemenet)
        {
            szamoklistaja = bemenet;
        }

        public int OsszegetKeres()
        {
            int osszeg = 0;
            for (int i = 0; i < szamoklistaja.Count; i++)
                osszeg += szamoklistaja[i];
            return osszeg;
        }

        public double AtlagotKeres()
        {
            if (szamoklistaja.Count == 0) return 0;
            return (double)OsszegetKeres() / szamoklistaja.Count;
        }

        public bool TartalmazzaESzamot(int cel)
        {
            for (int i = 0; i < szamoklistaja.Count; i++)
                if (szamoklistaja[i] == cel)
                    return true;
            return false;
        }

        public void BuborekRendezes()
        {
            for (int i = 0; i < szamoklistaja.Count - 1; i++)
                for (int j = 0; j < szamoklistaja.Count - i - 1; j++)
                    if (szamoklistaja[j] > szamoklistaja[j + 1])
                    {
                        int temp = szamoklistaja[j];
                        szamoklistaja[j] = szamoklistaja[j + 1];
                        szamoklistaja[j + 1] = temp;
                    }
        }

        public int Faktor(int n)
        {
            if (n <= 1) return 1;
            return n * Faktor(n - 1);
        }
    }

    class Program
    {
        static void Main()
        {
            var kezeles = new szamokkezelo(new List<int> { 5, 2, 8, 1 });

            Console.WriteLine("osszeg " + kezeles.OsszegetKeres());
            Console.WriteLine("atlag " + kezeles.AtlagotKeres());
            Console.WriteLine("van 8 " + kezeles.TartalmazzaESzamot(8));
            Console.WriteLine("van 3 " + kezeles.TartalmazzaESzamot(3));

            kezeles.BuborekRendezes();
            Console.WriteLine("rendezve " + string.Join(", ", kezeles.szamoklistaja));

            Console.WriteLine("5faktorialis = " + kezeles.Faktor(5));
        }
    }
}