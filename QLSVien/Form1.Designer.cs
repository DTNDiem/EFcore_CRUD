
namespace QLSVien
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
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

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support.
        /// </summary>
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
            lblTieuDe.Font = new System.Drawing.Font("Arial", 18F, System.Drawing.FontStyle.Bold);
            lblTieuDe.Location = new System.Drawing.Point(25, 25);
            lblTieuDe.Size = new System.Drawing.Size(875, 45);
            lblTieuDe.Text = "QUẢN LÝ SINH VIÊN - EF CORE (CRUD ĐẦY ĐỦ)";
            lblTieuDe.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // lblHoTen
            lblHoTen.AutoSize = true;
            lblHoTen.Location = new System.Drawing.Point(40, 105);
            lblHoTen.Size = new System.Drawing.Size(55, 20);
            lblHoTen.Text = "Họ tên:";

            // txtHoTen
            txtHoTen.Location = new System.Drawing.Point(110, 100);
            txtHoTen.Size = new System.Drawing.Size(230, 26);
            txtHoTen.Font = new System.Drawing.Font("Arial", 11F);

            // lblDiem
            lblDiem.AutoSize = true;
            lblDiem.Location = new System.Drawing.Point(405, 105);
            lblDiem.Size = new System.Drawing.Size(42, 20);
            lblDiem.Text = "Điểm:";

            // txtDiem
            txtDiem.Location = new System.Drawing.Point(465, 100);
            txtDiem.Size = new System.Drawing.Size(150, 26);
            txtDiem.Font = new System.Drawing.Font("Arial", 11F);

            // btnThem
            btnThem.Location = new System.Drawing.Point(40, 155);
            btnThem.Size = new System.Drawing.Size(115, 38);
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;

            // btnSua
            btnSua.Location = new System.Drawing.Point(175, 155);
            btnSua.Size = new System.Drawing.Size(115, 38);
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = true;

            // btnXoa
            btnXoa.Location = new System.Drawing.Point(310, 155);
            btnXoa.Size = new System.Drawing.Size(115, 38);
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;

            // btnTaiLai
            btnTaiLai.Location = new System.Drawing.Point(445, 155);
            btnTaiLai.Size = new System.Drawing.Size(155, 38);
            btnTaiLai.Text = "Tải lại danh sách";
            btnTaiLai.UseVisualStyleBackColor = true;

            // btnLocDat
            btnLocDat.Location = new System.Drawing.Point(620, 155);
            btnLocDat.Size = new System.Drawing.Size(175, 38);
            btnLocDat.Text = "Lọc SV đạt (>=5)";
            btnLocDat.UseVisualStyleBackColor = true;

            // dgvSinhVien
            dgvSinhVien.Location = new System.Drawing.Point(40, 215);
            dgvSinhVien.Size = new System.Drawing.Size(847, 260);
            dgvSinhVien.BackgroundColor = System.Drawing.Color.DarkGray;
            dgvSinhVien.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            dgvSinhVien.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dgvSinhVien.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvSinhVien.MultiSelect = false;
            dgvSinhVien.ReadOnly = true;
            dgvSinhVien.AllowUserToAddRows = false;
            dgvSinhVien.AllowUserToDeleteRows = false;
            dgvSinhVien.RowHeadersVisible = false;
            dgvSinhVien.AutoGenerateColumns = false;

            dgvSinhVien.Columns.Add(new System.Windows.Forms.DataGridViewTextBoxColumn
            {
                Name = "Id",
                HeaderText = "Id",
                DataPropertyName = "Id"
            });

            dgvSinhVien.Columns.Add(new System.Windows.Forms.DataGridViewTextBoxColumn
            {
                Name = "FullName",
                HeaderText = "FullName",
                DataPropertyName = "FullName"
            });

            dgvSinhVien.Columns.Add(new System.Windows.Forms.DataGridViewTextBoxColumn
            {
                Name = "Grade",
                HeaderText = "Grade",
                DataPropertyName = "Grade"
            });

            // lblTrangThai
            lblTrangThai.AutoSize = true;
            lblTrangThai.Location = new System.Drawing.Point(42, 495);
            lblTrangThai.Font = new System.Drawing.Font("Arial", 11F);
            lblTrangThai.ForeColor = System.Drawing.Color.Green;
            lblTrangThai.Text = "Sẵn sàng.";

            // Form1
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            ClientSize = new System.Drawing.Size(927, 577);
            MinimumSize = new System.Drawing.Size(943, 616);
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "Quản lý sinh viên - EF Core";
            BackColor = System.Drawing.SystemColors.Control;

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

        #endregion
    }
}
