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
    public partial class frmBai9 : Form
    {
        string connectionString =
            @"Data Source=.;
              Initial Catalog=QLGARA;
              Integrated Security=True;
              Encrypt=False";
        public frmBai9()
        {
            InitializeComponent();
        }
        private void LoadData(string sql)
        {
            using (SqlConnection conn =
                new SqlConnection(connectionString))
            {
                conn.Open();

                // Tạo DataAdapter để thực hiện câu SELECT
                using (SqlDataAdapter adapter =
                    new SqlDataAdapter(sql, conn))
                {
                    // Tạo bảng tạm trong C#
                    DataTable table = new DataTable();

                    // Lấy dữ liệu từ SQL Server
                    adapter.Fill(table);

                    // Hiển thị dữ liệu lên DataGridView
                    dgvKetQua.DataSource = table;
                }
            }
        }
        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();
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
                        "Kết nối CSDL QLGARA thành công!",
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

        private void btnBai91_Click(object sender, EventArgs e)
        {
            string sql = @"
                SELECT *
                FROM dbo.fn_ThoKhongThamGiaHopDong()";

            LoadData(sql);
        }

        private void btnBai92_Click(object sender, EventArgs e)
        {
            string sql = @"
                SELECT *
                FROM dbo.fn_HopDongDaThanhLyChuaThanhToanDu()";

            LoadData(sql);
        }

        private void btnBai93_Click(object sender, EventArgs e)
        {
            string sql = @"
                SELECT *
                FROM dbo.fn_HopDongCanHoanTatTruoc31122002()";

            LoadData(sql);
        }

        private void btnBai94_Click(object sender, EventArgs e)
        {
            string sql = @"
                SELECT TOP 1
                    T.MaTho,
                    T.TenTho,
                    COUNT(*) AS SoLuongCongViec
                FROM THO AS T
                INNER JOIN CHITIET_HD AS CT
                    ON T.MaTho = CT.MaTho
                GROUP BY
                    T.MaTho,
                    T.TenTho
                ORDER BY
                    COUNT(*) DESC;";

            // Hiển thị kết quả lên DataGridView
            LoadData(sql);
        }

        private void btnBai95_Click(object sender, EventArgs e)
        {
            string sql = @"
                SELECT TOP 1
                    T.MaTho,
                    T.TenTho,
                    SUM(CT.TriGiaCV) AS TongTriGiaCongViec
                FROM THO AS T
                INNER JOIN CHITIET_HD AS CT
                    ON T.MaTho = CT.MaTho
                GROUP BY
                    T.MaTho,
                    T.TenTho
                ORDER BY
                    SUM(CT.TriGiaCV) DESC;";

            // Hiển thị kết quả
            LoadData(sql);
        }

        private void frmBai9_Load(object sender, EventArgs e)
        {

        }
    }
}
