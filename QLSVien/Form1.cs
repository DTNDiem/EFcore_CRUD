
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;
using QLSVien.model;

namespace QLSVien
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            btnThem.Click += btnThem_Click;
            btnSua.Click += btnSua_Click;
            btnXoa.Click += btnXoa_Click;
            btnTaiLai.Click += btnTaiLai_Click;
            btnLocDat.Click += btnLocDat_Click;
            dgvSinhVien.SelectionChanged += dgvSinhVien_SelectionChanged;

            Load += Form1_Load;
        }

        private async void Form1_Load(object sender, EventArgs e)
        {
            await TaiDanhSach();
        }

        private async Task TaiDanhSach()
        {
            try
            {
                using (var db = new AppDbContext())
                {
                    var ds = await db.Students
                        .AsNoTracking()
                        .OrderBy(s => s.Id)
                        .ToListAsync();

                    dgvSinhVien.DataSource = null;
                    dgvSinhVien.DataSource = ds;

                    lblTrangThai.Text = "Đã tải " + ds.Count + " sinh viên.";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message);
            }
        }

        private bool KiemTraDuLieu()
        {
            if (string.IsNullOrWhiteSpace(txtHoTen.Text))
            {
                MessageBox.Show("Vui lòng nhập họ tên!");
                txtHoTen.Focus();
                return false;
            }

            if (!double.TryParse(txtDiem.Text, out double diem))
            {
                MessageBox.Show("Điểm phải là số!");
                txtDiem.Focus();
                return false;
            }

            if (diem < 0 || diem > 10)
            {
                MessageBox.Show("Điểm phải từ 0 đến 10!");
                txtDiem.Focus();
                return false;
            }

            return true;
        }

        private async void btnThem_Click(object sender, EventArgs e)
        {
            if (!KiemTraDuLieu())
                return;

            try
            {
                using (var db = new AppDbContext())
                {
                    Student sv = new Student();

                    sv.FullName = txtHoTen.Text.Trim();
                    sv.Grade = double.Parse(txtDiem.Text);

                    db.Students.Add(sv);

                    await db.SaveChangesAsync();
                }

                MessageBox.Show("Thêm sinh viên thành công!");

                txtHoTen.Clear();
                txtDiem.Clear();

                await TaiDanhSach();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thêm sinh viên: " + ex.Message);
            }
        }

        private async void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvSinhVien.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn sinh viên!");
                return;
            }

            if (!KiemTraDuLieu())
                return;

            int id = Convert.ToInt32(
                dgvSinhVien.CurrentRow.Cells["Id"].Value);

            try
            {
                using (var db = new AppDbContext())
                {
                    var sv = await db.Students.FindAsync(id);

                    if (sv == null)
                    {
                        MessageBox.Show("Không tìm thấy sinh viên!");
                        return;
                    }

                    sv.FullName = txtHoTen.Text.Trim();
                    sv.Grade = double.Parse(txtDiem.Text);

                    await db.SaveChangesAsync();
                }

                MessageBox.Show("Sửa thành công!");

                await TaiDanhSach();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi sửa: " + ex.Message);
            }
        }

        private async void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvSinhVien.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn sinh viên!");
                return;
            }

            int id = Convert.ToInt32(
                dgvSinhVien.CurrentRow.Cells["Id"].Value);

            if (MessageBox.Show(
                "Bạn có chắc muốn xóa sinh viên này?",
                "Thông báo",
                MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;

            try
            {
                using (var db = new AppDbContext())
                {
                    var sv = await db.Students.FindAsync(id);

                    if (sv != null)
                    {
                        db.Students.Remove(sv);
                        await db.SaveChangesAsync();
                    }
                }

                MessageBox.Show("Xóa thành công!");

                txtHoTen.Clear();
                txtDiem.Clear();

                await TaiDanhSach();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xóa: " + ex.Message);
            }
        }

        private async void btnTaiLai_Click(object sender, EventArgs e)
        {
            txtHoTen.Clear();
            txtDiem.Clear();

            await TaiDanhSach();
        }

        private async void btnLocDat_Click(object sender, EventArgs e)
        {
            try
            {
                using (var db = new AppDbContext())
                {
                    var ds = await db.Students
                        .AsNoTracking()
                        .Where(s => s.Grade >= 5)
                        .OrderBy(s => s.Id)
                        .ToListAsync();

                    dgvSinhVien.DataSource = null;
                    dgvSinhVien.DataSource = ds;

                    lblTrangThai.Text =
                        "Có " + ds.Count + " sinh viên đạt (>=5).";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi lọc: " + ex.Message);
            }
        }

        private void dgvSinhVien_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvSinhVien.CurrentRow == null ||
                dgvSinhVien.CurrentRow.IsNewRow)
                return;

            if (dgvSinhVien.CurrentRow.Cells["FullName"].Value != null)
            {
                txtHoTen.Text = dgvSinhVien.CurrentRow
                    .Cells["FullName"].Value.ToString();
            }

            if (dgvSinhVien.CurrentRow.Cells["Grade"].Value != null)
            {
                txtDiem.Text = dgvSinhVien.CurrentRow
                    .Cells["Grade"].Value.ToString();
            }
        }
    }
}
