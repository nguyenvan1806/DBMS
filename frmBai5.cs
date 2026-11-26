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
using System.Data;
using System.Data.SqlClient;
namespace BaiTapLon
{
    public partial class frmBai5 : Form
    {
        string connectionString =
@"Data Source=.;Initial Catalog=BAITAPCUOIKY;Integrated Security=True;Encrypt=False";

        public frmBai5()
        {
            InitializeComponent();
        }
        private void GoiStoredProcedure(
           string tenProcedure,
           string tenThamSo = "",
           object giaTri = null)
        {
            try
            {
                // Tạo kết nối SQL Server
                using (SqlConnection conn =
                    new SqlConnection(connectionString))
                {
                    // Mở kết nối
                    conn.Open();

                    // Tạo câu lệnh gọi Stored Procedure
                    using (SqlCommand cmd =
                        new SqlCommand(tenProcedure, conn))
                    {
                        // Xác định đây là Stored Procedure
                        cmd.CommandType =
                            CommandType.StoredProcedure;

                        // Nếu Procedure có tham số
                        if (tenThamSo != "")
                        {
                            // Thêm tham số vào câu lệnh
                            cmd.Parameters.AddWithValue(
                                tenThamSo,
                                giaTri);
                        }

                        // Tạo DataAdapter để lấy dữ liệu
                        SqlDataAdapter adapter =
                            new SqlDataAdapter(cmd);

                        // Tạo DataTable để chứa kết quả
                        DataTable table =
                            new DataTable();

                        // Đổ dữ liệu vào DataTable
                        adapter.Fill(table);

                        // Hiển thị dữ liệu lên DataGridView
                        dgvKetQua.DataSource = table;
                    }
                }
            }
            catch (Exception ex)
            {
                // Hiển thị lỗi
                MessageBox.Show(
                    "Có lỗi xảy ra:\n" + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }


        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnDocGia_Click(object sender, EventArgs e)
        { // Kiểm tra mã độc giả có được nhập hay chưa
            if (txtMaDocGia.Text == "")
            {
                MessageBox.Show("Vui lòng nhập mã độc giả!");
                return;
            }

            // Kiểm tra mã độc giả có phải số hay không
            if (!int.TryParse(txtMaDocGia.Text, out int maDocGia))
            {
                MessageBox.Show("Mã độc giả phải là số!");
                return;
            }

            try
            {
                // Tạo kết nối đến SQL Server
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    // Mở kết nối
                    conn.Open();

                    // Gọi Stored Procedure
                    using (SqlCommand cmd = new SqlCommand("sp_ThongtinDocGia", conn))
                    {
                        // Cho biết đây là Stored Procedure
                        cmd.CommandType = CommandType.StoredProcedure;

                        // Truyền mã độc giả vào procedure
                        cmd.Parameters.AddWithValue("@MaDocGia", maDocGia);

                        // Dùng DataAdapter để lấy dữ liệu
                        SqlDataAdapter da = new SqlDataAdapter(cmd);

                        // Tạo bảng dữ liệu
                        DataTable dt = new DataTable();

                        // Đổ dữ liệu vào DataTable
                        da.Fill(dt);

                        // Hiển thị dữ liệu lên DataGridView
                        dgvKetQua.DataSource = dt;

                        // Nếu không có dữ liệu
                        if (dt.Rows.Count == 0)
                        {
                            MessageBox.Show("Không tìm thấy độc giả!");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void btnDauSach_Click(object sender, EventArgs e)
        {
            // Lấy ISBN
            string isbn = txtISBN.Text.Trim();

            // Kiểm tra ISBN
            if (isbn == "")
            {
                // Thông báo
                MessageBox.Show(
                    "Vui lòng nhập ISBN!");

                return;
            }

            // Gọi Stored Procedure
            GoiStoredProcedure(
                "sp_ThongtinDausach",
                "@ISBN",
                isbn);
        }


        // =========================
        // NGƯỜI LỚN ĐANG MƯỢN
        // =========================
        private void btnNguoiLonDangMuon_Click(
            object sender,
            EventArgs e)
        {
            // Gọi Stored Procedure
            GoiStoredProcedure(
                "sp_ThongtinNguoilonDangmuon");
        }

        private void btnNguoiLonQuaHan_Click(object sender, EventArgs e)
        {
            // Gọi Stored Procedure
            GoiStoredProcedure(
                "sp_ThongtinNguoilonQuahan");
        }

        private void btnDocGiaCoTreEm_Click(object sender, EventArgs e)
        {
            // Gọi Stored Procedure
            GoiStoredProcedure(
                "sp_DocGiaCoTreEmMuon");

        }

        private void btnKiemTra_Click(object sender, EventArgs e)
        {
            try
            {
                // Tạo kết nối
                using (SqlConnection conn =
                    new SqlConnection(connectionString))
                {
                    // Mở kết nối
                    conn.Open();

                    // Thông báo thành công
                    MessageBox.Show(
                        "Kết nối cơ sở dữ liệu thành công!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                // Thông báo lỗi
                MessageBox.Show(
                    "Kết nối thất bại!\n\n"
                    + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            // Xóa mã độc giả
            txtMaDocGia.Clear();

            // Xóa ISBN
            txtISBN.Clear();

            // Xóa dữ liệu trên bảng
            dgvKetQua.DataSource = null;

            // Đưa con trỏ về ô mã độc giả
            txtMaDocGia.Focus();
        }

        private void frmBai5_Load(object sender, EventArgs e)
        {

        }

        private void btnNguoiLonDangMuon_Click_1(object sender, EventArgs e)
        {
            GoiStoredProcedure(
              "sp_ThongtinNguoilonDangmuon");   
        }
    }
}
