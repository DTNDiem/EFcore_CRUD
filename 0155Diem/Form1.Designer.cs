
namespace _0155Diem
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Label lblTrangThai;
        private System.Windows.Forms.Button btnTaoDuLieuMau;
        private System.Windows.Forms.Button btnTaiDuLieu;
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
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.lblTrangThai = new System.Windows.Forms.Label();
            this.btnTaoDuLieuMau = new System.Windows.Forms.Button();
            this.btnTaiDuLieu = new System.Windows.Forms.Button();
            this.dgvSinhVien = new System.Windows.Forms.DataGridView();

            ((System.ComponentModel.ISupportInitialize)(this.dgvSinhVien)).BeginInit();
            this.SuspendLayout();

            // lblTieuDe
            this.lblTieuDe.AutoSize = true;
            this.lblTieuDe.Font = new System.Drawing.Font("Arial", 14F, System.Drawing.FontStyle.Bold);
            this.lblTieuDe.Location = new System.Drawing.Point(120, 20);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Size = new System.Drawing.Size(400, 25);
            this.lblTieuDe.Text = "DEMO ADO.NET - KET NOI SQL SERVER";

            // btnTaoDuLieuMau
            this.btnTaoDuLieuMau.Location = new System.Drawing.Point(30, 65);
            this.btnTaoDuLieuMau.Name = "btnTaoDuLieuMau";
            this.btnTaoDuLieuMau.Size = new System.Drawing.Size(270, 35);
            this.btnTaoDuLieuMau.Text = "Buoc 1: Tao bang + du lieu mau";
            this.btnTaoDuLieuMau.UseVisualStyleBackColor = true;

            // btnTaiDuLieu
            this.btnTaiDuLieu.Location = new System.Drawing.Point(310, 65);
            this.btnTaiDuLieu.Name = "btnTaiDuLieu";
            this.btnTaiDuLieu.Size = new System.Drawing.Size(280, 35);
            this.btnTaiDuLieu.Text = "Buoc 2: Tai danh sach (ADO.NET)";
            this.btnTaiDuLieu.UseVisualStyleBackColor = true;

            // dgvSinhVien
            this.dgvSinhVien.Location = new System.Drawing.Point(30, 120);
            this.dgvSinhVien.Name = "dgvSinhVien";
            this.dgvSinhVien.Size = new System.Drawing.Size(560, 210);
            this.dgvSinhVien.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSinhVien.ReadOnly = true;
            this.dgvSinhVien.AllowUserToAddRows = false;
            this.dgvSinhVien.BackgroundColor = System.Drawing.Color.LightGray;

            // lblTrangThai
            this.lblTrangThai.AutoSize = true;
            this.lblTrangThai.Location = new System.Drawing.Point(30, 345);
            this.lblTrangThai.Name = "lblTrangThai";
            this.lblTrangThai.Size = new System.Drawing.Size(200, 20);
            this.lblTrangThai.Text = "Bam nut de thuc hien.";
            this.lblTrangThai.ForeColor = System.Drawing.Color.DarkGreen;

            // Form1
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(650, 420);

            this.Controls.Add(this.lblTieuDe);
            this.Controls.Add(this.btnTaoDuLieuMau);
            this.Controls.Add(this.btnTaiDuLieu);
            this.Controls.Add(this.dgvSinhVien);
            this.Controls.Add(this.lblTrangThai);

            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Demo ADO.NET";

            ((System.ComponentModel.ISupportInitialize)(this.dgvSinhVien)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
