using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace _2111906
{
    public class QuanLyKhachHang
    {
        private List<KhachHang> khachhangs;
        private Docfile docfile;

        public QuanLyKhachHang(string path) 
        {
            docfile = new Docfile(path);
            khachhangs = Docfile.ReadFromFile(path);
        }

        public List<KhachHang> GetAll()
        {
            return khachhangs;
        }

        public bool Add(KhachHang kh)
        {
            // kiểm tra trùng MSSV
            if (khachhangs.Any(s => s.MaKH == kh.MaKH))
                return false; // MSSV đã tồn tại

            khachhangs.Add(kh);
            docfile.WriteToFile(khachhangs); // lưu ra file
            return true;
        }

        public bool Update(KhachHang kh)
        {
            var index = khachhangs.FindIndex(s => s.MaKH == kh.MaKH);
            if (index < 0) return false; // không tìm thấy sinh viên

            khachhangs[index] = kh; // ghi đè lại thông tin
            docfile.WriteToFile(khachhangs);
            return true;
        }
    }
}
