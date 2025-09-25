using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace ChuDe3
{
    public class FileHelper
    {
        private string filePath;

        public FileHelper(string path)
        {
            filePath = path;
        }

        public static List<Student> ReadFromFile(string filePath)
        {
            if (!File.Exists(filePath))
                return new List<Student>();

            return File.ReadAllLines(filePath)
                .Where(line => !string.IsNullOrWhiteSpace(line))
                .Select(Student.Parse)
                .Where(sv => sv != null)   // lọc bỏ dòng lỗi
                .ToList();
        }

        public void WriteStudents(List<Student> students)
        {
            var lines = new List<string>();
            foreach (var sv in students)
            {
                lines.Add(sv.ToString());
            }
            File.WriteAllLines(filePath, lines);
        }
    }
}
