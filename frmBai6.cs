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
    public partial class frmBai6 : Form
    {
        string connectionString =
    @"Server=.;Database=BAITAPCUOIKY;Trusted_Connection=True;TrustServerCertificate=True;";
        public frmBai6()
        {
            InitializeComponent();
            dtpNgayMuon.Value = DateTime.Today;

            // Ngày hết hạn mặc định sau 14 ngày
            dtpNgayHetHan.Value = DateTime.Today.AddDays(14);

        }
      
        // Example of a renamed manual initialization method (if you previously had a conflicting one).
        // Rename your custom init method instead of creating another InitializeComponent to avoid ambiguity.
        private void InitializeExtraComponents()
        {
            // custom initialization code (if any)
        }

        private void frmBai6_Load(object sender, EventArgs e)
        {
            LoadCuonSach();
        }

        private void btnMuon_Click(object sender, EventArgs e)
        {
            // Kiểm tra ISBN
            if (string.IsNullOrWhiteSpace(txtISBN.Text))
            {
                MessageBox.Show("Vui lòng nhập ISBN!");
                txtISBN.Focus();
                return;
            }

            // Kiểm tra mã cuốn sách
            if (!int.TryParse(txtMaCuonSach.Text, out int maCuonSach))
            {
                MessageBox.Show("Mã cuốn sách phải là số!");
                txtMaCuonSach.Focus();
                return;
            }

            // Kiểm tra mã độc giả
            if (!int.TryParse(txtMaDocGia.Text, out int maDocGia))
            {
                MessageBox.Show("Mã độc giả phải là số!");
                txtMaDocGia.Focus();
                return;
            }

            try
            {
                using (SqlConnection conn =
                    new SqlConnection(connectionString))
                {
                    conn.Open();

                    // -------------------------------------------------
                    // Bước 1: Kiểm tra cuốn sách có tồn tại không
                    // -------------------------------------------------
                    string sqlCheck = @"
                        SELECT tinhtrang
                        FROM Cuonsach
                        WHERE isbn = @isbn
                        AND ma_cuonsach = @ma_cuonsach";

                    SqlCommand cmdCheck =
                        new SqlCommand(sqlCheck, conn);

                    cmdCheck.Parameters.AddWithValue(
                        "@isbn",
                        txtISBN.Text.Trim());

                    cmdCheck.Parameters.AddWithValue(
                        "@ma_cuonsach",
                        maCuonSach);

                    object result = cmdCheck.ExecuteScalar();

                    // Không tìm thấy cuốn sách
                    if (result == null)
                    {
                        MessageBox.Show(
                            "Không tìm thấy cuốn sách này!");

                        return;
                    }

                    // Lấy tình trạng hiện tại
                    string tinhTrang = result.ToString();

                    // -------------------------------------------------
                    // Bước 2: Kiểm tra sách đang có sẵn hay không
                    // -------------------------------------------------
                    if (tinhTrang.ToLower() != "yes")
                    {
                        MessageBox.Show(
                            "Cuốn sách này hiện không có sẵn để mượn!");

                        return;
                    }

                    // -------------------------------------------------
                    // Bước 3: Thêm phiếu mượn
                    // -------------------------------------------------
                    string sqlMuon = @"
                        INSERT INTO Muon
                        (
                            isbn,
                            ma_cuonsach,
                            ma_DocGia,
                            ngay_muon,
                            ngay_hethan
                        )
                        VALUES
                        (
                            @isbn,
                            @ma_cuonsach,
                            @ma_DocGia,
                            GETDATE(),
                            DATEADD(DAY, 14, GETDATE())
                        )";

                    SqlCommand cmdMuon =
                        new SqlCommand(sqlMuon, conn);

                    cmdMuon.Parameters.AddWithValue(
                        "@isbn",
                        txtISBN.Text.Trim());

                    cmdMuon.Parameters.AddWithValue(
                        "@ma_cuonsach",
                        maCuonSach);

                    cmdMuon.Parameters.AddWithValue(
                        "@ma_DocGia",
                        maDocGia);

                    cmdMuon.ExecuteNonQuery();

                    // -------------------------------------------------
                    // Bước 4: Đổi tình trạng sách thành đang mượn
                    // -------------------------------------------------
                    string sqlUpdate = @"
                        UPDATE Cuonsach
                        SET tinhtrang = 'no'
                        WHERE isbn = @isbn
                        AND ma_cuonsach = @ma_cuonsach";

                    SqlCommand cmdUpdate =
                        new SqlCommand(sqlUpdate, conn);

                    cmdUpdate.Parameters.AddWithValue(
                        "@isbn",
                        txtISBN.Text.Trim());

                    cmdUpdate.Parameters.AddWithValue(
                        "@ma_cuonsach",
                        maCuonSach);

                    cmdUpdate.ExecuteNonQuery();

                    MessageBox.Show(
                        "Mượn sách thành công!\n\n" +
                        "Thời hạn mượn: 14 ngày.");

                    // Cập nhật lại DataGridView
                    LoadCuonSach();

                    // Xóa ô nhập
                    //ClearInput();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi: " + ex.Message);
            }
        }
        private void LoadCuonSach()
        {
            // Tạo kết nối đến SQL Server
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                // Mở kết nối
                conn.Open();

                // Câu lệnh lấy thông tin cuốn sách
                string sql = @"
            SELECT TOP 1
                isbn,
                ma_cuonsach
            FROM Cuonsach
            ORDER BY isbn, ma_cuonsach";

                // Tạo đối tượng thực thi câu SQL
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    // Thực thi câu SQL và lấy dữ liệu
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        // Kiểm tra có dữ liệu hay không
                        if (reader.Read())
                        {
                            // Lấy ISBN và đưa vào TextBox ISBN
                            txtISBN.Text = reader["isbn"].ToString();

                            // Lấy mã cuốn sách và đưa vào TextBox mã cuốn sách
                            txtMaCuonSach.Text = reader["ma_cuonsach"].ToString();
                        }
                    }
                }
            }
        }
        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            txtISBN.Clear();
            txtMaCuonSach.Clear();
            txtMaDocGia.Clear();

            LoadCuonSach();
        }

        private void btnCapNhatCuon_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn =
                    new SqlConnection(connectionString))
                {
                    conn.Open();

                    string sql = @"
                        UPDATE Cuonsach
                        SET tinhtrang = @tinhtrang
                        WHERE isbn = @isbn
                        AND ma_cuonsach = @ma_cuonsach";

                    SqlCommand cmd =
                        new SqlCommand(sql, conn);

                    cmd.Parameters.AddWithValue(
                        "@isbn",
                        txtISBN.Text
                    );

                    cmd.Parameters.AddWithValue(
                        "@ma_cuonsach",
                        int.Parse(txtMaCuonSach.Text)
                    );

                    cmd.Parameters.AddWithValue(
                        "@tinhtrang",
                        "yes"
                    );

                    cmd.ExecuteNonQuery();

                    MessageBox.Show(
                        "Đã cập nhật tình trạng cuốn sách!"
                    );

                    LoadCuonSach();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi: " + ex.Message
                );
            }
        
    }

        private void frmBai6_Load_1(object sender, EventArgs e)
        {

        }

        private void btnLamMoi_Click_1(object sender, EventArgs e)
        {

        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnThemTuaSach_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn =
                    new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Thêm một tựa sách test rồi ROLLBACK
                    string sql = @"
                        BEGIN TRAN;

                        INSERT INTO Tuasach
                        (
                            ma_tuasach,
                            tuasach,
                            tacgia,
                            tomtat
                        )
                        VALUES
                        (
                            9999,
                            N'Tựa sách kiểm tra Trigger',
                            N'Tác giả kiểm tra',
                            N'Dữ liệu test'
                        );

                        ROLLBACK;";

                    using (SqlCommand cmd =
                        new SqlCommand(sql, conn))
                    {
                        cmd.ExecuteNonQuery();
                    }
                }

                // PRINT của SQL Server không hiện trực tiếp trong MessageBox
                // nên thông báo trên WinForms để người dùng biết đã test
                MessageBox.Show(
                    "Đã thực hiện test tg_InfThongBao.\n\n"
                    + "Trigger sẽ PRINT:\n"
                    + "Đã thêm mới tựa sách\n\n"
                    + "Dữ liệu đã được ROLLBACK.",
                    "Kết quả",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi:\n" + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnKetNoi_Click(object sender, EventArgs e)
        {
            try
            {
                // Tạo kết nối đến SQL Server
                using (SqlConnection conn =
                    new SqlConnection(connectionString))
                {
                    // Mở kết nối
                    conn.Open();

                    // Nếu mở được thì thông báo thành công
                    MessageBox.Show(
                        "Kết nối CSDL thành công!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                // Nếu có lỗi thì hiển thị lỗi
                MessageBox.Show(
                    "Kết nối thất bại!\n\n" + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnMuon_Click_1(object sender, EventArgs e)
        {
            try
            {
                // Kiểm tra mã độc giả có được nhập hay chưa
                if (txtMaDocGia.Text.Trim() == "")
                {
                    MessageBox.Show("Vui lòng nhập mã độc giả!");
                    return;
                }

                // Tạo kết nối
                using (SqlConnection conn =
                    new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Tạo câu lệnh INSERT vào bảng Muon
                    string sql = @"
                        BEGIN TRAN;

                        INSERT INTO Muon
                        (
                            isbn,
                            ma_cuonsach,
                            ma_DocGia,
                            ngay_muon,
                            ngay_hethan
                        )
                        VALUES
                        (
                            @isbn,
                            @ma_cuonsach,
                            @ma_DocGia,
                            @ngay_muon,
                            @ngay_hethan
                        );

                        -- Kiểm tra kết quả sau khi trigger chạy
                        SELECT
                            cs.isbn,
                            cs.ma_cuonsach,
                            cs.tinhtrang
                        FROM Cuonsach cs
                        WHERE cs.isbn = @isbn
                          AND cs.ma_cuonsach = @ma_cuonsach;

                        ROLLBACK;";

                    using (SqlCommand cmd =
                        new SqlCommand(sql, conn))
                    {
                        // Truyền ISBN vào SQL
                        cmd.Parameters.AddWithValue(
                            "@isbn",
                            txtISBN.Text);

                        // Truyền mã cuốn sách
                        cmd.Parameters.AddWithValue(
                            "@ma_cuonsach",
                            txtMaCuonSach.Text);

                        // Truyền mã độc giả
                        cmd.Parameters.AddWithValue(
                            "@ma_DocGia",
                            int.Parse(txtMaDocGia.Text));

                        // Truyền ngày mượn
                        cmd.Parameters.AddWithValue(
                            "@ngay_muon",
                            dtpNgayMuon.Value);

                        // Truyền ngày hết hạn
                        cmd.Parameters.AddWithValue(
                            "@ngay_hethan",
                            dtpNgayHetHan.Value);

                        // Chạy SQL và nhận kết quả SELECT
                        SqlDataAdapter adapter =
                            new SqlDataAdapter(cmd);

                        DataTable table =
                            new DataTable();

                        adapter.Fill(table);

                        // Hiển thị kết quả lên DataGridView
                        dgvKetQua.DataSource = table;
                    }
                }

                MessageBox.Show(
                    "Đã test tg_insMuon.\n"
                    + "Nếu tinhtrang = no thì trigger hoạt động đúng.\n"
                    + "Dữ liệu đã được ROLLBACK.",
                    "Kết quả",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi:\n" + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnTra_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn =
                    new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Xóa một lượt mượn trong giao dịch
                    string sql = @"
                        BEGIN TRAN;

                        DELETE FROM Muon
                        WHERE isbn = @isbn
                          AND ma_cuonsach = @ma_cuonsach
                          AND ma_DocGia = @ma_DocGia;

                        -- Kiểm tra tình trạng cuốn sách
                        SELECT
                            isbn,
                            ma_cuonsach,
                            tinhtrang
                        FROM Cuonsach
                        WHERE isbn = @isbn
                          AND ma_cuonsach = @ma_cuonsach;

                        ROLLBACK;";

                    using (SqlCommand cmd =
                        new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue(
                            "@isbn",
                            txtISBN.Text);

                        cmd.Parameters.AddWithValue(
                            "@ma_cuonsach",
                            txtMaCuonSach.Text);

                        cmd.Parameters.AddWithValue(
                            "@ma_DocGia",
                            int.Parse(txtMaDocGia.Text));

                        // Đưa kết quả SELECT vào DataTable
                        SqlDataAdapter adapter =
                            new SqlDataAdapter(cmd);

                        DataTable table =
                            new DataTable();

                        adapter.Fill(table);

                        dgvKetQua.DataSource = table;
                    }
                }

                MessageBox.Show(
                    "Đã test tg_delMuon.\n"
                    + "Nếu tinhtrang = yes thì trigger hoạt động đúng.\n"
                    + "Dữ liệu đã được ROLLBACK.",
                    "Kết quả",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi:\n" + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnCapNhatCuon_Click_1(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn =
                    new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Đổi tình trạng cuốn sách
                    string sql = @"
                        BEGIN TRAN;

                        UPDATE Cuonsach
                        SET tinhtrang = 'no'
                        WHERE isbn = @isbn
                          AND ma_cuonsach = @ma_cuonsach;

                        -- Kiểm tra cả Cuonsach và Dausach
                        SELECT
                            cs.isbn,
                            cs.ma_cuonsach,
                            cs.tinhtrang,
                            ds.trangthai
                        FROM Cuonsach cs
                        INNER JOIN Dausach ds
                            ON cs.isbn = ds.isbn
                        WHERE cs.isbn = @isbn
                          AND cs.ma_cuonsach = @ma_cuonsach;

                        ROLLBACK;";

                    using (SqlCommand cmd =
                        new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue(
                            "@isbn",
                            txtISBN.Text);

                        cmd.Parameters.AddWithValue(
                            "@ma_cuonsach",
                            txtMaCuonSach.Text);

                        // Lấy kết quả
                        SqlDataAdapter adapter =
                            new SqlDataAdapter(cmd);

                        DataTable table =
                            new DataTable();

                        adapter.Fill(table);

                        dgvKetQua.DataSource = table;
                    }
                }

                MessageBox.Show(
                    "Đã test tg_updCuonSach.\n"
                    + "Kiểm tra tinhtrang và trangthai phải giống nhau.\n"
                    + "Dữ liệu đã được ROLLBACK.",
                    "Kết quả",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi:\n" + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
