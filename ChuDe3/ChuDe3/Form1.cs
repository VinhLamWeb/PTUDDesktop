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

namespace ChuDe3
{
    public partial class formChinh : Form
    {
        public formChinh()
        {
            InitializeComponent();
        }
        private StudentManager manager;

        private void formChinh_Load(object sender, EventArgs e)
        {
            string filePath = "sinhvien.txt";
            manager = new StudentManager(filePath);   // thêm dòng này
            LoadDataToGrid(manager.GetAll());
        }
        private void LoadDataToGrid(List<Student> students)
        {
            dgvSinhVien.Rows.Clear();
            foreach (var sv in students)
            {
                dgvSinhVien.Rows.Add(
                    sv.MSSV,
                    sv.HoTenLot,
                    sv.Ten,
                    sv.NgaySinh,
                    sv.Lop,
                    sv.CMND,
                    sv.SoDT,
                    sv.DiaChi,
                    sv.GioiTinh,
                    string.Join(", ", sv.MonHocDangKy)
                );
            }
        }
        // Lấy thông tin từ form tạo Student
        private Student GetStudentFromForm()
        {
            // Kiểm tra dữ liệu hợp lệ
            if (string.IsNullOrWhiteSpace(mtxtMSSV.Text) ||
                string.IsNullOrWhiteSpace(txtTenLot.Text) ||
                string.IsNullOrWhiteSpace(txtTen.Text) ||
                string.IsNullOrWhiteSpace(cbLop.Text) ||
                string.IsNullOrWhiteSpace(mtxtCMND.Text) ||
                string.IsNullOrWhiteSpace(mtxtSoDienThoai.Text) ||
                string.IsNullOrWhiteSpace(txtDiaChi.Text))
            {
                MessageBox.Show("Bạn phải nhập đầy đủ thông tin!");
                return null;
            }
            if (mtxtMSSV.Text.Length != 7 || !mtxtMSSV.Text.All(Char.IsDigit))
            {
                MessageBox.Show("MSSV phải gồm 7 chữ số!");
                return null;
            }
            if (mtxtCMND.Text.Length != 9 || !mtxtCMND.Text.All(Char.IsDigit))
            {
                MessageBox.Show("CMND phải gồm 9 chữ số!");
                return null;
            }

            if (mtxtSoDienThoai.Text.Length != 10 || !mtxtSoDienThoai.Text.All(Char.IsDigit))
            {
                MessageBox.Show("Số điện thoại phải gồm 10 chữ số!");
                return null;
            }
            // Lấy danh sách môn học đăng ký
            List<string> monHoc = new List<string>();
            foreach (var item in ckbMonHoc.CheckedItems)
            {
                monHoc.Add(item.ToString());
            }

            string gioiTinh = rdNam.Checked ? "Nam" : "Nữ";
            return new Student
            {
                MSSV = mtxtMSSV.Text,
                HoTenLot = txtTenLot.Text,
                Ten = txtTen.Text,
                Lop = cbLop.Text,
                CMND = mtxtCMND.Text,
                SoDT = mtxtSoDienThoai.Text,
                DiaChi = txtDiaChi.Text,
                NgaySinh = dateBox.Value,
                GioiTinh = gioiTinh,
                MonHocDangKy = monHoc
            };
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            var sv = GetStudentFromForm();
            if (sv == null) return;

            if (manager.Add(sv))
            {
                LoadDataToGrid(manager.GetAll());
                MessageBox.Show("Thêm sinh viên thành công!");
            }
            else
            {
                MessageBox.Show("MSSV đã tồn tại!");
            }
        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            var sv = GetStudentFromForm();
            if (sv == null) return;

            if (manager.Update(sv))
            {
                LoadDataToGrid(manager.GetAll());
                MessageBox.Show("Cập nhật thành công!");
            }
            else
            {
                MessageBox.Show("Không tìm thấy sinh viên để cập nhật!");
            }
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            string keyword = Interaction.InputBox("Nhập từ khóa tìm kiếm:", "Tìm kiếm");
            if (string.IsNullOrWhiteSpace(keyword)) return;

            // Ví dụ: tìm theo Tên
            var list = manager.SearchByTen(keyword);
            LoadDataToGrid(list);
        }

        private void dgvSinhVien_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = dgvSinhVien.Rows[e.RowIndex];
                mtxtMSSV.Text = row.Cells[0].Value.ToString();
                txtTenLot.Text = row.Cells[1].Value.ToString();
                txtTen.Text = row.Cells[2].Value.ToString();
                dateBox.Value = DateTime.Parse(row.Cells[3].Value.ToString());
                cbLop.Text = row.Cells[4].Value.ToString();
                mtxtCMND.Text = row.Cells[5].Value.ToString();
                mtxtSoDienThoai.Text = row.Cells[6].Value.ToString();
                txtDiaChi.Text = row.Cells[7].Value.ToString();
            }
        }

        private void ctxMonHoc_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {
            if (e.ClickedItem.Text == "Thêm môn")
            {
                string mon = Microsoft.VisualBasic.Interaction.InputBox("Nhập tên môn:", "Thêm môn", "");
                if (!string.IsNullOrWhiteSpace(mon))
                {
                    if (!ckbMonHoc.Items.Contains(mon)) // tránh trùng
                    {
                        ckbMonHoc.Items.Add(mon, false);
                    }
                }
            }
            else if (e.ClickedItem.Text == "Xóa môn")
            {
                if (ckbMonHoc.SelectedItem != null)
                {
                    ckbMonHoc.Items.Remove(ckbMonHoc.SelectedItem);
                }
                else
                {
                    MessageBox.Show("Hãy chọn một môn (click chuột trái để bôi xanh) rồi nhấp chuột phải để xóa!");
                }
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void formChinh_FormClosing(object sender, FormClosingEventArgs e)
        {
            if(MessageBox.Show("Bạn có muốn thoát chương trình không?","Thông báo", MessageBoxButtons.OKCancel) == System.Windows.Forms.DialogResult.Cancel)
            {
                e.Cancel = true;
            }
        }
    }
}
