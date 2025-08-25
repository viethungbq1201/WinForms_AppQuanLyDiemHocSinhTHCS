using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Btl_hsk_Quanlydiemhocsinh.Acc_admin
{
    public partial class Thongtinchitiet : Form
    {
        Connectionstring.connect connect = new Connectionstring.connect();
        public string tennguoidung;
        public string Tennguoidung
        {
            get { return tennguoidung; }
            set { tennguoidung = value; }
        }

        public Thongtinchitiet()
        {
            InitializeComponent();
            LoadDepartmentsIntoComboBox();
            Load_Data();
        }

        private void Thongtinchitiet_Load(object sender, EventArgs e)
        {
            tennguoidung = Properties.Settings.Default.tennguoidung;
            string maGV = LayMaxTuTenNguoiDung(tennguoidung);
            if (!string.IsNullOrEmpty(maGV))
            {
                LayThongTinGiaoVien(maGV);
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

        public void LayThongTinGiaoVien(string maGV)
        {
            string query = "SELECT G.*, MH.TenMonHoc FROM Giaovien G JOIN Monhoc MH ON G.Mamon = MH.Mamon WHERE G.MaGV = @MaGV; ";

            try
            {
                using (SqlConnection cnn = connect.Connect())
                {
                    using (SqlCommand cmd = cnn.CreateCommand())
                    {
                        cmd.CommandText = query;
                        cmd.Parameters.AddWithValue("@MaGV", maGV);

                        cnn.Open();
                        SqlDataReader reader = cmd.ExecuteReader();
                        if (reader.Read())
                        {
                            // Lấy thông tin từ cơ sở dữ liệu và gán vào các ô dữ liệu tương ứng
                            tb_magv.Text = reader["MaGV"].ToString();
                            tb_tengv.Text = reader["TenGV"].ToString();
                            string gioiTinh = reader["Gioitinh"].ToString();
                            if (gioiTinh == "Nam")
                            {
                                rd_nam.Checked = true;
                            }
                            else if (gioiTinh == "Nữ")
                            {
                                rd_nu.Checked = true;
                            }
                            if (!reader.IsDBNull(reader.GetOrdinal("Ngaysinh")))
                            {
                                dt_ngaysinh.Text = reader.GetDateTime(reader.GetOrdinal("Ngaysinh")).ToString();
                            }

                            tb_diachi.Text = reader["Diachi"].ToString();
                            tb_sdt.Text = reader["Sodt"].ToString();
                            tb_mon.Text = reader["TenMonHoc"].ToString();
                            // Gán các thông tin khác tương tự
                        }
                        else
                        {
                            MessageBox.Show("Không tìm thấy thông tin giáo viên.");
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
                        string query = "SELECT DISTINCT Manam FROM Namhoc";
                        SqlCommand command = new SqlCommand(query, cnn);

                        SqlDataReader reader = command.ExecuteReader();
                        while (reader.Read())
                        {
                            cb_namhoc.Items.Add(reader["Manam"].ToString());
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
                    string query = "UPDATE Giaovien SET TenGV = @TenGV, Gioitinh = @Gioitinh, " +
                        "Ngaysinh = @Ngaysinh, Diachi = @Diachi, Sodt = @Sodt Where MaGV = @MaGV; ";

                    SqlCommand cmd = new SqlCommand(query, cnn);
                    cmd.Parameters.AddWithValue("@MaGV", tb_magv.Text);
                    cmd.Parameters.AddWithValue("@TenGV", tb_tengv.Text);
                    cmd.Parameters.AddWithValue("@Gioitinh", rd_nam.Checked ? "Nam" : "Nữ");
                    cmd.Parameters.AddWithValue("@Ngaysinh", dt_ngaysinh.Value.Date);
                    cmd.Parameters.AddWithValue("@Diachi", tb_diachi.Text);
                    cmd.Parameters.AddWithValue("@Sodt", tb_sdt.Text);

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
            string max = LayMaxTuTenNguoiDung(tennguoidung);
            try
            {
                using (SqlConnection cnn = connect.Connect())
                {
                    cnn.Open();
                    using (SqlCommand cmd = new SqlCommand("Tim_lophoc2", cnn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@MaGV", max);

                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        DataTable dataTable = new DataTable();
                        adapter.Fill(dataTable);

                        // Xóa dữ liệu cũ trong DataGridView trước khi tải mới
                        dataGridView1.DataSource = null;

                        // Gán DataTable làm nguồn dữ liệu cho DataGridView
                        dataGridView1.DataSource = dataTable;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
        private void Load_listview()
        {
            using (SqlConnection cnn = connect.Connect())
            {
                cnn.Open();
                using (SqlCommand cmd = new SqlCommand("Tim_lophoc3", cnn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@MaGV", tb_magv.Text);
                    cmd.Parameters.AddWithValue("@Manam", cb_namhoc.SelectedItem.ToString());

                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);

                    // Xóa dữ liệu cũ trong DataGridView trước khi tải mới
                    dataGridView1.DataSource = null;

                    // Gán DataTable làm nguồn dữ liệu cho DataGridView
                    dataGridView1.DataSource = dataTable;
                }
                cnn.Close();
            }
        }

        private void cb_namhoc_SelectedIndexChanged(object sender, EventArgs e)
        {
            Load_listview();
        }
    }
}
