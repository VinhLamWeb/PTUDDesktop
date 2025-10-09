using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using System.IO;
using System.Drawing.Imaging;

namespace _2111906
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private QuanLyKhachHang quanly;

        private void Form1_Load(object sender, EventArgs e)
        {
            string filePath = "khachhang.txt";
            quanly = new QuanLyKhachHang(filePath);
            LoadDataToGrid(quanly.GetAll());
        }
        private void LoadDataToGrid(List<KhachHang> khachhangs)
        {
            dtgDanhSachKhachHang.Rows.Clear();
            foreach (var kh in khachhangs)
            {
                dtgDanhSachKhachHang.Rows.Add(
                    kh.MaKH,
                    kh.TenKH,
                    kh.SoDT,
                    kh.DiaChi
                );
            }
        }

        private KhachHang GetKhachHangFromForm()
        {
            // Kiểm tra dữ liệu hợp lệ
            if (string.IsNullOrWhiteSpace(txtMaKH.Text) ||
                string.IsNullOrWhiteSpace(txtTenKH.Text) ||
                string.IsNullOrWhiteSpace(txtSoDT.Text) ||
                string.IsNullOrWhiteSpace(txtDiaChi.Text))
            {
                MessageBox.Show("Bạn phải nhập đầy đủ thông tin!");
                return null;
            }
            if (txtMaKH.Text.Length != 3 || !txtMaKH.Text.All(Char.IsDigit))
            {
                MessageBox.Show("Mã Khách hàng phải gồm 3 chữ số!");
                return null;
            }
            if (txtSoDT.Text.Length != 10 || !txtSoDT.Text.All(Char.IsDigit))
            {
                MessageBox.Show("Số điện thoại phải gồm 10 chữ số!");
                return null;
            }
            return new KhachHang
            {
                MaKH = txtMaKH.Text,
                TenKH = txtTenKH.Text,
                SoDT = txtSoDT.Text,
                DiaChi = txtDiaChi.Text,
            };
        }

        private void btnMacDinh_Click(object sender, EventArgs e)
        {

        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            /*var sv = GetKhachHangFromForm();
            if (sv == null) return;

            if (quanly.Update(kh))
            {
                LoadDataToGrid(quanly.GetAll());
                MessageBox.Show("Cập nhật thành công!");
            }
            else
            {
                MessageBox.Show("Không tìm thấy sinh viên để cập nhật!");
            }*/
        }

        private void dtgDanhSachKhachHang_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex == 0) 
            {
                var row = dtgDanhSachKhachHang.Rows[e.RowIndex];
                txtMaKH.Text = row.Cells[0].Value.ToString();
                txtTenKH.Text = row.Cells[1].Value.ToString();
                txtSoDT.Text = row.Cells[2].Value.ToString();
                txtDiaChi.Text = row.Cells[3].Value.ToString();
            }
        }
    }
}
