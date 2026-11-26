using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Windows.Forms;
namespace BaiTapLon
{
    public partial class frmBai1 : Form
    {
        private string connectionString =
       @"Data Source=.;Initial Catalog=BTL_SQLSERVER_COBAN;Integrated Security=True;Encrypt=False";
        public frmBai1()
        {
            InitializeComponent();
        }

        private void lblKetQua_Load(object sender, EventArgs e)
        {

        }

        private void btnKetNoi_Click(object sender, EventArgs e)
        {
            // SqlConnection đại diện cho kết nối giữa WinForms và SQL Server
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    // Mở kết nối
                    connection.Open();

                    // Nếu không xảy ra lỗi thì kết nối thành công
                    MessageBox.Show(
                        "Kết nối SQL Server thành công!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                }
                catch (Exception ex)
                {
                    // Hiển thị nội dung lỗi nếu không thể kết nối
                    MessageBox.Show(
                        "Kết nối thất bại!\n" + ex.Message,
                        "Lỗi",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }
            }
        }

        private void btnGiai_Click(object sender, EventArgs e)
        {
            // Khai báo hai biến chứa hệ số a và b
            decimal a;
            decimal b;

            // Kiểm tra hệ số a có phải số hợp lệ hay không
            if (!decimal.TryParse(txtA.Text, out a))
            {
                MessageBox.Show(
                    "Hệ số a phải là một số hợp lệ.",
                    "Dữ liệu không hợp lệ",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                // Đưa con trỏ về ô nhập a
                txtA.Focus();
                return;
            }

            // Kiểm tra hệ số b có phải số hợp lệ hay không
            if (!decimal.TryParse(txtB.Text, out b))
            {
                MessageBox.Show(
                    "Hệ số b phải là một số hợp lệ.",
                    "Dữ liệu không hợp lệ",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                // Đưa con trỏ về ô nhập b
                txtB.Focus();
                return;
            }

            // Tạo kết nối tới SQL Server
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                // Tạo lệnh gọi Stored Procedure
                using (SqlCommand command = new SqlCommand("sp_GiaiPTBac1", connection))
                {
                    // Cho biết tên trên là tên Stored Procedure,
                    // không phải một câu lệnh SELECT thông thường
                    command.CommandType = CommandType.StoredProcedure;

                    // Truyền hệ số a vào parameter @a của procedure
                    SqlParameter parameterA =
                        command.Parameters.Add("@a", SqlDbType.Decimal);

                    parameterA.Precision = 18;
                    parameterA.Scale = 2;
                    parameterA.Value = a;

                    // Truyền hệ số b vào parameter @b của procedure
                    SqlParameter parameterB =
                        command.Parameters.Add("@b", SqlDbType.Decimal);

                    parameterB.Precision = 18;
                    parameterB.Scale = 2;
                    parameterB.Value = b;

                    // Tạo parameter để nhận nghiệm từ procedure
                    SqlParameter parameterNghiem =
                        command.Parameters.Add("@Nghiem", SqlDbType.Decimal);

                    parameterNghiem.Precision = 18;
                    parameterNghiem.Scale = 4;
                    parameterNghiem.Direction = ParameterDirection.Output;

                    // Tạo parameter để nhận thông báo kết quả
                    SqlParameter parameterKetQua =
                        command.Parameters.Add("@KetQua", SqlDbType.NVarChar, 100);

                    parameterKetQua.Direction = ParameterDirection.Output;

                    try
                    {
                        // Mở kết nối
                        connection.Open();

                        // Thực hiện procedure
                        // ExecuteNonQuery được dùng vì procedure không trả về bảng dữ liệu
                        command.ExecuteNonQuery();

                        // Lấy thông báo từ parameter @KetQua
                        string ketQua = parameterKetQua.Value.ToString();

                        // Hiển thị kết quả lên Label
                        lblKetQua.Text = ketQua;
                    }
                    catch (Exception ex)
                    {
                        // Hiển thị lỗi nếu kết nối hoặc gọi procedure thất bại
                        MessageBox.Show(
                            "Không thể giải phương trình.\n" + ex.Message,
                            "Lỗi",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error
                        );
                    }
                }
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            // Xóa dữ liệu trong hai TextBox
            txtA.Clear();
            txtB.Clear();

            // Xóa kết quả cũ
            lblKetQua.Text = "";

            // Đưa con trỏ về ô nhập a
            txtA.Focus();
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            // Đóng Form Bài 1
            this.Close();
        }
    
    }
    
    
}
