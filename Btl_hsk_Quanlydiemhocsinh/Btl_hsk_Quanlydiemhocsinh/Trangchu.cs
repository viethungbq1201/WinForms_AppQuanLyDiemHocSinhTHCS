using Btl_hsk_Quanlydiemhocsinh.Acc_admin;
using Btl_hsk_Quanlydiemhocsinh.Acc_hocsinh;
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
    public partial class Trangchu : Form
    {
        public string tennguoidung;
        
        public string Tennguoidung
        {
            get { return tennguoidung; }
            set { tennguoidung = value; }
        }
        itemTrangchu amation1 = new itemTrangchu();
        Thongtintaikhoan Formtk = new Thongtintaikhoan();
        Giaovien FormGV = new Giaovien();
        Monhoc FormMh = new Monhoc();
        Lophoc Formlop = new Lophoc();
        Hocsinh Formhs = new Hocsinh();
        Diem Formdiem = new Diem();
        Thi FormThi = new Thi();

        Thongtinchitiet Formchitiet = new Thongtinchitiet();
        Thongtin_hs Form_cannhan_hs = new Thongtin_hs();

        Xulydulieu.Xulydangnhap.Dangnhap xldn = new Xulydulieu.Xulydangnhap.Dangnhap();
        public Trangchu()
        {
            InitializeComponent();
        }
        
        private void TrangchuToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Formtk.Hide();
            amation1.Hide();
            FormGV.Hide();
            FormMh.Hide();
            Formlop.Hide();
            Formdiem.Hide();
            Formhs.Hide();
            Formchitiet.Hide();
            Form_cannhan_hs.Hide();

            amation1.TopLevel = false;
            panel1.Controls.Add(amation1);
            amation1.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            amation1.Show();

            FormThi.TopLevel = false;
            panel1.Controls.Add(FormThi);
            FormThi.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            FormThi.Show();
        }

        public void Trangchu_Load(object sender, EventArgs e)
        {
            amation1.TopLevel = false;
            panel1.Controls.Add(amation1);
            amation1.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            amation1.Show();
            lb_tennguoi.Visible = true;
            tennguoidung = Properties.Settings.Default.tennguoidung;
            lb_tennguoi.Text = tennguoidung;
            DateTime Hientai = DateTime.Now;
            lb_ngay.Text = Hientai.ToString("dd-MM-yyyy");
            int ltk = Properties.Settings.Default.loaitaikhoan;
            if(ltk == 1)
            {
                GiaovienToolStripMenuItem.Enabled = false;
                LophocToolStripMenuItem.Enabled = false;
                MonhocToolStripMenuItem.Enabled = false;
            }
            else if (ltk == 2)
            {
                GiaovienToolStripMenuItem.Enabled = false;
                LophocToolStripMenuItem.Enabled = false;
                MonhocToolStripMenuItem.Enabled = false;
                HocsinhToolStripMenuItem.Enabled = false;
                DiemToolStripMenuItem.Enabled = false;
            }


        }

        private void DangxuatToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ThongtinToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Formtk.Hide();
            amation1.Hide();
            FormGV.Hide();
            FormMh.Hide();
            Formlop.Hide();
            Formdiem.Hide();
            Formhs.Hide();
            Formchitiet.Hide();
            Form_cannhan_hs.Hide();

            FormGV.Hide();
            Formtk.TopLevel = false;
            panel1.Controls.Add(Formtk);
            Formtk.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            Formtk.Show();
        }

        private void GiaovienToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Formtk.Hide();
            amation1.Hide();
            FormGV.Hide();
            FormMh.Hide();
            Formlop.Hide();
            Formdiem.Hide();
            Formhs.Hide();
            Formchitiet.Hide();
            Form_cannhan_hs.Hide();

            FormGV.TopLevel = false;
            panel1.Controls.Add(FormGV);
            FormGV.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            FormGV.Show();
        }

        private void MonhocToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Formtk.Hide();
            amation1.Hide();
            FormGV.Hide();
            FormMh.Hide();
            Formlop.Hide();
            Formdiem.Hide();
            Formhs.Hide();
            Formchitiet.Hide();
            Form_cannhan_hs.Hide();

            FormMh.TopLevel = false;
            panel1.Controls.Add(FormMh);
            FormMh.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            FormMh.Show();
        }

        private void LophocToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Formtk.Hide();
            amation1.Hide();
            FormGV.Hide();
            FormMh.Hide();
            Formlop.Hide();
            Formdiem.Hide();
            Formhs.Hide();
            Formchitiet.Hide();
            Form_cannhan_hs.Hide();

            Formlop.TopLevel = false;
            panel1.Controls.Add(Formlop);
            Formlop.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            Formlop.Show();
        }

        private void HocsinhToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Formtk.Hide();
            amation1.Hide();
            FormGV.Hide();
            FormMh.Hide();
            Formlop.Hide();
            Formdiem.Hide();
            Formhs.Hide();
            Formchitiet.Hide();
            Form_cannhan_hs.Hide();

            Formhs.TopLevel = false;
            panel1.Controls.Add(Formhs);
            Formhs.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            Formhs.Show();
        }

        private void DiemToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Formtk.Hide();
            amation1.Hide();
            FormGV.Hide();
            FormMh.Hide();
            Formlop.Hide();
            Formdiem.Hide();
            Formhs.Hide();
            Formchitiet.Hide();
            Form_cannhan_hs.Hide();

            Formdiem.TopLevel = false;
            panel1.Controls.Add(Formdiem);
            Formdiem.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            Formdiem.Show();
        }

        private void QuatrinhToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //// Tạo một đối tượng thongtintaikhoan
            //thongtintaikhoan thongTinTaiKhoan = new thongtintaikhoan();

            //// Gọi phương thức để tải thông tin từ cơ sở dữ liệu
            //thongTinTaiKhoan.loadthongtin("tennguoidung");

            //// Lấy giá trị của thuộc tính maxx
            //string max = thongTinTaiKhoan.GetMaxx();

            int ltk = Properties.Settings.Default.loaitaikhoan;
            if (ltk == 2)
            {
                Formtk.Hide();
                amation1.Hide();
                FormGV.Hide();
                FormMh.Hide();
                Formlop.Hide();
                Formdiem.Hide();
                Formhs.Hide();
                Formchitiet.Hide();
                Form_cannhan_hs.Hide();

                //Form_cannhan_hs.MaxValue = max; // hoặc sử dụng phương thức SetMaxValue(max);
                Form_cannhan_hs.TopLevel = false;
                panel1.Controls.Add(Form_cannhan_hs);
                Form_cannhan_hs.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
                Form_cannhan_hs.Show();
            }
            else
            {
                Formtk.Hide();
                amation1.Hide();
                FormGV.Hide();
                FormMh.Hide();
                Formlop.Hide();
                Formdiem.Hide();
                Formhs.Hide();
                Formchitiet.Hide();
                Form_cannhan_hs.Hide();

                //Formchitiet.MaxValue = max; // hoặc sử dụng phương thức SetMaxValue(max);
                Formchitiet.TopLevel = false;
                panel1.Controls.Add(Formchitiet);
                Formchitiet.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
                Formchitiet.Show();
            }
        }
    }
}