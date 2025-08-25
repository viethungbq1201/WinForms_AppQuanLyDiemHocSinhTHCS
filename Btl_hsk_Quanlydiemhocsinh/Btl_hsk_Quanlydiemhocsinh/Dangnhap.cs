using System;
using System.Windows.Forms;
using Btl_hsk_Quanlydiemhocsinh.Xulydulieu.Xulydangnhap;

namespace Btl_hsk_Quanlydiemhocsinh
{
    public partial class Dangnhap : Form
    {
        public Dangnhap()
        {
            InitializeComponent();
            cb_Nhomatkhau.Checked = true; // Thiết lập trạng thái đã chọn cho ô check box
        }



        public bool kt;
        public bool Kt
        {
            get { return kt; }
            set { kt = value; }
        }



        public string tennguoidung;
        public string Tennguoidung
        {
            get { return tennguoidung; }
            set { tennguoidung = value; }
        }


        Xulydulieu.Xulydangnhap.Dangnhap dangnhap = new Xulydulieu.Xulydangnhap.Dangnhap();

        public void btn_Dangnhap_Click(object sender, EventArgs e)
        {
            tennguoidung = "";
            lb_thongbao.Text = "";
            string txtDN = tb_Tendangnhap.Text;
            string txtMK = tb_Matkhau.Text;
            bool a, ktraDn;
            if (tb_Tendangnhap.Text == "")
            {
                MessageBox.Show("Tên đăng nhập không được để trống", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                a = false;
            }
            else if (tb_Matkhau.Text == "")
            {
                MessageBox.Show("Mật khẩu không được để trống", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                a = false;
            }
            else
            {
                ktraDn = dangnhap.kiemtraDangnhap(txtDN, txtMK);
                if (ktraDn == true)
                {
                    tennguoidung = dangnhap.Tennguoidung.ToString();
                    kt = true;
                    Properties.Settings.Default.tennguoidung = tennguoidung;
                    Properties.Settings.Default.Save();

                    Trangchu x = new Trangchu();
                    this.Hide();
                    x.ShowDialog();
                    this.Show();


                    if (cb_Nhomatkhau.Checked)
                    {
                        Properties.Settings.Default.tendangnhap1 = txtDN;
                        Properties.Settings.Default.Matkhau = txtMK;
                        Properties.Settings.Default.Save();
                    }
                    else
                    {
                        Properties.Settings.Default.tendangnhap1 = "";
                        Properties.Settings.Default.Matkhau = "";
                        Properties.Settings.Default.Save();
                    }
                }
                else
                {
                    lb_thongbao.Text = "Sai tài khoản hoặc mật khẩu kiểm tra lại";
                }
            }
        }
        public bool ktrclick()
        {
            return kt;
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            tb_Tendangnhap.Text = Properties.Settings.Default.tendangnhap1;
            tb_Matkhau.Text = Properties.Settings.Default.Matkhau;
        }

        private void lb_Quenmatkhau_Click(object sender, EventArgs e)
        {
            Quenmatkhau quenmatkhau = new Quenmatkhau();
            quenmatkhau.Show();
        }

        private void lb_thoat_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cb_Nhomatkhau_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

    }
}
