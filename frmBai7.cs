using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BaiTapLon
{
    public partial class frmBai7 : Form
    {
        string connectionString =
            @"Data Source=.;
              Initial Catalog=QLNHANVIEN;
              Integrated Security=True;
              Encrypt=False";
        public frmBai7()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
                // Kiểm tra người dùng đã nhập mã phòng chưa
                if (string.IsNullOrWhiteSpace(txtMaPB.Text))
                {
                    MessageBox.Show("Vui lòng nhập mã phòng!");
                    return;
                }

                using (SqlConnection conn =
                    new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Gọi Function fn_LuongTrungBinhPhong
                    string sql = @"
                        SELECT dbo.fn_LuongTrungBinhPhong(@MaPB)";

                    using (SqlCommand cmd =
                        new SqlCommand(sql, conn))
                    {
                        // Truyền mã phòng vào Function
                        cmd.Parameters.AddWithValue(
                            "@MaPB",
                            txtMaPB.Text.Trim());

                        // ExecuteScalar lấy một giá trị duy nhất
                        object result = cmd.ExecuteScalar();

                        // Hiển thị kết quả
    lblKetQua.Text =
                            "Lương trung bình: " +
                            result.ToString();
                    }
                }
        }

        private void frmBai7_Load(object sender, EventArgs e)
        {

        }

        private void btnKiemTra_Click(object sender, EventArgs e)
        {
            // Tạo đối tượng kết nối SQL Server
            using (SqlConnection conn =
                new SqlConnection(connectionString))
            {
                try
                {
                    // Mở kết nối
                    conn.Open();

                    // Thông báo kết nối thành công
                    MessageBox.Show(
                        "Kết nối CSDL QLNHANVIEN thành công!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    // Nếu kết nối lỗi thì hiển thị lỗi
                    MessageBox.Show(
                        "Kết nối thất bại!\n" + ex.Message,
                        "Lỗi",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }

        private void btnBai73_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn =
              new SqlConnection(connectionString))
            {
                conn.Open();

                string sql = @"
                    SELECT dbo.fn_LuongTrungBinhTatCaPhong()";

                using (SqlCommand cmd =
                    new SqlCommand(sql, conn))
                {
                    object result = cmd.ExecuteScalar();

                    lblKetQua.Text =
                        "Lương trung bình tất cả phòng: " +
                        result.ToString();
                }
            }
        }

        private void btnBai72_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaNV.Text) ||
                string.IsNullOrWhiteSpace(txtMaDA.Text))
            {
                MessageBox.Show(
                    "Vui lòng nhập Mã nhân viên và Mã dự án!");
                return;
            }

            using (SqlConnection conn =
                new SqlConnection(connectionString))
            {
                conn.Open();

                string sql = @"
                    SELECT dbo.fn_TongLuongNhanVienDuAn(
                        @MaNV,
                        @MaDA
                    )";

                using (SqlCommand cmd =
                    new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue(
                        "@MaNV",
                        txtMaNV.Text.Trim());

                    cmd.Parameters.AddWithValue(
                        "@MaDA",
                        txtMaDA.Text.Trim());

                    object result = cmd.ExecuteScalar();

                    lblKetQua.Text =
                        "Tổng lương: " +
                        result.ToString();
                }
            }
        }

        private void btnBai74_Click(object sender, EventArgs e)
        {
            // Kiểm tra Time_Total có phải số không
            if (!int.TryParse(
                    txtTimeTotal.Text.Trim(),
                    out int timeTotal))
            {
                MessageBox.Show(
                    "Thời gian phải là số nguyên!");
                return;
            }

            using (SqlConnection conn =
                new SqlConnection(connectionString))
            {
                conn.Open();

                string sql = @"
                    SELECT dbo.fn_TinhTienThuong(
                        @TimeTotal
                    )";

                using (SqlCommand cmd =
                    new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue(
                        "@TimeTotal",
                        timeTotal);

                    object result = cmd.ExecuteScalar();

                    lblKetQua.Text =
                        "Tiền thưởng: " +
                        result.ToString() +
                        " USD";
                }
            }
        }

        private void btnBai75_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaPB.Text))
            {
                MessageBox.Show("Vui lòng nhập mã phòng!");
                return;
            }

            using (SqlConnection conn =
                new SqlConnection(connectionString))
            {
                conn.Open();

                string sql = @"
                    SELECT dbo.fn_TongSoDuAnPhong(@MaPB)";

                using (SqlCommand cmd =
                    new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue(
                        "@MaPB",
                        txtMaPB.Text.Trim());

                    object result = cmd.ExecuteScalar();

                    lblKetQua.Text =
                        "Số dự án của phòng: " +
                        result.ToString();
                }
            }
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            txtMaPB.Clear();
            txtMaNV.Clear();
            txtMaDA.Clear();
            txtTimeTotal.Clear();

            txtMaPB.Focus();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            frmBai76 formBai76 = new frmBai76();

            // Mở Form Bài 2 dưới dạng cửa sổ con
            formBai76.ShowDialog();
        }
    }
}
