using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace _2111906
{
    public class Docfile
    {
        private string filePath;

        public Docfile(string path)
        { 
            filePath = path;
        }

        public static List<KhachHang> ReadFromFile(string filePath) 
        {
            if (!File.Exists(filePath)) 
                return new List<KhachHang>();

            return File.ReadAllLines(filePath)
                .Where(line => !string.IsNullOrWhiteSpace(line))
                .Select(KhachHang.Parse)
                .Where(kh => kh != null)
                .ToList();
        }

        public void WriteToFile(List<KhachHang> khachhangs) 
        {
            var lines = new List<string>();
            foreach (var kh in khachhangs)
            {
                lines.Add(kh.ToString());
            }
            File.WriteAllLines(filePath, lines);
        }
    }
}
