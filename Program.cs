using System;
using System.Collections.Generic;

namespace Bai5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Ho ten: Ho Van Hoang\nMSV: 2415053122319\nLop: 225LTC#01\n");
            List<string> list = new List<string>() {"Hoang", "Phuong", "Thinh", "Long", "Nhat"};
            Console.Write("Nhap vao ten muon xoa: ");
            string ten = Console.ReadLine();
            for (int i = (list.Count - 1); i >=0 ; i--)
                if (list[i].Equals(ten, StringComparison.OrdinalIgnoreCase))
                    list.Remove(list[i]);
            Console.Write("Danh sach ten sinh vien con lai: ");
            foreach (string i in list)
                Console.Write(" {0} ", i);
            Console.ReadKey();
        }
    }
}
