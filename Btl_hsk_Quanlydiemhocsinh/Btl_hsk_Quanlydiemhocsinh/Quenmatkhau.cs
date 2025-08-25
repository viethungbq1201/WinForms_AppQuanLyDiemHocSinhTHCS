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
    public partial class Quenmatkhau : Form
    {
        public Quenmatkhau()
        {
            InitializeComponent();
        }

        private void lb_Quaulaidangnhap_Click(object sender, EventArgs e)
        {

            this.Close();

        }
        Xulydulieu.Xulydangnhap.Quenmatkhau x = new Xulydulieu.Xulydangnhap.Quenmatkhau();
        private void btn_Xacnhan_Click(object sender, EventArgs e)
        {
            
            string tenuser = tb_Tennguoisudung.Text;
            string tentk = tb_Tentaikhoan.Text;
            string mk = tb_Matkhaumoi.Text;
            string mknl = tb_Nhaplaimk.Text;
            bool ktr = x.kiemtramk(mk);
            bool doi;
            if (tenuser == "")
            {
                MessageBox.Show("Tên người dùng không được để trống", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else if (tentk == "")
            {
                MessageBox.Show("Tên tài khoản không được để trống", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else if (mk == "")
            {
                MessageBox.Show("Mật khẩu không được để trống","Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else if (ktr == false)
            {
                MessageBox.Show("Mật khẩu cần có chữ hoa,chữ thường ,số ,và từ 6 đến 24 kí tự", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else if (mknl != mk)
            {
                MessageBox.Show("Mật khẩu nhập lại không khớp", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                doi = x.Doimatkhau(mk, tenuser, tentk);
                if (doi)
                {
                    this.Close();
                }
                else
                    lbKiemtra.Text = "Kiểm tra lại thông tin Tên đang nhập và Tên người sử dụng";
            }

        }
        private void Quenmatkhau_Load(object sender, EventArgs e)
        {

        }

        private void lb_Quaulaidangnhap_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
