using System;
using System.Collections.Generic;

namespace Bai15
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Ho ten: Ho Van Hoang\nMSV: 2415053122319\nLop: 225LTC#01\n");
            Dictionary<string, string> tuDien = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            tuDien.Add("Hello", "Xin chao");
            tuDien.Add("Apple", "Qua tao");
            tuDien.Add("Computer", "May tinh");
            tuDien.Add("Programming", "Lap trinh");
            tuDien.Add("Student", "Sinh vien");

            Console.Write("Nhap tu tieng Anh can tra nghia: ");
            string tuTiengAnh = Console.ReadLine();
            if (tuDien.TryGetValue(tuTiengAnh, out string nghiaTiengViet))
                Console.WriteLine("Nghia cua tu '{0}' la: {1}", tuTiengAnh, nghiaTiengViet);
            else
                Console.WriteLine("Tu '{0}' chua co trong tu dien.", tuTiengAnh);
            Console.ReadKey();
        }
    }
}
