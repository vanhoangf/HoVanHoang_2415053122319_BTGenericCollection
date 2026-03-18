using System;
using System.Collections.Generic;

namespace Bai16
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Ho ten: Ho Van Hoang\nMSV: 2415053122319\nLop: 225LTC#01\n");
            Console.Write("Nhap mot chuoi: ");
            string chuoi = Console.ReadLine();
            Dictionary<char, int> demKyTu = new Dictionary<char, int>();
            foreach (char c in chuoi)
                if (demKyTu.ContainsKey(c))
                    demKyTu[c]++;
                else
                    demKyTu.Add(c, 1);
            Console.WriteLine("\nKet qua:");
            foreach (KeyValuePair<char, int> item in demKyTu)
                Console.Write("{0} : {1}   ", item.Key, item.Value);
            Console.ReadKey();
        }
    }
}
