using System;
using System.Collections.Generic;

namespace Bai1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Ho ten: Ho Van Hoang\nMSV: 2415053122319\nLop: 225LTC#01\n");
            List<int> list = new List<int>();
            Random rd = new Random();
            for (int i = 0; i < 5; i++)
                list.Add(rd.Next(-1000, 1000));
            Console.Write("Cac phan tu cua danh sach: ");
            foreach (int i in list)
                Console.Write(" {0} ", i);
            Console.ReadKey();
        }
    }
}
