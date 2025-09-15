using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace b3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void btnTT_Click(object sender, EventArgs e)
        {
            DialogResult dialogResult = MessageBox.Show("Họ và tên: " + txtHoten.Text +
                            "Giới tính: " + (rbNam.Checked ? "Nam" : "Nữ") +
                            "Ngày Sinh:" + dtpNS.Text +
                            "Sở Thích: " + (cbTT.Checked ? "Thể Thao " : (cbPA.Checked ? "Phim Ảnh" : "Du Lịch")) , "Thông tin cá nhân",MessageBoxButtons.OK);

        }

        private void gbTT_Enter(object sender, EventArgs e)
        {

        }
    }
}
