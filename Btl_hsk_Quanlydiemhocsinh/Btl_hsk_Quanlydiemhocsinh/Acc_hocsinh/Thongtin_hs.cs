using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Btl_hsk_Quanlydiemhocsinh.Acc_hocsinh
{
    public partial class Thongtin_hs : Form
    {
        Connectionstring.connect connect = new Connectionstring.connect();
        public string tennguoidung;
        public string Tennguoidung
        {
            get { return tennguoidung; }
            set { tennguoidung = value; }
        }
        public Thongtin_hs()
        {
            InitializeComponent();
            LoadDepartmentsIntoComboBox();
            Load_Data();

            btn_chitiet.Enabled = false;
        }
        private void Thongtin_hs_Load(object sender, EventArgs e)
        {
            tennguoidung = Properties.Settings.Default.tennguoidung;
            string maHS = LayMaxTuTenNguoiDung(tennguoidung);
            if (!string.IsNullOrEmpty(maHS))
            {
                LayThongTinHocSinh(maHS);
            }
            else
            {
                MessageBox.Show("Không tìm thấy thông tin tài khoản cho người dùng này.");
            }
        }
        public string LayMaxTuTenNguoiDung(string tenNguoiDung)
        {
            string max = "";
            string query = "SELECT Maxx FROM Taikhoan WHERE Tennguoidung = @Tennguoidung";

            try
            {
                using (SqlConnection cnn = connect.Connect())
                {
                    using (SqlCommand cmd = cnn.CreateCommand())
                    {
                        cmd.CommandText = query;
                        cmd.Parameters.AddWithValue("@Tennguoidung", tenNguoiDung);

                        cnn.Open();
                        object result = cmd.ExecuteScalar();
                        if (result != null)
                        {
                            max = result.ToString();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
            return max;
        }
       
        public void LayThongTinHocSinh(string maHS)
        {
            string query = "SELECT * FROM Hocsinh WHERE Mahs = @Mahs";

            try
            {
                using (SqlConnection cnn = connect.Connect())
                {
                    using (SqlCommand cmd = cnn.CreateCommand())
                    {
                        cmd.CommandText = query;
                        cmd.Parameters.AddWithValue("@Mahs", maHS);

                        cnn.Open();
                        SqlDataReader reader = cmd.ExecuteReader();
                        if (reader.Read())
                        {
                            // Lấy thông tin từ cơ sở dữ liệu và gán vào các ô dữ liệu tương ứng
                            // Ví dụ:
                            tb_mahs.Text = reader["Mahs"].ToString();
                            tb_tenhs.Text = reader["Tenhs"].ToString();
                            dt_ngaysinh.Text = ((DateTime)reader["Ngaysinh"]).ToString("dd/MM/yyyy");

                            string gioiTinh = reader["Gioitinh"].ToString();
                            if (gioiTinh == "Nam")
                            {
                                rd_nam.Checked = true;
                            }
                            else if (gioiTinh == "Nữ")
                            {
                                rd_nu.Checked = true;
                            }
                            tb_diachi.Text = reader["Diachi"].ToString();
                            tb_dantoc.Text = reader["Dantoc"].ToString();
                            // Gán các thông tin khác tương tự
                        }
                        else
                        {
                            MessageBox.Show("Không tìm thấy thông tin học sinh.");
                        }
                        reader.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }
        private void LoadDepartmentsIntoComboBox()
        {
            try
            {
                // Sử dụng using để đảm bảo việc giải phóng tài nguyên sau khi sử dụng
                using (SqlConnection cnn = connect.Connect())
                {
                    using (SqlCommand cmd = cnn.CreateCommand())
                    {
                        cnn.Open();

                        //Load mã khối
                        string query = "SELECT DISTINCT Tennamhoc FROM Namhoc";
                        SqlCommand command = new SqlCommand(query, cnn);

                        SqlDataReader reader = command.ExecuteReader();
                        while (reader.Read())
                        {
                            cb_namhoc.Items.Add(reader["Tennamhoc"].ToString());
                        }
                        // Thêm giá trị mặc định vào ComboBox
                        cb_namhoc.Items.Insert(0, "Chọn năm học"); // Thay bằng giá trị mặc định mong muốn
                        // Chọn giá trị mặc định
                        cb_namhoc.SelectedIndex = 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btn_suatt_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection cnn = connect.Connect())
                {
                    cnn.Open();
                    string query = "UPDATE Hocsinh SET Tenhs = @Tenhs,Ngaysinh = @Ngaysinh, Gioitinh = @Gioitinh, Diachi = @Diachi, " +
                        "Dantoc = @Dantoc Where Mahs = @Mahs; ";

                    SqlCommand cmd = new SqlCommand(query, cnn);
                    cmd.Parameters.AddWithValue("@Mahs", tb_mahs.Text);
                    cmd.Parameters.AddWithValue("@Tenhs", tb_tenhs.Text);
                    cmd.Parameters.AddWithValue("@Ngaysinh", dt_ngaysinh.Value.Date);
                    cmd.Parameters.AddWithValue("@Gioitinh", rd_nam.Checked ? "Nam" : "Nữ");
                    cmd.Parameters.AddWithValue("@Diachi", tb_diachi.Text);
                    cmd.Parameters.AddWithValue("@Dantoc", tb_dantoc.Text);

                    int rowsAffected = cmd.ExecuteNonQuery();
                    // Kiểm tra rowsAffected và xử lý tùy thuộc vào giá trị của nó
                    if (rowsAffected > 0)
                    {
                        DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn thay đổi thông tin không!", "Thong bao", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                        if (result == DialogResult.Yes)
                            MessageBox.Show("Sửa thông tin thành công!");
                    }
                    else
                    {
                        MessageBox.Show("Không thể sửa bản ghi!");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Đã xảy ra lỗi: " + ex.Message);
            }
        }

        private void Load_Data()
        {
            tennguoidung = Properties.Settings.Default.tennguoidung;
            string maHS = LayMaxTuTenNguoiDung(tennguoidung);
            try
            {
                using (SqlConnection cnn = connect.Connect())
                {
                    cnn.Open();

                    string query = "select nh.Tennamhoc as[Tên năm học],lp.Tenlop as[Tên lớp]" +
                           "from Hocsinh_Lop l  " +
                           "join Lop lp on lp.Malop=l.Malop " +
                           "join Namhoc nh on nh.Manam=lp.Manam " +
                           "where l.Mahs = @maxx ";
                    using (SqlCommand cmd = new SqlCommand(query, cnn))
                    {
                        cmd.Parameters.AddWithValue("@maxx", maHS);

                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        DataTable dataTable = new DataTable();
                        adapter.Fill(dataTable);

                        dataGridView1.DataSource = dataTable;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
        

        private void cb_namhoc_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cb_namhoc.SelectedIndex != -1)
            {
                // Nếu có, cho phép người dùng nhấn nút "btn_chitiet"
                btn_chitiet.Enabled = true;

                string selectnam = cb_namhoc.SelectedItem.ToString();
                tennguoidung = Properties.Settings.Default.tennguoidung;
                string maHS = LayMaxTuTenNguoiDung(tennguoidung);
                try
                {
                    using (SqlConnection cnn = connect.Connect())
                    {
                        using (SqlCommand cmd = cnn.CreateCommand())
                        {
                            cnn.Open();

                            string query = "select nh.Tennamhoc as[Tên năm học],lp.Tenlop as[Tên lớp]" +
                                "from Hocsinh_Lop l  " +
                                "join Lop lp on lp.Malop=l.Malop " +
                                "join Namhoc nh on nh.Manam=lp.Manam " +
                                "where l.Mahs = @maxx " +
                                "and nh.Tennamhoc = @tnh";

                            SqlDataAdapter adapter = new SqlDataAdapter(query, cnn);

                            adapter.SelectCommand.Parameters.AddWithValue("@maxx", maHS);

                            adapter.SelectCommand.Parameters.AddWithValue("@tnh", selectnam);
                            DataTable dataTable = new DataTable();
                            adapter.Fill(dataTable);

                            dataGridView1.DataSource = dataTable;
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
            else
            {
                // Nếu không, vô hiệu hóa nút "btn_chitiet"
                btn_chitiet.Enabled = false;
            }
        }

        private void btn_chitiet_Click(object sender, EventArgs e)
        {
            tennguoidung = Properties.Settings.Default.tennguoidung;
            string masv = LayMaxTuTenNguoiDung(tennguoidung);
            string selectNam = cb_namhoc.SelectedItem.ToString();
            Diem_hs diemhs = new Diem_hs(masv, selectNam);
            diemhs.ShowDialog();
        }
    }
}



