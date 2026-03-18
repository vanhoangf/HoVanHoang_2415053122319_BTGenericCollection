using System;
using System.Collections.Generic;

namespace Bai11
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
                Console.WriteLine("Nhap vao thong tin sinh vien thu {0}: ", i+1);
                Console.Write("Id: ");
                int id = int.Parse(Console.ReadLine());
                Console.Write("Ten: ");
                string ten = Console.ReadLine();
                list.Add(new Student(id, ten));
            }
            Console.WriteLine("\nDanh sach sinh vien:");
            foreach (Student student in list) 
                Console.Write(student);
            Console.ReadKey();
        }
    }
}
