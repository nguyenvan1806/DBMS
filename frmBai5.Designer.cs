namespace BaiTapLon
{
    partial class frmBai5
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txtMaDocGia = new System.Windows.Forms.TextBox();
            this.txtISBN = new System.Windows.Forms.TextBox();
            this.btnDocGia = new System.Windows.Forms.Button();
            this.btnDauSach = new System.Windows.Forms.Button();
            this.btnNguoiLonQuaHan = new System.Windows.Forms.Button();
            this.btnNguoiLonDangMuon = new System.Windows.Forms.Button();
            this.btnKiemTra = new System.Windows.Forms.Button();
            this.btnDocGiaCoTreEm = new System.Windows.Forms.Button();
            this.btnLamMoi = new System.Windows.Forms.Button();
            this.dgvKetQua = new System.Windows.Forms.DataGridView();
            this.btnDong = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKetQua)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(254)));
            this.label1.ForeColor = System.Drawing.Color.Red;
            this.label1.Location = new System.Drawing.Point(255, 26);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(152, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "Bài 5- THƯ VIỆN";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(48, 79);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(77, 16);
            this.label2.TabIndex = 1;
            this.label2.Text = "Mã độc giả:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(48, 138);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(41, 16);
            this.label3.TabIndex = 2;
            this.label3.Text = "ISBN:";
            // 
            // txtMaDocGia
            // 
            this.txtMaDocGia.Location = new System.Drawing.Point(174, 72);
            this.txtMaDocGia.Name = "txtMaDocGia";
            this.txtMaDocGia.Size = new System.Drawing.Size(125, 22);
            this.txtMaDocGia.TabIndex = 3;
            // 
            // txtISBN
            // 
            this.txtISBN.Location = new System.Drawing.Point(174, 132);
            this.txtISBN.Name = "txtISBN";
            this.txtISBN.Size = new System.Drawing.Size(125, 22);
            this.txtISBN.TabIndex = 4;
            // 
            // btnDocGia
            // 
            this.btnDocGia.Location = new System.Drawing.Point(492, 55);
            this.btnDocGia.Name = "btnDocGia";
            this.btnDocGia.Size = new System.Drawing.Size(117, 39);
            this.btnDocGia.TabIndex = 5;
            this.btnDocGia.Text = "Xem độc giả";
            this.btnDocGia.UseVisualStyleBackColor = true;
            this.btnDocGia.Click += new System.EventHandler(this.btnDocGia_Click);
            // 
            // btnDauSach
            // 
            this.btnDauSach.Location = new System.Drawing.Point(492, 132);
            this.btnDauSach.Name = "btnDauSach";
            this.btnDauSach.Size = new System.Drawing.Size(117, 39);
            this.btnDauSach.TabIndex = 6;
            this.btnDauSach.Text = "Xem đầu sách";
            this.btnDauSach.UseVisualStyleBackColor = true;
            this.btnDauSach.Click += new System.EventHandler(this.btnDauSach_Click);
            // 
            // btnNguoiLonQuaHan
            // 
            this.btnNguoiLonQuaHan.Location = new System.Drawing.Point(51, 269);
            this.btnNguoiLonQuaHan.Name = "btnNguoiLonQuaHan";
            this.btnNguoiLonQuaHan.Size = new System.Drawing.Size(248, 39);
            this.btnNguoiLonQuaHan.TabIndex = 8;
            this.btnNguoiLonQuaHan.Text = "Người lớn quá hạn";
            this.btnNguoiLonQuaHan.UseVisualStyleBackColor = true;
            this.btnNguoiLonQuaHan.Click += new System.EventHandler(this.btnNguoiLonQuaHan_Click);
            // 
            // btnNguoiLonDangMuon
            // 
            this.btnNguoiLonDangMuon.Location = new System.Drawing.Point(51, 192);
            this.btnNguoiLonDangMuon.Name = "btnNguoiLonDangMuon";
            this.btnNguoiLonDangMuon.Size = new System.Drawing.Size(248, 39);
            this.btnNguoiLonDangMuon.TabIndex = 7;
            this.btnNguoiLonDangMuon.Text = "Người lớn đang mượn";
            this.btnNguoiLonDangMuon.UseVisualStyleBackColor = true;
            this.btnNguoiLonDangMuon.Click += new System.EventHandler(this.btnNguoiLonDangMuon_Click_1);
            // 
            // btnKiemTra
            // 
            this.btnKiemTra.Location = new System.Drawing.Point(452, 192);
            this.btnKiemTra.Name = "btnKiemTra";
            this.btnKiemTra.Size = new System.Drawing.Size(117, 63);
            this.btnKiemTra.TabIndex = 10;
            this.btnKiemTra.Text = "Kiểm tra kết nối";
            this.btnKiemTra.UseVisualStyleBackColor = true;
            this.btnKiemTra.Click += new System.EventHandler(this.btnKiemTra_Click);
            // 
            // btnDocGiaCoTreEm
            // 
            this.btnDocGiaCoTreEm.Location = new System.Drawing.Point(59, 342);
            this.btnDocGiaCoTreEm.Name = "btnDocGiaCoTreEm";
            this.btnDocGiaCoTreEm.Size = new System.Drawing.Size(240, 39);
            this.btnDocGiaCoTreEm.TabIndex = 9;
            this.btnDocGiaCoTreEm.Text = "Người lớn + trẻ em đang mượn";
            this.btnDocGiaCoTreEm.UseVisualStyleBackColor = true;
            this.btnDocGiaCoTreEm.Click += new System.EventHandler(this.btnDocGiaCoTreEm_Click);
            // 
            // btnLamMoi
            // 
            this.btnLamMoi.Location = new System.Drawing.Point(452, 269);
            this.btnLamMoi.Name = "btnLamMoi";
            this.btnLamMoi.Size = new System.Drawing.Size(117, 58);
            this.btnLamMoi.TabIndex = 11;
            this.btnLamMoi.Text = "Làm mới";
            this.btnLamMoi.UseVisualStyleBackColor = true;
            this.btnLamMoi.Click += new System.EventHandler(this.btnLamMoi_Click);
            // 
            // dgvKetQua
            // 
            this.dgvKetQua.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvKetQua.Location = new System.Drawing.Point(59, 479);
            this.dgvKetQua.Name = "dgvKetQua";
            this.dgvKetQua.RowHeadersWidth = 51;
            this.dgvKetQua.RowTemplate.Height = 24;
            this.dgvKetQua.Size = new System.Drawing.Size(681, 259);
            this.dgvKetQua.TabIndex = 12;
            // 
            // btnDong
            // 
            this.btnDong.Location = new System.Drawing.Point(452, 342);
            this.btnDong.Name = "btnDong";
            this.btnDong.Size = new System.Drawing.Size(117, 63);
            this.btnDong.TabIndex = 13;
            this.btnDong.Text = "Đóng";
            this.btnDong.UseVisualStyleBackColor = true;
            this.btnDong.Click += new System.EventHandler(this.btnDong_Click);
            // 
            // frmBai5
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 765);
            this.Controls.Add(this.btnDong);
            this.Controls.Add(this.dgvKetQua);
            this.Controls.Add(this.btnLamMoi);
            this.Controls.Add(this.btnKiemTra);
            this.Controls.Add(this.btnDocGiaCoTreEm);
            this.Controls.Add(this.btnNguoiLonQuaHan);
            this.Controls.Add(this.btnNguoiLonDangMuon);
            this.Controls.Add(this.btnDauSach);
            this.Controls.Add(this.btnDocGia);
            this.Controls.Add(this.txtISBN);
            this.Controls.Add(this.txtMaDocGia);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "frmBai5";
            this.Text = "frmBai5";
            this.Load += new System.EventHandler(this.frmBai5_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvKetQua)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtMaDocGia;
        private System.Windows.Forms.TextBox txtISBN;
        private System.Windows.Forms.Button btnDocGia;
        private System.Windows.Forms.Button btnDauSach;
        private System.Windows.Forms.Button btnNguoiLonQuaHan;
        private System.Windows.Forms.Button btnNguoiLonDangMuon;
        private System.Windows.Forms.Button btnKiemTra;
        private System.Windows.Forms.Button btnDocGiaCoTreEm;
        private System.Windows.Forms.Button btnLamMoi;
        private System.Windows.Forms.DataGridView dgvKetQua;
        private System.Windows.Forms.Button btnDong;
    }
}