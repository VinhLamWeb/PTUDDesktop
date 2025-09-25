using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChuDe3
{
    public class Student
    {
        public string MSSV { get; set; }
        public string HoTenLot { get; set; }
        public string Ten { get; set; }
        public DateTime NgaySinh { get; set; }
        public string Lop { get; set; }
        public string CMND { get; set; }
        public string SoDT { get; set; }
        public string DiaChi { get; set; }
        public string GioiTinh { get; set; }
        public List<string> MonHocDangKy { get; set; } = new List<string>();

        public override string ToString()
        {
            return $"{MSSV}|{HoTenLot}|{Ten}|{NgaySinh:dd/MM/yyyy}|{Lop}|{CMND}|{SoDT}|{DiaChi}|{GioiTinh}|{string.Join(",", MonHocDangKy)}";

        }

        public static Student Parse(string line)
        {
            var parts = line.Split('|');
            if (parts.Length < 10) return null;

            return new Student
            {
                MSSV = parts[0],
                HoTenLot = parts[1],
                Ten = parts[2],
                NgaySinh = DateTime.ParseExact(parts[3], "dd/MM/yyyy", null),
                Lop = parts[4],
                CMND = parts[5],
                SoDT = parts[6],
                DiaChi = parts[7],
                GioiTinh = parts[8],
                MonHocDangKy = parts[9].Split(',').ToList()
            };
        }
    }

}
