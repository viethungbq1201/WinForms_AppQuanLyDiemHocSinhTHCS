using Btl_hsk_Quanlydiemhocsinh.Xulydulieu.Xulythongtintk;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Btl_hsk_Quanlydiemhocsinh
{
    public partial class Thongtintaikhoan : Form
    {
        public Thongtintaikhoan()
        {
            InitializeComponent();
        }
        thongtintaikhoan a = new thongtintaikhoan();
        string tennguoidung;
        int loaitk;
        private void Thongtintaikhoan_Load(object sender, EventArgs e)
        {


            tennguoidung = Properties.Settings.Default.tennguoidung;
            a.loadthongtin(tennguoidung);
            tb_Tennguoidung.Text = tennguoidung;

            tb_Tendangnhap.Text = a.Tendangnhap;
            tb_Matkhau.Text = a.Matkhau;
            loaitk = a.loaitaikhoan;
            if (loaitk == 0)
            {
                lb_Chucvu.Text = "Hiệu trưởng";
                DateTime ngay1 = a.ngaysinh;
                dtpk_Ngaysinh.Value = ngay1;

            }
            else if (loaitk == 1)
            {
                DateTime ngay1 = a.ngaysinh;
                lb_Chucvu.Text = "Giáo viên";
                dtpk_Ngaysinh.Value = ngay1;
            }
            else
            {
                DateTime ngay1 = a.ngaysinh;
                lb_Chucvu.Text = "Học sinh";
                dtpk_Ngaysinh.Value = ngay1;
            }


        }

        private void btl_Doidulieu_Click_1(object sender, EventArgs e)
        {
            tennguoidung = Properties.Settings.Default.tennguoidung;
            DialogResult result = MessageBox.Show("Xác nhận lại:",
                  "Bạn có chắc chắn muốn thay đổi thông tin?",
                   MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
            if (result == DialogResult.OK)
            {
                bool ktr = a.suathongtin(
                    tb_Tendangnhap.Text, tb_Matkhau.Text, tennguoidung, dtpk_Ngaysinh.Value);

            }
            else
                return;
        }

    }
}
