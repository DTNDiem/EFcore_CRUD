
namespace QLSVien
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Label lblHoTen;
        private System.Windows.Forms.Label lblDiem;
        private System.Windows.Forms.Label lblTrangThai;

        private System.Windows.Forms.TextBox txtHoTen;
        private System.Windows.Forms.TextBox txtDiem;

        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Button btnTaiLai;
        private System.Windows.Forms.Button btnLocDat;

        private System.Windows.Forms.DataGridView dgvSinhVien;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTieuDe = new System.Windows.Forms.Label();
            lblHoTen = new System.Windows.Forms.Label();
            lblDiem = new System.Windows.Forms.Label();
            lblTrangThai = new System.Windows.Forms.Label();

            txtHoTen = new System.Windows.Forms.TextBox();
            txtDiem = new System.Windows.Forms.TextBox();

            btnThem = new System.Windows.Forms.Button();
            btnSua = new System.Windows.Forms.Button();
            btnXoa = new System.Windows.Forms.Button();
            btnTaiLai = new System.Windows.Forms.Button();
            btnLocDat = new System.Windows.Forms.Button();

            dgvSinhVien = new System.Windows.Forms.DataGridView();

            ((System.ComponentModel.ISupportInitialize)dgvSinhVien).BeginInit();
            SuspendLayout();

            // lblTieuDe
            lblTieuDe.AutoSize = false;
            lblTieuDe.Font = new System.Drawing.Font("Arial", 17F, System.Drawing.FontStyle.Bold);
            lblTieuDe.Location = new System.Drawing.Point(30, 25);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new System.Drawing.Size(740, 40);
            lblTieuDe.Text = "QUẢN LÝ SINH VIÊN - EF CORE (CRUD ĐẦY ĐỦ)";
            lblTieuDe.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // lblHoTen
            lblHoTen.Location = new System.Drawing.Point(45, 100);
            lblHoTen.Name = "lblHoTen";
            lblHoTen.Size = new System.Drawing.Size(60, 30);
            lblHoTen.Text = "Họ tên:";
            lblHoTen.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // txtHoTen
            txtHoTen.Location = new System.Drawing.Point(110, 100);
            txtHoTen.Name = "txtHoTen";
            txtHoTen.Size = new System.Drawing.Size(220, 27);

            // lblDiem
            lblDiem.Location = new System.Drawing.Point(390, 100);
            lblDiem.Name = "lblDiem";
            lblDiem.Size = new System.Drawing.Size(50, 30);
            lblDiem.Text = "Điểm:";
            lblDiem.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // txtDiem
            txtDiem.Location = new System.Drawing.Point(450, 100);
            txtDiem.Name = "txtDiem";
            txtDiem.Size = new System.Drawing.Size(130, 27);

            // btnThem
            btnThem.Location = new System.Drawing.Point(45, 155);
            btnThem.Name = "btnThem";
            btnThem.Size = new System.Drawing.Size(110, 40);
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;

            // btnSua
            btnSua.Location = new System.Drawing.Point(170, 155);
            btnSua.Name = "btnSua";
            btnSua.Size = new System.Drawing.Size(110, 40);
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = true;

            // btnXoa
            btnXoa.Location = new System.Drawing.Point(295, 155);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new System.Drawing.Size(110, 40);
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;

            // btnTaiLai
            btnTaiLai.Location = new System.Drawing.Point(420, 155);
            btnTaiLai.Name = "btnTaiLai";
            btnTaiLai.Size = new System.Drawing.Size(145, 40);
            btnTaiLai.Text = "Tải lại danh sách";
            btnTaiLai.UseVisualStyleBackColor = true;

            // btnLocDat
            btnLocDat.Location = new System.Drawing.Point(580, 155);
            btnLocDat.Name = "btnLocDat";
            btnLocDat.Size = new System.Drawing.Size(155, 40);
            btnLocDat.Text = "Lọc SV đạt (>=5)";
            btnLocDat.UseVisualStyleBackColor = true;

            // dgvSinhVien
            dgvSinhVien.Location = new System.Drawing.Point(45, 220);
            dgvSinhVien.Name = "dgvSinhVien";
            dgvSinhVien.Size = new System.Drawing.Size(690, 220);
            dgvSinhVien.ReadOnly = true;
            dgvSinhVien.AllowUserToAddRows = false;
            dgvSinhVien.AllowUserToDeleteRows = false;
            dgvSinhVien.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvSinhVien.MultiSelect = false;
            dgvSinhVien.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dgvSinhVien.RowHeadersVisible = false;

            // lblTrangThai
            lblTrangThai.Location = new System.Drawing.Point(45, 465);
            lblTrangThai.Name = "lblTrangThai";
            lblTrangThai.Size = new System.Drawing.Size(690, 30);
            lblTrangThai.Text = "Sẵn sàng.";
            lblTrangThai.ForeColor = System.Drawing.Color.DarkGreen;

            // Form1
            AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(800, 530);
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            Text = "Quản lý sinh viên - EF Core";

            Controls.Add(lblTieuDe);
            Controls.Add(lblHoTen);
            Controls.Add(txtHoTen);
            Controls.Add(lblDiem);
            Controls.Add(txtDiem);

            Controls.Add(btnThem);
            Controls.Add(btnSua);
            Controls.Add(btnXoa);
            Controls.Add(btnTaiLai);
            Controls.Add(btnLocDat);

            Controls.Add(dgvSinhVien);
            Controls.Add(lblTrangThai);

            ((System.ComponentModel.ISupportInitialize)dgvSinhVien).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
