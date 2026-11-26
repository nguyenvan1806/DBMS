namespace BaiTapLon
{
    partial class frmMain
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
            this.btnBai1 = new System.Windows.Forms.Button();
            this.btnBai2 = new System.Windows.Forms.Button();
            this.btnBai3 = new System.Windows.Forms.Button();
            this.btnBai6 = new System.Windows.Forms.Button();
            this.btnBai5 = new System.Windows.Forms.Button();
            this.btnBai4 = new System.Windows.Forms.Button();
            this.btnBai10 = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnBai1
            // 
            this.btnBai1.Location = new System.Drawing.Point(28, 27);
            this.btnBai1.Name = "btnBai1";
            this.btnBai1.Size = new System.Drawing.Size(184, 71);
            this.btnBai1.TabIndex = 0;
            this.btnBai1.Text = "Bài 1: Giải PT bậc 1";
            this.btnBai1.UseVisualStyleBackColor = true;
            this.btnBai1.Click += new System.EventHandler(this.btnBai1_Click);
            // 
            // btnBai2
            // 
            this.btnBai2.Location = new System.Drawing.Point(28, 138);
            this.btnBai2.Name = "btnBai2";
            this.btnBai2.Size = new System.Drawing.Size(184, 73);
            this.btnBai2.TabIndex = 1;
            this.btnBai2.Text = "Bài 2: Giải PT bậc 2";
            this.btnBai2.UseVisualStyleBackColor = true;
            this.btnBai2.Click += new System.EventHandler(this.button1_Click);
            // 
            // btnBai3
            // 
            this.btnBai3.Location = new System.Drawing.Point(28, 260);
            this.btnBai3.Name = "btnBai3";
            this.btnBai3.Size = new System.Drawing.Size(184, 79);
            this.btnBai3.TabIndex = 2;
            this.btnBai3.Text = "\tBài 3: Thông tin đầu sách";
            this.btnBai3.UseVisualStyleBackColor = true;
            this.btnBai3.Click += new System.EventHandler(this.btnBai3_Click);
            // 
            // btnBai6
            // 
            this.btnBai6.Location = new System.Drawing.Point(300, 260);
            this.btnBai6.Name = "btnBai6";
            this.btnBai6.Size = new System.Drawing.Size(184, 79);
            this.btnBai6.TabIndex = 7;
            this.btnBai6.Text = "Bài 6: Trigger Thư viện";
            this.btnBai6.UseVisualStyleBackColor = true;
            this.btnBai6.Click += new System.EventHandler(this.btnBai6_Click);
            // 
            // btnBai5
            // 
            this.btnBai5.Location = new System.Drawing.Point(300, 138);
            this.btnBai5.Name = "btnBai5";
            this.btnBai5.Size = new System.Drawing.Size(184, 87);
            this.btnBai5.TabIndex = 6;
            this.btnBai5.Text = "Bài 5: Stored Procedure Thư viện";
            this.btnBai5.UseVisualStyleBackColor = true;
            this.btnBai5.Click += new System.EventHandler(this.btnBai5_Click);
            // 
            // btnBai4
            // 
            this.btnBai4.Location = new System.Drawing.Point(300, 27);
            this.btnBai4.Name = "btnBai4";
            this.btnBai4.Size = new System.Drawing.Size(184, 71);
            this.btnBai4.TabIndex = 5;
            this.btnBai4.Text = "Bài 4: Tính tuổi";
            this.btnBai4.UseVisualStyleBackColor = true;
            this.btnBai4.Click += new System.EventHandler(this.btnBai4_Click);
            // 
            // btnBai10
            // 
            this.btnBai10.Location = new System.Drawing.Point(549, 260);
            this.btnBai10.Name = "btnBai10";
            this.btnBai10.Size = new System.Drawing.Size(216, 79);
            this.btnBai10.TabIndex = 8;
            this.btnBai10.Text = "Bài 9: CSDL QLGARA";
            this.btnBai10.UseVisualStyleBackColor = true;
            this.btnBai10.Click += new System.EventHandler(this.button2_Click);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(536, 27);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(216, 79);
            this.button1.TabIndex = 9;
            this.button1.Text = "Bài 7: CSDL Đề án";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click_1);
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(536, 135);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(216, 79);
            this.button2.TabIndex = 10;
            this.button2.Text = "Bài 8: Truy vấn trên CSDL ";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click_1);
            // 
            // frmMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.btnBai10);
            this.Controls.Add(this.btnBai6);
            this.Controls.Add(this.btnBai5);
            this.Controls.Add(this.btnBai4);
            this.Controls.Add(this.btnBai3);
            this.Controls.Add(this.btnBai2);
            this.Controls.Add(this.btnBai1);
            this.Name = "frmMain";
            this.Text = "Bài tập lớn";
            this.Load += new System.EventHandler(this.frmMain_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnBai1;
        private System.Windows.Forms.Button btnBai2;
        private System.Windows.Forms.Button btnBai3;
        private System.Windows.Forms.Button btnBai6;
        private System.Windows.Forms.Button btnBai5;
        private System.Windows.Forms.Button btnBai4;
        private System.Windows.Forms.Button btnBai10;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
    }
}

