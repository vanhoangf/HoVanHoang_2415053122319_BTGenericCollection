using System;
using System.Collections.Generic;

namespace Bai12
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Ho ten: Ho Van Hoang\nMSV: 2415053122319\nLop: 225LTC#01\n");
            List<Student> list = new List<Student>();
            Console.Write("Nhap so luong sinh vien cua danh sach: ");
            int n = int.Parse(Console.ReadLine());
            for (int i = 0; i < n; i++)
            {
                Console.WriteLine("Nhap vao thong tin sinh vien thu {0}: ", i + 1);
                Console.Write("Id: ");
                int id = int.Parse(Console.ReadLine());
                Console.Write("Ten: ");
                string ten = Console.ReadLine();
                list.Add(new Student(id, ten));
            }
            bool timThay = false;
            Console.Write("Nhap vao ten sinh vien muon tim: ");
            string tenSV = Console.ReadLine();
            Console.Write("Ket qua tim kiem: \n");
            foreach (Student student in list)
            {
                if (student.Name.Equals(tenSV, StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine(student);
                    timThay = true;
                }
            }

            if (!timThay)
                Console.WriteLine("Khong tim thay sinh vien co ten: {0}", tenSV);
                
            Console.ReadKey();
        }
    }
}
