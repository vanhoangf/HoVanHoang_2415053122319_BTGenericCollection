using System;
using System.Collections.Generic;

namespace Bai3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Ho ten: Ho Van Hoang\nMSV: 2415053122319\nLop: 225LTC#01\n");
            List<int> list = new List<int>();
            Console.Write("Nhap so luong phan tu cua danh sach: ");
            int n = int.Parse(Console.ReadLine());
            for (int i = 0; i < n; i++)
            {
                Console.Write("list[{0}] = ", i);
                list.Add(int.Parse(Console.ReadLine()));
            }
            int max = list[0];
            for (int i = 1; i < n; i++)
                if (list[i] > max)
                    max = list[i];
            Console.Write("So lon nhat trong danh sach: {0}", max);
            Console.ReadKey();
        }
    }
}
