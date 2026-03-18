using System;
using System.Collections.Generic;

namespace Bai8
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
            int tg;
            for (int i = 0; i < n / 2; i++)
            {
                tg = list[i];
                list[i] = list[n - 1 - i];
                list[n - 1 - i] = tg;
            }
            Console.Write("Day sau khi dao nguoc: ");
            foreach (int i in list)
                Console.Write(" {0} ", i);
            Console.ReadKey();
        }
    }
}
