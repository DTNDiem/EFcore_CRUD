
using System;
using System.Globalization;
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

        private async void Form1_Load(object? sender, EventArgs e)
        {
            await TaiDanhSachLop();
            await TaiDanhSach();
        }

        private async Task TaiDanhSachLop()
        {
            try
            {
                using (var db = new AppDbContext())
                {
                    var ds = await db.Classes
                        .AsNoTracking()
                        .OrderBy(c => c.Name)
                        .ToListAsync();

                    cboLop.DataSource = null;
                    cboLop.DataSource = ds;
                    cboLop.DisplayMember = "Name";
                    cboLop.ValueMember = "Id";
                    cboLop.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Loi tai danh sach lop: " + ex.Message);
            }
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
                        .Select(s => new
                        {
                            s.Id,
                            s.FullName,
                            s.Grade,
                            s.ClassId,
                            ClassName = s.Class != null
                                ? s.Class.Name
                                : "Chua co lop"
                        })
                        .ToListAsync();

                    dgvSinhVien.DataSource = null;
                    dgvSinhVien.DataSource = ds;

                    lblTrangThai.Text =
                        "Da tai " + ds.Count + " sinh vien.";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Loi tai du lieu: " + ex.Message);
            }
        }

        private bool KiemTraDuLieu(out double diem, out int maLop)
        {
            diem = 0;
            maLop = 0;

            if (string.IsNullOrWhiteSpace(txtHoTen.Text))
            {
                MessageBox.Show("Vui long nhap ho ten!");
                txtHoTen.Focus();
                return false;
            }

            string chuoiDiem = txtDiem.Text.Trim().Replace(',', '.');

            if (!double.TryParse(
                chuoiDiem,
                NumberStyles.Number,
                CultureInfo.InvariantCulture,
                out diem))
            {
                MessageBox.Show("Diem phai la so!");
                txtDiem.Focus();
                return false;
            }

            if (diem < 0 || diem > 10)
            {
                MessageBox.Show("Diem phai tu 0 den 10!");
                txtDiem.Focus();
                return false;
            }

            if (cboLop.SelectedValue == null ||
                !int.TryParse(
                    Convert.ToString(cboLop.SelectedValue),
                    out maLop))
            {
                MessageBox.Show("Vui long chon lop!");
                cboLop.Focus();
                return false;
            }

            return true;
        }

        private int? LayMaSinhVienDangChon()
        {
            var row = dgvSinhVien.CurrentRow;

            if (row == null || row.IsNewRow)
                return null;

            object? giaTri = row.Cells["Id"].Value;

            if (giaTri == null || giaTri == DBNull.Value)
                return null;

            if (int.TryParse(Convert.ToString(giaTri), out int id))
                return id;

            return null;
        }

        private async void btnThem_Click(object? sender, EventArgs e)
        {
            if (!KiemTraDuLieu(out double diem, out int maLop))
                return;

            try
            {
                using (var db = new AppDbContext())
                {
                    Student sv = new Student();

                    sv.FullName = txtHoTen.Text.Trim();
                    sv.Grade = diem;
                    sv.ClassId = maLop;

                    db.Students.Add(sv);

                    await db.SaveChangesAsync();
                }

                MessageBox.Show("Them sinh vien thanh cong!");

                txtHoTen.Clear();
                txtDiem.Clear();

                await TaiDanhSach();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Loi them sinh vien: " + ex.Message);
            }
        }

        private async void btnSua_Click(object? sender, EventArgs e)
        {
            int? id = LayMaSinhVienDangChon();

            if (id == null)
            {
                MessageBox.Show("Vui long chon sinh vien!");
                return;
            }

            if (!KiemTraDuLieu(out double diem, out int maLop))
                return;

            try
            {
                using (var db = new AppDbContext())
                {
                    var sv = await db.Students.FindAsync(id.Value);

                    if (sv == null)
                    {
                        MessageBox.Show("Khong tim thay sinh vien!");
                        return;
                    }

                    sv.FullName = txtHoTen.Text.Trim();
                    sv.Grade = diem;
                    sv.ClassId = maLop;

                    await db.SaveChangesAsync();
                }

                MessageBox.Show("Sua sinh vien thanh cong!");

                await TaiDanhSach();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Loi sua sinh vien: " + ex.Message);
            }
        }

        private async void btnXoa_Click(object? sender, EventArgs e)
        {
            int? id = LayMaSinhVienDangChon();

            if (id == null)
            {
                MessageBox.Show("Vui long chon sinh vien!");
                return;
            }

            DialogResult kq = MessageBox.Show(
                "Ban co chac muon xoa sinh vien nay?",
                "Thong bao",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (kq != DialogResult.Yes)
                return;

            try
            {
                using (var db = new AppDbContext())
                {
                    var sv = await db.Students.FindAsync(id.Value);

                    if (sv != null)
                    {
                        db.Students.Remove(sv);
                        await db.SaveChangesAsync();
                    }
                }

                MessageBox.Show("Xoa sinh vien thanh cong!");

                txtHoTen.Clear();
                txtDiem.Clear();

                await TaiDanhSach();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Loi xoa sinh vien: " + ex.Message);
            }
        }

        private async void btnTaiLai_Click(object? sender, EventArgs e)
        {
            txtHoTen.Clear();
            txtDiem.Clear();

            await TaiDanhSachLop();
            await TaiDanhSach();
        }

        private async void btnLocDat_Click(object? sender, EventArgs e)
        {
            try
            {
                using (var db = new AppDbContext())
                {
                    var ds = await db.Students
                        .AsNoTracking()
                        .Where(s => s.Grade >= 5)
                        .OrderBy(s => s.Id)
                        .Select(s => new
                        {
                            s.Id,
                            s.FullName,
                            s.Grade,
                            s.ClassId,
                            ClassName = s.Class != null
                                ? s.Class.Name
                                : "Chua co lop"
                        })
                        .ToListAsync();

                    dgvSinhVien.DataSource = null;
                    dgvSinhVien.DataSource = ds;

                    lblTrangThai.Text =
                        "Co " + ds.Count + " sinh vien dat (>=5).";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Loi loc sinh vien: " + ex.Message);
            }
        }

        private async void btnThemLop_Click(object? sender, EventArgs e)
        {
            string tenLop = Microsoft.VisualBasic.Interaction.InputBox(
                "Nhap ten lop:",
                "Them lop");

            tenLop = tenLop.Trim();

            if (string.IsNullOrWhiteSpace(tenLop))
                return;

            try
            {
                int maLop;

                using (var db = new AppDbContext())
                {
                    bool daTonTai = await db.Classes
                        .AnyAsync(c => c.Name == tenLop);

                    if (daTonTai)
                    {
                        MessageBox.Show("Lop da ton tai!");
                        return;
                    }

                    Class lop = new Class();
                    lop.Name = tenLop;

                    db.Classes.Add(lop);

                    await db.SaveChangesAsync();

                    maLop = lop.Id;
                }

                await TaiDanhSachLop();

                cboLop.SelectedValue = maLop;

                MessageBox.Show("Them lop thanh cong!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Loi them lop: " + ex.Message);
            }
        }

        private void dgvSinhVien_SelectionChanged(object? sender, EventArgs e)
        {
            var row = dgvSinhVien.CurrentRow;

            if (row == null || row.IsNewRow)
                return;

            txtHoTen.Text =
                Convert.ToString(row.Cells["FullName"].Value) ?? "";

            txtDiem.Text =
                Convert.ToString(row.Cells["Grade"].Value) ?? "";

            object? maLop = row.Cells["ClassId"].Value;

            if (maLop == null || maLop == DBNull.Value)
            {
                cboLop.SelectedIndex = -1;
            }
            else
            {
                cboLop.SelectedValue = Convert.ToInt32(maLop);
            }
        }
    }
}
