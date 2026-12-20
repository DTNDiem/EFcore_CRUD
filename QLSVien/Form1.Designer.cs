
namespace QLSVien
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Label lblHoTen;
        private System.Windows.Forms.Label lblDiem;
        private System.Windows.Forms.Label lblLop;
        private System.Windows.Forms.Label lblTrangThai;

        private System.Windows.Forms.TextBox txtHoTen;
        private System.Windows.Forms.TextBox txtDiem;

        private System.Windows.Forms.ComboBox cboLop;

        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Button btnTaiLai;
        private System.Windows.Forms.Button btnLocDat;
        private System.Windows.Forms.Button btnThemLop;

        private System.Windows.Forms.DataGridView dgvSinhVien;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblTieuDe = new System.Windows.Forms.Label();
            lblHoTen = new System.Windows.Forms.Label();
            lblDiem = new System.Windows.Forms.Label();
            lblLop = new System.Windows.Forms.Label();
            lblTrangThai = new System.Windows.Forms.Label();

            txtHoTen = new System.Windows.Forms.TextBox();
            txtDiem = new System.Windows.Forms.TextBox();

            cboLop = new System.Windows.Forms.ComboBox();

            btnThem = new System.Windows.Forms.Button();
            btnSua = new System.Windows.Forms.Button();
            btnXoa = new System.Windows.Forms.Button();
            btnTaiLai = new System.Windows.Forms.Button();
            btnLocDat = new System.Windows.Forms.Button();
            btnThemLop = new System.Windows.Forms.Button();

            dgvSinhVien = new System.Windows.Forms.DataGridView();

            ((System.ComponentModel.ISupportInitialize)dgvSinhVien).BeginInit();
            SuspendLayout();

            // lblTieuDe
            lblTieuDe.Font = new System.Drawing.Font("Arial", 18F, System.Drawing.FontStyle.Bold);
            lblTieuDe.Location = new System.Drawing.Point(25, 25);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new System.Drawing.Size(875, 45);
            lblTieuDe.TabIndex = 0;
            lblTieuDe.Text = "QUAN LY SINH VIEN - EF CORE";
            lblTieuDe.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // lblHoTen
            lblHoTen.AutoSize = true;
            lblHoTen.Location = new System.Drawing.Point(30, 105);
            lblHoTen.Name = "lblHoTen";
            lblHoTen.Size = new System.Drawing.Size(55, 20);
            lblHoTen.TabIndex = 1;
            lblHoTen.Text = "Ho ten:";

            // txtHoTen
            txtHoTen.Location = new System.Drawing.Point(90, 100);
            txtHoTen.Name = "txtHoTen";
            txtHoTen.Size = new System.Drawing.Size(210, 26);
            txtHoTen.TabIndex = 2;

            // lblDiem
            lblDiem.AutoSize = true;
            lblDiem.Location = new System.Drawing.Point(320, 105);
            lblDiem.Name = "lblDiem";
            lblDiem.Size = new System.Drawing.Size(42, 20);
            lblDiem.TabIndex = 3;
            lblDiem.Text = "Diem:";

            // txtDiem
            txtDiem.Location = new System.Drawing.Point(370, 100);
            txtDiem.Name = "txtDiem";
            txtDiem.Size = new System.Drawing.Size(95, 26);
            txtDiem.TabIndex = 4;

            // lblLop
            lblLop.AutoSize = true;
            lblLop.Location = new System.Drawing.Point(480, 105);
            lblLop.Name = "lblLop";
            lblLop.Size = new System.Drawing.Size(35, 20);
            lblLop.TabIndex = 5;
            lblLop.Text = "Lop:";

            // cboLop
            cboLop.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cboLop.FormattingEnabled = true;
            cboLop.Location = new System.Drawing.Point(525, 100);
            cboLop.Name = "cboLop";
            cboLop.Size = new System.Drawing.Size(155, 28);
            cboLop.TabIndex = 6;

            // btnThemLop
            btnThemLop.Location = new System.Drawing.Point(695, 98);
            btnThemLop.Name = "btnThemLop";
            btnThemLop.Size = new System.Drawing.Size(115, 32);
            btnThemLop.TabIndex = 7;
            btnThemLop.Text = "Them lop";
            btnThemLop.UseVisualStyleBackColor = true;
            btnThemLop.Click += new System.EventHandler(this.btnThemLop_Click);

            // btnThem
            btnThem.Location = new System.Drawing.Point(40, 155);
            btnThem.Name = "btnThem";
            btnThem.Size = new System.Drawing.Size(115, 38);
            btnThem.TabIndex = 8;
            btnThem.Text = "Them";
            btnThem.UseVisualStyleBackColor = true;

            // btnSua
            btnSua.Location = new System.Drawing.Point(175, 155);
            btnSua.Name = "btnSua";
            btnSua.Size = new System.Drawing.Size(115, 38);
            btnSua.TabIndex = 9;
            btnSua.Text = "Sua";
            btnSua.UseVisualStyleBackColor = true;

            // btnXoa
            btnXoa.Location = new System.Drawing.Point(310, 155);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new System.Drawing.Size(115, 38);
            btnXoa.TabIndex = 10;
            btnXoa.Text = "Xoa";
            btnXoa.UseVisualStyleBackColor = true;

            // btnTaiLai
            btnTaiLai.Location = new System.Drawing.Point(445, 155);
            btnTaiLai.Name = "btnTaiLai";
            btnTaiLai.Size = new System.Drawing.Size(155, 38);
            btnTaiLai.TabIndex = 11;
            btnTaiLai.Text = "Tai lai danh sach";
            btnTaiLai.UseVisualStyleBackColor = true;

            // btnLocDat
            btnLocDat.Location = new System.Drawing.Point(620, 155);
            btnLocDat.Name = "btnLocDat";
            btnLocDat.Size = new System.Drawing.Size(175, 38);
            btnLocDat.TabIndex = 12;
            btnLocDat.Text = "Loc SV dat (>=5)";
            btnLocDat.UseVisualStyleBackColor = true;

            // dgvSinhVien
            dgvSinhVien.Location = new System.Drawing.Point(40, 215);
            dgvSinhVien.Name = "dgvSinhVien";
            dgvSinhVien.Size = new System.Drawing.Size(847, 260);
            dgvSinhVien.TabIndex = 13;
            dgvSinhVien.BackgroundColor = System.Drawing.Color.White;
            dgvSinhVien.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            dgvSinhVien.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dgvSinhVien.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvSinhVien.MultiSelect = false;
            dgvSinhVien.ReadOnly = true;
            dgvSinhVien.AllowUserToAddRows = false;
            dgvSinhVien.AllowUserToDeleteRows = false;
            dgvSinhVien.RowHeadersVisible = false;
            dgvSinhVien.AutoGenerateColumns = false;

            // Cot Id
            dgvSinhVien.Columns.Add(new System.Windows.Forms.DataGridViewTextBoxColumn
            {
                Name = "Id",
                HeaderText = "Ma SV",
                DataPropertyName = "Id"
            });

            // Cot FullName
            dgvSinhVien.Columns.Add(new System.Windows.Forms.DataGridViewTextBoxColumn
            {
                Name = "FullName",
                HeaderText = "Ho ten",
                DataPropertyName = "FullName"
            });

            // Cot Grade
            dgvSinhVien.Columns.Add(new System.Windows.Forms.DataGridViewTextBoxColumn
            {
                Name = "Grade",
                HeaderText = "Diem",
                DataPropertyName = "Grade"
            });

            // Cot ClassName
            dgvSinhVien.Columns.Add(new System.Windows.Forms.DataGridViewTextBoxColumn
            {
                Name = "ClassName",
                HeaderText = "Lop",
                DataPropertyName = "ClassName"
            });

            // Cot ClassId
            dgvSinhVien.Columns.Add(new System.Windows.Forms.DataGridViewTextBoxColumn
            {
                Name = "ClassId",
                DataPropertyName = "ClassId",
                Visible = false
            });

            // lblTrangThai
            lblTrangThai.AutoSize = true;
            lblTrangThai.Location = new System.Drawing.Point(42, 495);
            lblTrangThai.Name = "lblTrangThai";
            lblTrangThai.Size = new System.Drawing.Size(80, 20);
            lblTrangThai.TabIndex = 14;
            lblTrangThai.ForeColor = System.Drawing.Color.Green;
            lblTrangThai.Text = "San sang.";

            // Form1
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            ClientSize = new System.Drawing.Size(927, 577);
            MinimumSize = new System.Drawing.Size(943, 616);
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "Quan ly sinh vien - EF Core";
            BackColor = System.Drawing.SystemColors.Control;

            Controls.Add(lblTieuDe);
            Controls.Add(lblHoTen);
            Controls.Add(txtHoTen);
            Controls.Add(lblDiem);
            Controls.Add(txtDiem);
            Controls.Add(lblLop);
            Controls.Add(cboLop);
            Controls.Add(btnThemLop);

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
