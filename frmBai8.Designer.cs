namespace BaiTapLon
{
    partial class frmBai8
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
            this.btnBai81 = new System.Windows.Forms.Button();
            this.btnBai82 = new System.Windows.Forms.Button();
            this.btnBai84 = new System.Windows.Forms.Button();
            this.btnBai83 = new System.Windows.Forms.Button();
            this.btnKiemTra = new System.Windows.Forms.Button();
            this.btnBai85 = new System.Windows.Forms.Button();
            this.btnDong = new System.Windows.Forms.Button();
            this.dgvKetQua = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKetQua)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(254)));
            this.label1.ForeColor = System.Drawing.Color.Red;
            this.label1.Location = new System.Drawing.Point(180, 31);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(76, 29);
            this.label1.TabIndex = 0;
            this.label1.Text = "Bài 8";
            // 
            // btnBai81
            // 
            this.btnBai81.Location = new System.Drawing.Point(40, 73);
            this.btnBai81.Name = "btnBai81";
            this.btnBai81.Size = new System.Drawing.Size(380, 48);
            this.btnBai81.TabIndex = 1;
            this.btnBai81.Text = "8.1 DA>2 NV=> MaDA,TenDA,sl NV";
            this.btnBai81.UseVisualStyleBackColor = true;
            this.btnBai81.Click += new System.EventHandler(this.btnBai81_Click);
            // 
            // btnBai82
            // 
            this.btnBai82.Location = new System.Drawing.Point(40, 127);
            this.btnBai82.Name = "btnBai82";
            this.btnBai82.Size = new System.Drawing.Size(380, 49);
            this.btnBai82.TabIndex = 2;
            this.btnBai82.Text = "8.2. PB>2 NV=>MaOB,Luong(NV)>25000";
            this.btnBai82.UseVisualStyleBackColor = true;
            this.btnBai82.Click += new System.EventHandler(this.btnBai82_Click);
            // 
            // btnBai84
            // 
            this.btnBai84.Location = new System.Drawing.Point(40, 234);
            this.btnBai84.Name = "btnBai84";
            this.btnBai84.Size = new System.Drawing.Size(380, 46);
            this.btnBai84.TabIndex = 4;
            this.btnBai84.Text = "8.4 PB(AVG(Luong))>30000=>MaPB,TenPB,slNV Nam";
            this.btnBai84.UseVisualStyleBackColor = true;
            this.btnBai84.Click += new System.EventHandler(this.btnBai84_Click);
            // 
            // btnBai83
            // 
            this.btnBai83.Location = new System.Drawing.Point(40, 182);
            this.btnBai83.Name = "btnBai83";
            this.btnBai83.Size = new System.Drawing.Size(380, 46);
            this.btnBai83.TabIndex = 3;
            this.btnBai83.Text = "8.3 PB(AVG(Luong))>30000=> MaPB,TenPB,slNV";
            this.btnBai83.UseVisualStyleBackColor = true;
            this.btnBai83.Click += new System.EventHandler(this.btnBai83_Click);
            // 
            // btnKiemTra
            // 
            this.btnKiemTra.ForeColor = System.Drawing.Color.Black;
            this.btnKiemTra.Location = new System.Drawing.Point(40, 342);
            this.btnKiemTra.Name = "btnKiemTra";
            this.btnKiemTra.Size = new System.Drawing.Size(144, 46);
            this.btnKiemTra.TabIndex = 6;
            this.btnKiemTra.Text = "Kiểm tra kết nối";
            this.btnKiemTra.UseVisualStyleBackColor = true;
            this.btnKiemTra.Click += new System.EventHandler(this.btnKiemTra_Click);
            // 
            // btnBai85
            // 
            this.btnBai85.Location = new System.Drawing.Point(40, 286);
            this.btnBai85.Name = "btnBai85";
            this.btnBai85.Size = new System.Drawing.Size(380, 39);
            this.btnBai85.TabIndex = 5;
            this.btnBai85.Text = "8.5 DA=> soDA,tenDA,slNV phòng số 5 tham gia";
            this.btnBai85.UseVisualStyleBackColor = true;
            this.btnBai85.Click += new System.EventHandler(this.btnBai85_Click);
            // 
            // btnDong
            // 
            this.btnDong.Location = new System.Drawing.Point(307, 342);
            this.btnDong.Name = "btnDong";
            this.btnDong.Size = new System.Drawing.Size(113, 46);
            this.btnDong.TabIndex = 7;
            this.btnDong.Text = "Đóng";
            this.btnDong.UseVisualStyleBackColor = true;
            this.btnDong.Click += new System.EventHandler(this.btnDong_Click);
            // 
            // dgvKetQua
            // 
            this.dgvKetQua.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvKetQua.Location = new System.Drawing.Point(40, 432);
            this.dgvKetQua.Name = "dgvKetQua";
            this.dgvKetQua.RowHeadersWidth = 51;
            this.dgvKetQua.RowTemplate.Height = 24;
            this.dgvKetQua.Size = new System.Drawing.Size(539, 242);
            this.dgvKetQua.TabIndex = 8;
            // 
            // frmBai8
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 701);
            this.Controls.Add(this.dgvKetQua);
            this.Controls.Add(this.btnDong);
            this.Controls.Add(this.btnKiemTra);
            this.Controls.Add(this.btnBai85);
            this.Controls.Add(this.btnBai84);
            this.Controls.Add(this.btnBai83);
            this.Controls.Add(this.btnBai82);
            this.Controls.Add(this.btnBai81);
            this.Controls.Add(this.label1);
            this.Name = "frmBai8";
            this.Text = "frmBai8";
            this.Load += new System.EventHandler(this.frmBai8_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvKetQua)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnBai81;
        private System.Windows.Forms.Button btnBai82;
        private System.Windows.Forms.Button btnBai84;
        private System.Windows.Forms.Button btnBai83;
        private System.Windows.Forms.Button btnKiemTra;
        private System.Windows.Forms.Button btnBai85;
        private System.Windows.Forms.Button btnDong;
        private System.Windows.Forms.DataGridView dgvKetQua;
    }
}