using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data;
using System.Data.SqlClient;
namespace BaiTapLon
{
    public partial class frmBai76 : Form
    {
        string connectionString =
    @"Data Source=.;
      Initial Catalog=QLNHANVIEN;
      Integrated Security=True;
      Encrypt=False";
        public frmBai76()
        {
            InitializeComponent();
        }

        private void frmBai76_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

            // Tạo đối tượng kết nối đến CSDL QLNHANVIEN
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    // Mở kết nối đến SQL Server
                    conn.Open();

                    // Gọi Function Inline bằng câu lệnh SELECT
                    string sql = @"
                SELECT *
                FROM dbo.fn_ThongTinNhanVien_Inline();";

                    // Tạo câu lệnh SQL
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        // Dùng SqlDataAdapter để lấy dữ liệu từ Function
                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);

                        // Tạo bảng tạm để chứa kết quả
                        DataTable dt = new DataTable();

                        // Đổ kết quả Function vào DataTable
                        adapter.Fill(dt);

                        // Hiển thị DataTable lên DataGridView
                        dgvKetQua.DataSource = dt;
                    }
                }
                catch (Exception ex)
                {
                    // Nếu xảy ra lỗi thì hiển thị thông báo
                    MessageBox.Show(
                        "Lỗi: " + ex.Message,
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            // Tạo đối tượng kết nối đến CSDL QLNHANVIEN
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    // Mở kết nối đến SQL Server
                    conn.Open();

                    // Gọi Function Multistatement bằng câu lệnh SELECT
                    string sql = @"
                SELECT *
                FROM dbo.fn_ThongTinNhanVien_Multi();";

                    // Tạo câu lệnh SQL
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        // Dùng SqlDataAdapter để lấy dữ liệu
                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);

                        // Tạo DataTable để chứa kết quả
                        DataTable dt = new DataTable();

                        // Đổ dữ liệu từ Function vào DataTable
                        adapter.Fill(dt);

                        // Đưa kết quả lên DataGridView
                        dgvKetQua.DataSource = dt;
                    }
                }
                catch (Exception ex)
                {
                    // Hiển thị lỗi nếu Function hoặc kết nối có vấn đề
                    MessageBox.Show(
                        "Lỗi: " + ex.Message,
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }
    }
}
