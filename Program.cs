using System;
using System.Collections.Generic;
namespace Bai17
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Ho ten: Ho Van Hoang\nMSV: 2415053122319\nLop: 225LTC#01\n");

            List<int> list = new List<int>();
            Console.Write("Nhap so luong phan tu cua danh sach: ");
            int n = int.Parse(Console.ReadLine());
            if (n <= 0)
            {
                Console.WriteLine("Danh sach rong!");
                Console.ReadKey();
                return;
            }
            for (int i = 0; i < n; i++)
            {
                Console.Write("list[{0}] = ", i);
                list.Add(int.Parse(Console.ReadLine()));
            }
            Dictionary<int, int> demSo = new Dictionary<int, int>();
            foreach (int so in list)
                if (demSo.ContainsKey(so))
                    demSo[so]++;
                else
                    demSo.Add(so, 1);
            int soXuatHienNhieuNhat = list[0];
            int maxSoLan = 0;

            foreach (KeyValuePair<int, int> item in demSo)
                if (item.Value > maxSoLan)
                {
                    maxSoLan = item.Value;
                    soXuatHienNhieuNhat = item.Key;
                }
            Console.WriteLine("\nPhan tu xuat hien nhieu nhat la so {0} voi {1} lan.", soXuatHienNhieuNhat, maxSoLan);
            Console.ReadKey();
        }
    }
}
