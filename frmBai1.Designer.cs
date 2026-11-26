namespace BaiTapLon
{
    partial class frmBai1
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
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.txtA = new System.Windows.Forms.TextBox();
            this.btnKetNoi = new System.Windows.Forms.Button();
            this.lblA = new System.Windows.Forms.Label();
            this.lblB = new System.Windows.Forms.Label();
            this.txtB = new System.Windows.Forms.TextBox();
            this.btnGiai = new System.Windows.Forms.Button();
            this.btnLamMoi = new System.Windows.Forms.Button();
            this.btnDong = new System.Windows.Forms.Button();
            this.lblKetQuaTieuDe = new System.Windows.Forms.Label();
            this.lblKetQua = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblTieuDe
            // 
            this.lblTieuDe.AutoSize = true;
            this.lblTieuDe.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(254)));
            this.lblTieuDe.ForeColor = System.Drawing.Color.Red;
            this.lblTieuDe.Location = new System.Drawing.Point(219, 35);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Size = new System.Drawing.Size(442, 25);
            this.lblTieuDe.TabIndex = 0;
            this.lblTieuDe.Text = "GIẢI PHƯƠNG TRÌNH BẬC NHẤT ax + b = 0";
            // 
            // txtA
            // 
            this.txtA.Location = new System.Drawing.Point(222, 129);
            this.txtA.Name = "txtA";
            this.txtA.Size = new System.Drawing.Size(117, 22);
            this.txtA.TabIndex = 1;
            // 
            // btnKetNoi
            // 
            this.btnKetNoi.Location = new System.Drawing.Point(482, 93);
            this.btnKetNoi.Name = "btnKetNoi";
            this.btnKetNoi.Size = new System.Drawing.Size(199, 58);
            this.btnKetNoi.TabIndex = 2;
            this.btnKetNoi.Text = "Kiểm tra kết nối";
            this.btnKetNoi.UseVisualStyleBackColor = true;
            this.btnKetNoi.Click += new System.EventHandler(this.btnKetNoi_Click);
            // 
            // lblA
            // 
            this.lblA.AutoSize = true;
            this.lblA.Location = new System.Drawing.Point(77, 129);
            this.lblA.Name = "lblA";
            this.lblA.Size = new System.Drawing.Size(90, 16);
            this.lblA.TabIndex = 3;
            this.lblA.Text = "Nhập hệ số a:";
            // 
            // lblB
            // 
            this.lblB.AutoSize = true;
            this.lblB.Location = new System.Drawing.Point(77, 172);
            this.lblB.Name = "lblB";
            this.lblB.Size = new System.Drawing.Size(90, 16);
            this.lblB.TabIndex = 5;
            this.lblB.Text = "Nhập hệ số b:";
            // 
            // txtB
            // 
            this.txtB.Location = new System.Drawing.Point(222, 172);
            this.txtB.Name = "txtB";
            this.txtB.Size = new System.Drawing.Size(117, 22);
            this.txtB.TabIndex = 4;
            // 
            // btnGiai
            // 
            this.btnGiai.Location = new System.Drawing.Point(482, 177);
            this.btnGiai.Name = "btnGiai";
            this.btnGiai.Size = new System.Drawing.Size(199, 58);
            this.btnGiai.TabIndex = 6;
            this.btnGiai.Text = "Giải phương trình";
            this.btnGiai.UseVisualStyleBackColor = true;
            this.btnGiai.Click += new System.EventHandler(this.btnGiai_Click);
            // 
            // btnLamMoi
            // 
            this.btnLamMoi.Location = new System.Drawing.Point(482, 261);
            this.btnLamMoi.Name = "btnLamMoi";
            this.btnLamMoi.Size = new System.Drawing.Size(199, 58);
            this.btnLamMoi.TabIndex = 7;
            this.btnLamMoi.Text = "Làm mới";
            this.btnLamMoi.UseVisualStyleBackColor = true;
            this.btnLamMoi.Click += new System.EventHandler(this.btnLamMoi_Click);
            // 
            // btnDong
            // 
            this.btnDong.Location = new System.Drawing.Point(482, 342);
            this.btnDong.Name = "btnDong";
            this.btnDong.Size = new System.Drawing.Size(199, 58);
            this.btnDong.TabIndex = 8;
            this.btnDong.Text = "Đóng";
            this.btnDong.UseVisualStyleBackColor = true;
            this.btnDong.Click += new System.EventHandler(this.btnDong_Click);
            // 
            // lblKetQuaTieuDe
            // 
            this.lblKetQuaTieuDe.AutoSize = true;
            this.lblKetQuaTieuDe.Location = new System.Drawing.Point(77, 351);
            this.lblKetQuaTieuDe.Name = "lblKetQuaTieuDe";
            this.lblKetQuaTieuDe.Size = new System.Drawing.Size(55, 16);
            this.lblKetQuaTieuDe.TabIndex = 9;
            this.lblKetQuaTieuDe.Text = "Kết quả:";
            // 
            // lblKetQua
            // 
            this.lblKetQua.AutoSize = true;
            this.lblKetQua.Location = new System.Drawing.Point(177, 351);
            this.lblKetQua.Name = "lblKetQua";
            this.lblKetQua.Size = new System.Drawing.Size(0, 16);
            this.lblKetQua.TabIndex = 10;
            // 
            // frmBai1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 478);
            this.Controls.Add(this.lblKetQua);
            this.Controls.Add(this.lblKetQuaTieuDe);
            this.Controls.Add(this.btnDong);
            this.Controls.Add(this.btnLamMoi);
            this.Controls.Add(this.btnGiai);
            this.Controls.Add(this.lblB);
            this.Controls.Add(this.txtB);
            this.Controls.Add(this.lblA);
            this.Controls.Add(this.btnKetNoi);
            this.Controls.Add(this.txtA);
            this.Controls.Add(this.lblTieuDe);
            this.Name = "frmBai1";
            this.Text = "Bài 1 - Phương trình bậc nhất";
            this.Load += new System.EventHandler(this.lblKetQua_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.TextBox txtA;
        private System.Windows.Forms.Button btnKetNoi;
        private System.Windows.Forms.Label lblA;
        private System.Windows.Forms.Label lblB;
        private System.Windows.Forms.TextBox txtB;
        private System.Windows.Forms.Button btnGiai;
        private System.Windows.Forms.Button btnLamMoi;
        private System.Windows.Forms.Button btnDong;
        private System.Windows.Forms.Label lblKetQuaTieuDe;
        private System.Windows.Forms.Label lblKetQua;
    }
}