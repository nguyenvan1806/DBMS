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
    public partial class frmBai3 : Form
    {
        string connectionString =
 @"Data Source=.;Initial Catalog=BAITAPCUOIKY;Integrated Security=True;Encrypt=False";

        public frmBai3()
        {
            InitializeComponent();
        }

        private void frmBai3cs_Load(object sender, EventArgs e)
        {

        }

        private void btnTraCuu_Click(object sender, EventArgs e)
        {
            // Lấy ISBN người dùng nhập vào ô txtISBN
            string isbn = txtISBN.Text.Trim();

            // Kiểm tra người dùng có nhập ISBN hay chưa
            if (isbn == "")
            {
                // Nếu chưa nhập thì thông báo
                MessageBox.Show(
                    "Vui lòng nhập ISBN!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                // Dừng hàm
                return;
            }

            try
            {
                // Tạo kết nối đến SQL Server
                using (SqlConnection conn =
                    new SqlConnection(connectionString))
                {
                    // Mở kết nối
                    conn.Open();

                    // Tạo lệnh gọi Stored Procedure
                    using (SqlCommand cmd =
                        new SqlCommand("sp_ThongtinDausach", conn))
                    {
                        // Cho biết cmd đang gọi Stored Procedure
                        cmd.CommandType = CommandType.StoredProcedure;

                        // Truyền ISBN vào tham số @ISBN của Stored Procedure
                        cmd.Parameters.AddWithValue("@ISBN", isbn);

                        // Thực thi Stored Procedure
                        // và lấy dữ liệu trả về
                        using (SqlDataReader reader =
                            cmd.ExecuteReader())
                        {
                            // Kiểm tra có dữ liệu trả về hay không
                            if (reader.Read())
                            {
                                // Hiển thị ISBN
                                lblISBN_KQ.Text =
                                    reader["ISBN"].ToString();

                                // Hiển thị tên tựa sách
                                lblTuaSach.Text =
                                    reader["Tựa sách"].ToString();

                                // Hiển thị tác giả
                                lblTacGia.Text =
                                    reader["Tác giả"].ToString();

                                // Hiển thị ngôn ngữ
                                lblNgonNgu.Text =
                                    reader["Ngôn ngữ"].ToString();

                                // Hiển thị loại bìa
                                lblBia.Text =
                                    reader["Loại bìa"].ToString();

                                // Hiển thị số cuốn chưa được mượn
                                // Hiển thị mã tựa sách
                                lblMaTuaSach.Text =
                                    reader["Mã tựa sách"].ToString();

                                // Hiển thị trạng thái
                                lblTrangThai.Text =
                                
                                    reader["Trạng thái"].ToString();

                                // Hiển thị tóm tắt
                                lblTomTat.Text =
                                
                                    reader["Tóm tắt"].ToString();
                                lblSoLuong.Text =
                                    reader["Số lượng chưa mượn"].ToString();

                            }
                            else
                            {
                                // Không tìm thấy ISBN
                                MessageBox.Show(
                                    "Không tìm thấy đầu sách với ISBN: " + isbn,
                                    "Thông báo",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Information);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Nếu có lỗi thì hiển thị nội dung lỗi
                MessageBox.Show(
                    "Có lỗi xảy ra:\n" + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        } 

        private void btnKiemTra_Click(object sender, EventArgs e)
        {
            try
            {
                // Tạo kết nối đến SQL Server
                using (SqlConnection conn =
                    new SqlConnection(connectionString))
                {
                    // Mở kết nối
                    conn.Open();

                    // Thông báo kết nối thành công
                    MessageBox.Show(
                        "Kết nối cơ sở dữ liệu thành công!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                // Thông báo lỗi kết nối
                MessageBox.Show(
                    "Kết nối cơ sở dữ liệu thất bại!\n\n"
                    + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            // Xóa ISBN
            txtISBN.Clear();

            // Xóa kết quả ISBN
            lblISBN_KQ.Text = "";

            // Xóa ngôn ngữ
            lblNgonNgu.Text = "";

            // Xóa bìa
            lblBia.Text = "";

            // Xóa trạng thái
            lblTrangThai.Text = "";

            // Xóa mã tựa sách
            lblMaTuaSach.Text = "";

            // Xóa tựa sách
            lblTuaSach.Text = "";

            // Xóa tác giả
            lblTacGia.Text = "";

            // Xóa tóm tắt
            lblTomTat.Text = "";

            // Xóa số lượng
            lblSoLuong.Text = "";

            // Đưa con trỏ về ô ISBN
            txtISBN.Focus();
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
    
}
