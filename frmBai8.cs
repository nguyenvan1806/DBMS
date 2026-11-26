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
    public partial class frmBai8 : Form
    {
        string connectionString =
            @"Data Source=.;
              Initial Catalog=QLNHANVIEN;
              Integrated Security=True;
              Encrypt=False";
        public frmBai8()
        {
            InitializeComponent();
        }
        private void LoadData(string sql)
        {
            using (SqlConnection conn =
                new SqlConnection(connectionString))
            {
                conn.Open();

                // SqlDataAdapter dùng để lấy nhiều dòng dữ liệu
                using (SqlDataAdapter adapter =
                    new SqlDataAdapter(sql, conn))
                {
                    // DataTable lưu dữ liệu lấy từ SQL Server
                    DataTable table = new DataTable();

                    // Thực hiện SELECT và đổ dữ liệu vào DataTable
                    adapter.Fill(table);

                    // Đưa DataTable lên DataGridView
                    dgvKetQua.DataSource = table;
                }
            }
        }

        private void frmBai8_Load(object sender, EventArgs e)
        {

        }

        private void btnKiemTra_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn =
                new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();

                    MessageBox.Show(
                        "Kết nối CSDL QLNHANVIEN thành công!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Kết nối thất bại!\n" + ex.Message,
                        "Lỗi",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }

        private void btnBai81_Click(object sender, EventArgs e)
        {
            string sql = @"
                SELECT *
                FROM dbo.fn_DuAnNhieuHon2NhanVien()";

            LoadData(sql);
        }

        private void btnBai82_Click(object sender, EventArgs e)
        {
            string sql = @"
                SELECT *
                FROM dbo.fn_PhongNhieuHon2NhanVien()";

            LoadData(sql);

        }

        private void btnBai83_Click(object sender, EventArgs e)
        {
            string sql = @"
                SELECT *
                FROM dbo.fn_PhongLuongTBTren30000()";

            LoadData(sql);
        }

        private void btnBai84_Click(object sender, EventArgs e)
        {
            string sql = @"
                SELECT *
                FROM dbo.fn_PhongLuongTBTren30000_Nam()";

            LoadData(sql);
        }

        private void btnBai85_Click(object sender, EventArgs e)
        {
            string sql = @"
                SELECT *
                FROM dbo.fn_DuAn_SoNhanVienPhong5()";

            LoadData(sql);
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
