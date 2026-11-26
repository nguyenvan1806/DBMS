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
    public partial class frmBai4 : Form
    {
        string connectionString =
         @"Data Source=.;Initial Catalog=BAITAPCUOIKY;Integrated Security=True;Encrypt=False";
        public frmBai4()
        {
            InitializeComponent();
            dtpNgaySinh.Value = DateTime.Today;
        }

        private void frmBai4_Load(object sender, EventArgs e)
        {

        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnTinhTuoi_Click(object sender, EventArgs e)
        {
            try
            {
                // Lấy ngày sinh từ DateTimePicker
                DateTime ngaySinh = dtpNgaySinh.Value.Date;

                // Không cho chọn ngày sinh trong tương lai
                if (ngaySinh > DateTime.Today)
                {
                    MessageBox.Show("Ngày sinh không được lớn hơn ngày hiện tại!");
                    return;
                }

                // Kết nối SQL Server
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Gọi Function fn_TinhTuoi trong SQL Server
                    using (SqlCommand cmd = new SqlCommand(
                        "SELECT dbo.fn_TinhTuoi(@NgaySinh)", conn))
                    {
                        // Truyền ngày sinh vào Function
                        cmd.Parameters.AddWithValue("@NgaySinh", ngaySinh);

                        // Lấy toàn bộ chuỗi Function trả về
                        object result = cmd.ExecuteScalar();

                        // Hiển thị trực tiếp lên Label trên WinForms
                        lblKetQua.Text = result.ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Có lỗi xảy ra:\n" + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
        

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            // Đưa ngày sinh về ngày hiện tại
            dtpNgaySinh.Value = DateTime.Today;

            // Xóa kết quả
            lblKetQua.Text = "";

            // Đưa con trỏ về DateTimePicker
            dtpNgaySinh.Focus();
        }

        private void btnKiemTra_Click(object sender, EventArgs e)
        {
            try
            {
                // Tạo kết nối đến SQL Server
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    // Mở kết nối
                    conn.Open();

                    // Thông báo nếu kết nối thành công
                    MessageBox.Show(
                        "Kết nối cơ sở dữ liệu thành công!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                // Thông báo nếu kết nối thất bại
                MessageBox.Show(
                    "Kết nối cơ sở dữ liệu thất bại!\n\n" + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        
    }

        private void lblKetQua_Click(object sender, EventArgs e)
        {

        }
    }
}
