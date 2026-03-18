using System;
using System.Collections.Generic;
namespace Bai14
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Ho ten: Ho Van Hoang\nMSV: 2415053122319\nLop: 225LTC#01\n");
            List<Student> list = new List<Student>()
            {new Student(1, "Hoang"), new Student(2, "Huy"), new Student(3, "Long"), new Student(4, "An")};
            Console.Write("Nhap ID sinh vien muon xoa: ");
            int id = int.Parse(Console.ReadLine());
            for (int i = 0;  i < list.Count; i++)
                if (list[i].Id == id)
                    list.Remove(list[i]);
            Console.WriteLine("Danh sach sinh vien sau khi xoa:");
            foreach (Student student in list)
                Console.Write(student);
            Console.ReadKey();
        }
    }
}
