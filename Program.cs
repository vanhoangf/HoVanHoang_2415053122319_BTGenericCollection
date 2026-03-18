using System;
using System.Collections.Generic;

namespace Bai18
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Ho ten: Ho Van Hoang\nMSV: 2415053122319\nLop: 225LTC#01\n");
            List<Student> list = new List<Student>();
            Console.Write("Nhap so luong sinh vien: ");
            int n = int.Parse(Console.ReadLine());
            if (n <= 0)
            {
                Console.WriteLine("Danh sach rong!");
                Console.ReadKey();
                return;
            }
            for (int i = 0; i < n; i++)
            {
                Console.WriteLine("\nNhap thong tin sinh vien thu {0}:", i + 1);
                Student sv = new Student();
                Console.Write("Ten: ");
                sv.Name = Console.ReadLine();
                Console.Write("Diem: ");
                sv.Score = double.Parse(Console.ReadLine());
                list.Add(sv);
            }
            Student svMax = list[0];
            foreach (Student sv in list)
                if (sv.Score > svMax.Score)
                    svMax = sv;
            Console.WriteLine("\n==================================");
            Console.WriteLine("Sinh vien co diem cao nhat la:");
            Console.WriteLine("Ten: {0} - Diem: {1}", svMax.Name, svMax.Score);
            Console.ReadKey();
        }
    }
}
