using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChuDe3
{
    public class StudentManager
    {
        private List<Student> students;
        private FileHelper fileHelper;

        public StudentManager(string path)
        {
            fileHelper = new FileHelper(path);
            students = FileHelper.ReadFromFile(path);
        }

        public List<Student> GetAll()
        {
            return students;
        }
        // ------------------- a. Thêm và Cập nhật -------------------
        public bool Add(Student sv)
        {
            // kiểm tra trùng MSSV
            if (students.Any(s => s.MSSV == sv.MSSV))
                return false; // MSSV đã tồn tại

            students.Add(sv);
            fileHelper.WriteStudents(students); // lưu ra file
            return true;
        }

        public bool Update(Student sv)
        {
            var index = students.FindIndex(s => s.MSSV == sv.MSSV);
            if (index < 0) return false; // không tìm thấy sinh viên

            students[index] = sv; // ghi đè lại thông tin
            fileHelper.WriteStudents(students);
            return true;
        }
        // ------------------- b. Tìm kiếm -------------------
        public List<Student> SearchByMSSV(string mssv)
        {
            return students.Where(s => s.MSSV.Contains(mssv)).ToList();
        }

        public List<Student> SearchByTen(string ten)
        {
            return students.Where(s => s.Ten.IndexOf(ten, StringComparison.OrdinalIgnoreCase) >= 0).ToList();
        }

        public List<Student> SearchByLop(string lop)
        {
            return students.Where(s => s.Lop.IndexOf(lop, StringComparison.OrdinalIgnoreCase) >= 0).ToList();
        }

        
    }
}
