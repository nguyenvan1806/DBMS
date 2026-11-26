namespace BaiTapLon
{
    partial class frmBai6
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
            this.lblISBN = new System.Windows.Forms.Label();
            this.lblMaCuon = new System.Windows.Forms.Label();
            this.lblMaDG = new System.Windows.Forms.Label();
            this.txtISBN = new System.Windows.Forms.TextBox();
            this.txtMaCuonSach = new System.Windows.Forms.TextBox();
            this.txtMaDocGia = new System.Windows.Forms.TextBox();
            this.btnMuon = new System.Windows.Forms.Button();
            this.btnCapNhatCuon = new System.Windows.Forms.Button();
            this.btnTra = new System.Windows.Forms.Button();
            this.btnThemTuaSach = new System.Windows.Forms.Button();
            this.btnLamMoi = new System.Windows.Forms.Button();
            this.btnDong = new System.Windows.Forms.Button();
            this.dgvKetQua = new System.Windows.Forms.DataGridView();
            this.btnKetNoi = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.dtpNgayMuon = new System.Windows.Forms.DateTimePicker();
            this.dtpNgayHetHan = new System.Windows.Forms.DateTimePicker();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKetQua)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(265, 27);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(37, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "Bài 6";
            // 
            // lblISBN
            // 
            this.lblISBN.AutoSize = true;
            this.lblISBN.Location = new System.Drawing.Point(63, 75);
            this.lblISBN.Name = "lblISBN";
            this.lblISBN.Size = new System.Drawing.Size(41, 16);
            this.lblISBN.TabIndex = 1;
            this.lblISBN.Text = "ISBN:";
            // 
            // lblMaCuon
            // 
            this.lblMaCuon.AutoSize = true;
            this.lblMaCuon.Location = new System.Drawing.Point(63, 127);
            this.lblMaCuon.Name = "lblMaCuon";
            this.lblMaCuon.Size = new System.Drawing.Size(58, 16);
            this.lblMaCuon.TabIndex = 2;
            this.lblMaCuon.Text = "Mã cuốn";
            // 
            // lblMaDG
            // 
            this.lblMaDG.AutoSize = true;
            this.lblMaDG.Location = new System.Drawing.Point(63, 178);
            this.lblMaDG.Name = "lblMaDG";
            this.lblMaDG.Size = new System.Drawing.Size(77, 16);
            this.lblMaDG.TabIndex = 3;
            this.lblMaDG.Text = "Mã độc giả:";
            // 
            // txtISBN
            // 
            this.txtISBN.Location = new System.Drawing.Point(175, 72);
            this.txtISBN.Name = "txtISBN";
            this.txtISBN.Size = new System.Drawing.Size(161, 22);
            this.txtISBN.TabIndex = 4;
            // 
            // txtMaCuonSach
            // 
            this.txtMaCuonSach.Location = new System.Drawing.Point(175, 121);
            this.txtMaCuonSach.Name = "txtMaCuonSach";
            this.txtMaCuonSach.Size = new System.Drawing.Size(161, 22);
            this.txtMaCuonSach.TabIndex = 5;
            // 
            // txtMaDocGia
            // 
            this.txtMaDocGia.Location = new System.Drawing.Point(175, 172);
            this.txtMaDocGia.Name = "txtMaDocGia";
            this.txtMaDocGia.Size = new System.Drawing.Size(161, 22);
            this.txtMaDocGia.TabIndex = 6;
            // 
            // btnMuon
            // 
            this.btnMuon.Location = new System.Drawing.Point(65, 302);
            this.btnMuon.Name = "btnMuon";
            this.btnMuon.Size = new System.Drawing.Size(139, 56);
            this.btnMuon.TabIndex = 7;
            this.btnMuon.Text = "Mượn sách";
            this.btnMuon.UseVisualStyleBackColor = true;
            this.btnMuon.Click += new System.EventHandler(this.btnMuon_Click_1);
            // 
            // btnCapNhatCuon
            // 
            this.btnCapNhatCuon.Location = new System.Drawing.Point(65, 388);
            this.btnCapNhatCuon.Name = "btnCapNhatCuon";
            this.btnCapNhatCuon.Size = new System.Drawing.Size(201, 56);
            this.btnCapNhatCuon.TabIndex = 8;
            this.btnCapNhatCuon.Text = "Cập nhật sách";
            this.btnCapNhatCuon.UseVisualStyleBackColor = true;
            this.btnCapNhatCuon.Click += new System.EventHandler(this.btnCapNhatCuon_Click_1);
            // 
            // btnTra
            // 
            this.btnTra.Location = new System.Drawing.Point(344, 302);
            this.btnTra.Name = "btnTra";
            this.btnTra.Size = new System.Drawing.Size(139, 56);
            this.btnTra.TabIndex = 9;
            this.btnTra.Text = "Trả sách";
            this.btnTra.UseVisualStyleBackColor = true;
            this.btnTra.Click += new System.EventHandler(this.btnTra_Click);
            // 
            // btnThemTuaSach
            // 
            this.btnThemTuaSach.Location = new System.Drawing.Point(344, 388);
            this.btnThemTuaSach.Name = "btnThemTuaSach";
            this.btnThemTuaSach.Size = new System.Drawing.Size(139, 56);
            this.btnThemTuaSach.TabIndex = 10;
            this.btnThemTuaSach.Text = "Thêm tựa sách";
            this.btnThemTuaSach.UseVisualStyleBackColor = true;
            this.btnThemTuaSach.Click += new System.EventHandler(this.btnThemTuaSach_Click);
            // 
            // btnLamMoi
            // 
            this.btnLamMoi.Location = new System.Drawing.Point(566, 72);
            this.btnLamMoi.Name = "btnLamMoi";
            this.btnLamMoi.Size = new System.Drawing.Size(139, 56);
            this.btnLamMoi.TabIndex = 11;
            this.btnLamMoi.Text = "Làm mới";
            this.btnLamMoi.UseVisualStyleBackColor = true;
            this.btnLamMoi.Click += new System.EventHandler(this.btnLamMoi_Click_1);
            // 
            // btnDong
            // 
            this.btnDong.Location = new System.Drawing.Point(566, 172);
            this.btnDong.Name = "btnDong";
            this.btnDong.Size = new System.Drawing.Size(139, 56);
            this.btnDong.TabIndex = 12;
            this.btnDong.Text = "Đóng";
            this.btnDong.UseVisualStyleBackColor = true;
            this.btnDong.Click += new System.EventHandler(this.btnDong_Click);
            // 
            // dgvKetQua
            // 
            this.dgvKetQua.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvKetQua.Location = new System.Drawing.Point(49, 491);
            this.dgvKetQua.Name = "dgvKetQua";
            this.dgvKetQua.RowHeadersWidth = 51;
            this.dgvKetQua.RowTemplate.Height = 24;
            this.dgvKetQua.Size = new System.Drawing.Size(704, 250);
            this.dgvKetQua.TabIndex = 13;
            // 
            // btnKetNoi
            // 
            this.btnKetNoi.Location = new System.Drawing.Point(566, 267);
            this.btnKetNoi.Name = "btnKetNoi";
            this.btnKetNoi.Size = new System.Drawing.Size(139, 56);
            this.btnKetNoi.TabIndex = 14;
            this.btnKetNoi.Text = "Kiểm tra kết nối";
            this.btnKetNoi.UseVisualStyleBackColor = true;
            this.btnKetNoi.Click += new System.EventHandler(this.btnKetNoi_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(63, 277);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(89, 16);
            this.label2.TabIndex = 16;
            this.label2.Text = "Ngày hết hạn:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(63, 226);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(79, 16);
            this.label3.TabIndex = 15;
            this.label3.Text = "Ngày mượn:";
            // 
            // dtpNgayMuon
            // 
            this.dtpNgayMuon.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpNgayMuon.Location = new System.Drawing.Point(175, 219);
            this.dtpNgayMuon.Name = "dtpNgayMuon";
            this.dtpNgayMuon.Size = new System.Drawing.Size(161, 22);
            this.dtpNgayMuon.TabIndex = 17;
            // 
            // dtpNgayHetHan
            // 
            this.dtpNgayHetHan.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpNgayHetHan.Location = new System.Drawing.Point(175, 267);
            this.dtpNgayHetHan.Name = "dtpNgayHetHan";
            this.dtpNgayHetHan.Size = new System.Drawing.Size(161, 22);
            this.dtpNgayHetHan.TabIndex = 18;
            // 
            // frmBai6
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 753);
            this.Controls.Add(this.dtpNgayHetHan);
            this.Controls.Add(this.dtpNgayMuon);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.btnKetNoi);
            this.Controls.Add(this.dgvKetQua);
            this.Controls.Add(this.btnDong);
            this.Controls.Add(this.btnLamMoi);
            this.Controls.Add(this.btnThemTuaSach);
            this.Controls.Add(this.btnTra);
            this.Controls.Add(this.btnCapNhatCuon);
            this.Controls.Add(this.btnMuon);
            this.Controls.Add(this.txtMaDocGia);
            this.Controls.Add(this.txtMaCuonSach);
            this.Controls.Add(this.txtISBN);
            this.Controls.Add(this.lblMaDG);
            this.Controls.Add(this.lblMaCuon);
            this.Controls.Add(this.lblISBN);
            this.Controls.Add(this.label1);
            this.Name = "frmBai6";
            this.Text = "frmBai6";
            this.Load += new System.EventHandler(this.frmBai6_Load_1);
            ((System.ComponentModel.ISupportInitialize)(this.dgvKetQua)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblISBN;
        private System.Windows.Forms.Label lblMaCuon;
        private System.Windows.Forms.Label lblMaDG;
        private System.Windows.Forms.TextBox txtISBN;
        private System.Windows.Forms.TextBox txtMaCuonSach;
        private System.Windows.Forms.TextBox txtMaDocGia;
        private System.Windows.Forms.Button btnMuon;
        private System.Windows.Forms.Button btnCapNhatCuon;
        private System.Windows.Forms.Button btnTra;
        private System.Windows.Forms.Button btnThemTuaSach;
        private System.Windows.Forms.Button btnLamMoi;
        private System.Windows.Forms.Button btnDong;
        private System.Windows.Forms.DataGridView dgvKetQua;
        private System.Windows.Forms.Button btnKetNoi;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DateTimePicker dtpNgayMuon;
        private System.Windows.Forms.DateTimePicker dtpNgayHetHan;
    }
}