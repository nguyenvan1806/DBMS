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
    public partial class frmBai2 : Form
    {
        string connectionString =
          @"Data Source=.;Initial Catalog=BTL_SQLSERVER_COBAN;Integrated Security=True;Encrypt=False";

        public frmBai2()
        {
            InitializeComponent();
        }

        private void frmBai2_Load(object sender, EventArgs e)
        {

        }

        private void btnGiai_Click(object sender, EventArgs e)
        {
            if (!decimal.TryParse(txtA.Text, out decimal a))
            {
                // Thông báo nếu a không hợp lệ
                MessageBox.Show("Vui lòng nhập a hợp lệ!");

                // Dừng chương trình
                return;
            }
            // Kiểm tra b có phải số hay không
            if (!decimal.TryParse(txtB.Text, out decimal b))
            {
                // Thông báo nếu b không hợp lệ
                MessageBox.Show("Vui lòng nhập b hợp lệ!");

                // Dừng chương trình
                return;
            }

            // Kiểm tra c có phải số hay không
            if (!decimal.TryParse(txtC.Text, out decimal c))
            {
                // Thông báo nếu c không hợp lệ
                MessageBox.Show("Vui lòng nhập c hợp lệ!");

                // Dừng chương trình
                return;
            }

            try
            {
                // Tạo kết nối đến SQL Server
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    // Mở kết nối
                    conn.Open();

                    // Tạo câu lệnh gọi Function trong SQL Server
                    string sql = "SELECT dbo.fn_GiaiPTBac2(@a, @b, @c)";

                    // Tạo đối tượng thực thi SQL
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        // Truyền giá trị a vào tham số @a
                        cmd.Parameters.AddWithValue("@a", a);

                        // Truyền giá trị b vào tham số @b
                        cmd.Parameters.AddWithValue("@b", b);

                        // Truyền giá trị c vào tham số @c
                        cmd.Parameters.AddWithValue("@c", c);

                        // Thực hiện câu lệnh và lấy kết quả trả về
                        object result = cmd.ExecuteScalar();

                        // Hiển thị kết quả lên Label
                        lblKetQua.Text = result.ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                // Hiển thị lỗi nếu xảy ra
                MessageBox.Show(
                    "Có lỗi xảy ra:\n" + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            // Xóa giá trị a
            txtA.Clear();

            // Xóa giá trị b
            txtB.Clear();

            // Xóa giá trị c
            txtC.Clear();

            // Xóa kết quả
            lblKetQua.Text = "";

            // Đưa con trỏ về ô a
            txtA.Focus();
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

                    // Nếu mở được kết nối thì thông báo thành công
                    MessageBox.Show(
                        "Kết nối cơ sở dữ liệu thành công!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                // Nếu kết nối thất bại thì thông báo lỗi
                MessageBox.Show(
                    "Kết nối cơ sở dữ liệu thất bại!\n\n" + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
    }
