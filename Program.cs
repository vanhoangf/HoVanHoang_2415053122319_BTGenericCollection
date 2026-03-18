using System;
using System.Collections.Generic;

namespace Bai13
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Ho ten: Ho Van Hoang\nMSV: 2415053122319\nLop: 225LTC#01\n");
            List<Student> list = new List<Student>()
            {new Student(1, "Hoang"), new Student(2, "Huy"), new Student(3, "Long"), new Student(4, "An")};
            Console.WriteLine("Danh sach sinh vien:");
            foreach (Student i in list)
                Console.Write(i);
            Console.WriteLine("Tong so sinh vien: {0}", list.Count);
            Console.ReadKey();
        }
    }
}
