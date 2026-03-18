using System;
using System.Collections.Generic;

namespace Bai9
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
            List<int> newList = new List<int>();
            foreach (int i in list)
                if (!newList.Contains(i))
                    newList.Add(i);
            Console.Write("Danh sach moi khong co phan tu trung: ");
            foreach (int i in newList)
                Console.Write(" {0} ", i);
            Console.ReadKey();
        }
    }
}
