
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using _0155Diem.model;

namespace _0155Diem
{
    public partial class Form1 : Form
    {
        private readonly string connectionString =
            "Server=localhost\\SQLEXPRESS;" +
            "Database=QuanLySinhVien;" +
            "Trusted_Connection=True;" +
            "TrustServerCertificate=True;";

        public Form1()
        {
            InitializeComponent();

            btnTaoDuLieuMau.Click += btnTaoDuLieuMau_Click;
            btnTaiDuLieu.Click += btnTaiDuLieu_Click;
        }

        private void btnTaiDuLieu_Click(object? sender, EventArgs e)
        {
            try
            {
                List<Student> danhSach = LayDanhSachSinhVien();

                dgvSinhVien.DataSource = danhSach;

                lblTrangThai.Text =
                    "Da tai " + danhSach.Count + " sinh vien tu SQL Server.";

                lblTrangThai.ForeColor = Color.DarkGreen;
            }
            catch (Exception ex)
            {
                lblTrangThai.Text = "Loi ket noi: " + ex.Message;
                lblTrangThai.ForeColor = Color.Red;
            }
        }

        private List<Student> LayDanhSachSinhVien()
        {
            List<Student> danhSach = new List<Student>();

            using (SqlConnection conn =
                new SqlConnection(connectionString))
            {
                conn.Open();

                SqlCommand cmd = new SqlCommand(
                    "SELECT Id, FullName, Grade FROM Students", conn);

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Student sv = new Student
                        {
                            Id = Convert.ToInt32(reader["Id"]),
                            FullName = reader["FullName"]?.ToString() ?? "",
                            Grade = Convert.ToDouble(reader["Grade"])
                        };

                        danhSach.Add(sv);
                    }
                }
            }

            return danhSach;
        }

        private void btnTaoDuLieuMau_Click(object? sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn =
                    new SqlConnection(connectionString))
                {
                    conn.Open();

                    string sqlTaoBang = @"
                    IF OBJECT_ID(N'dbo.Students', N'U') IS NULL
                    CREATE TABLE Students
                    (
                        Id INT IDENTITY(1,1) PRIMARY KEY,
                        FullName NVARCHAR(250),
                        Grade FLOAT
                    )";

                    new SqlCommand(sqlTaoBang, conn).ExecuteNonQuery();

                    string sqlXoaDuLieuCu = "DELETE FROM Students";

                    new SqlCommand(sqlXoaDuLieuCu, conn).ExecuteNonQuery();

                    string sqlThemDuLieu = @"
                    INSERT INTO Students (FullName, Grade) VALUES
                    (N'Nguyễn Văn An', 8.5),
                    (N'Trần Thị Bình', 6.0),
                    (N'Lê Văn Chi', 9.0),
                    (N'Phạm Thị Dung', 4.5)";

                    new SqlCommand(sqlThemDuLieu, conn).ExecuteNonQuery();
                }

                lblTrangThai.Text =
                    "Da tao bang va them du lieu mau thanh cong!";

                lblTrangThai.ForeColor = Color.DarkGreen;
            }
            catch (Exception ex)
            {
                lblTrangThai.Text = "Loi: " + ex.Message;
                lblTrangThai.ForeColor = Color.Red;
            }
        }
    }
}
