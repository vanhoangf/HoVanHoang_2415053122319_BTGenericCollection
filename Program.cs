using System;
using System.Collections.Generic;

namespace Bai2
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
            int tong = 0;
            foreach (int i in list)
                tong = tong + i;
            Console.Write("Tong cac phan tu cua danh sach: {0}", tong);
            Console.ReadKey();
        }
    }
}
