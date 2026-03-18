using System;
using System.Collections.Generic;

namespace Bai6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Ho ten: Ho Van Hoang\nMSV: 2415053122319\nLop: 225LTC#01\n");
            List<string> list = new List<string>() { "Hoang", "Phuong", "Thinh", "Long", "Nhat" };
            Console.Write("Nhap vao ten muon kiem tra: ");
            string ten = Console.ReadLine();
            bool tontai = false;
            for (int i = 0; i < list.Count; i++)
                if (list[i] == ten)
                {
                    tontai = true;
                    break;
                }
            if (tontai)
                Console.Write("Chuoi '{0}' co ton tai trong danh sach", ten);
            else
                Console.Write("Chuoi '{0}' khong ton tai trong danh sach", ten);
            Console.ReadKey();
        }
    }
}
