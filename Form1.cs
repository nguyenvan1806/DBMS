using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BaiTapLon
{
    public partial class frmMain : Form
    {
        public frmMain()
        {
            InitializeComponent();
        }

        private void btnBai1_Click(object sender, EventArgs e)
        {
            // Tạo đối tượng Form Bài 1
            frmBai1 formBai1 = new frmBai1();

            // Mở Form Bài 1 dưới dạng cửa sổ con
            formBai1.ShowDialog();
        }

        private void frmMain_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

            frmBai2 formBai2 = new frmBai2();

            // Mở Form Bài 2 dưới dạng cửa sổ con
            formBai2.ShowDialog();
           
        }

        private void button2_Click(object sender, EventArgs e)
        {
            frmBai9 formBai9 = new frmBai9();

            // Mở Form Bài 2 dưới dạng cửa sổ con
            formBai9.ShowDialog();
        }

        private void btnBai4_Click(object sender, EventArgs e)
        {
            frmBai4 formBai4 = new frmBai4();

            // Mở Form Bài 2 dưới dạng cửa sổ con
            formBai4.ShowDialog();
        }

        private void btnBai5_Click(object sender, EventArgs e)
        {
            frmBai5 formBai5 = new frmBai5();

            // Mở Form Bài 2 dưới dạng cửa sổ con
            formBai5.ShowDialog();
        }

        private void btnBai6_Click(object sender, EventArgs e)
        {
            frmBai6 formBai6 = new frmBai6();

            // Mở Form Bài 2 dưới dạng cửa sổ con
            formBai6.ShowDialog();
        }

        private void btnBai3_Click(object sender, EventArgs e)
        {
            frmBai3 formBai3 = new frmBai3();

            // Mở Form Bài 2 dưới dạng cửa sổ con
            formBai3.ShowDialog();



        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            frmBai7 formBai7 = new frmBai7();

            // Mở Form Bài 2 dưới dạng cửa sổ con
            formBai7.ShowDialog();
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            frmBai8 formBai8 = new frmBai8();

            // Mở Form Bài 2 dưới dạng cửa sổ con
            formBai8.ShowDialog();
        }
    }
}
