using System;
using System.Collections.Generic;

namespace Bai7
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
            for (int i = 0; i < n - 1; i++)
                for (int j = i + 1; j < n; j++)
                    if (list[i] > list[j])
                    {
                        tg = list[i];
                        list[i] = list[j];
                        list[j] = tg;
                    }
            Console.Write("Day sau khi sap xep tang dan: ");
            foreach (int i in list)
                Console.Write(" {0} ", i);
            Console.ReadKey();
        }
    }
}
