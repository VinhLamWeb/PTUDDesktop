using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2111906
{
    public class KhachHang
    {
        public string MaKH { get; set; }
        public string TenKH { get; set; }

        public string SoDT { get; set; }
        public string DiaChi { get; set; }

        public override string ToString()
        {
            return $"{MaKH}|{TenKH}|{SoDT}|{DiaChi}";
        }

        public static KhachHang Parse (string line)
        {
            var parts = line.Split('|');
            if (parts.Length < 4 ) return null ;

            return new KhachHang
            {
                MaKH = parts[0],
                TenKH = parts[1],
                SoDT = parts[2],
                DiaChi = parts[3]
            };
        }
    }

}
