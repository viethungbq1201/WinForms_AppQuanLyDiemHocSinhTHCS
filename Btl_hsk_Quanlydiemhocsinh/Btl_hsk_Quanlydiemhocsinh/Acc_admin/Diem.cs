using Btl_hsk_Quanlydiemhocsinh.Acc_admin.Report;
using Btl_hsk_Quanlydiemhocsinh.Connectionstring;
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
    public partial class Diem : Form
    {
        connect connect = new connect();
        public string tennguoidung;
        public string Tennguoidung
        {
            get { return tennguoidung; }
            set { tennguoidung = value; }
        }
        public Diem()
        {
            InitializeComponent();
            Load_Data();

            cb_namhoc.Visible = false;
            cb_hocky.Visible = false;
            cb_khoihoc.Visible = false;
            cb_monhoc.Visible = false;
            cb_lophoc.Visible = false;
            panel3.Visible = false;
            tb_xeploai.Visible = false;
            panel2.Visible = false;
            LoadDepartmentsIntoComboBoxNamHoc();
            LoadDepartmentsIntoComboBoxHocKy();
            LoadDepartmentsIntoComboBoxKhoi();
            LoadDepartmentsIntoComboBoxLopHoc();
            LoadDepartmentsIntoComboBoxMonHoc();
            LoadDepartmentsIntoComboBoxMaMon();
            LoadDepartmentsIntoComboBoxMaHocKy();
            LoadDepartmentsIntoComboBoxMaNamHoc();
            LoadDepartmentsIntoComboBoxMaLopHoc();
            LoadDepartmentsIntoComboBoxMaLoaiDiem();

            btn_update.Enabled = false;
            btn_del.Enabled = false;

        }

        private void Load_Data()
        {
            int ltk = Properties.Settings.Default.loaitaikhoan;
            if (ltk == 0)
            {
                try
                {
                    using (SqlConnection cnn = connect.Connect())
                    {
                        cnn.Open();
                        string query = "SELECT Diem.Mahs AS[Mã học sinh],Hocsinh.Tenhs AS[Tên học sinh]," +
                            "Monhoc.Tenmonhoc AS[Tên môn], Lop.Tenlop AS[Tên Lớp],Khoi.Tenkhoi AS[Tên khối], " +
                            "Hocky.Tenhocky AS[Tên học kỳ], Namhoc.Tennamhoc AS[Năm học], " +
                            "MAX(CASE WHEN Loaidiem.Maloai = 'LD01' THEN Diem.Diem ELSE 0 END) AS[Điểm miệng], " +
                            "MAX(CASE WHEN Loaidiem.Maloai = 'LD02' THEN Diem.Diem ELSE 0 END) AS[Điểm 15p], " +
                            "MAX(CASE WHEN Loaidiem.Maloai = 'LD03' THEN Diem.Diem ELSE 0 END) AS[Điểm 1 tiết], " +
                            "MAX(CASE WHEN Loaidiem.Maloai = 'LD04' THEN Diem.Diem ELSE 0 END) AS[Điểm thi], " +
                            "(MAX(CASE WHEN Loaidiem.Maloai = 'LD01' THEN Diem.Diem ELSE 0 END) * 1 + " +
                            "MAX(CASE WHEN Loaidiem.Maloai = 'LD02' THEN Diem.Diem ELSE 0 END) * 1 + " +
                            "MAX(CASE WHEN Loaidiem.Maloai = 'LD03' THEN Diem.Diem ELSE 0 END) * 2 + " +
                            "MAX(CASE WHEN Loaidiem.Maloai = 'LD04' THEN Diem.Diem ELSE 0 END) * 6) / 10 AS[Điểm trung bình], " +
                            "CASE " +
                            "WHEN(MAX(CASE WHEN Loaidiem.Maloai = 'LD01' THEN Diem.Diem ELSE 0 END) * 1 + " +
                            "MAX(CASE WHEN Loaidiem.Maloai = 'LD02' THEN Diem.Diem ELSE 0 END) * 1 + " +
                            "MAX(CASE WHEN Loaidiem.Maloai = 'LD03' THEN Diem.Diem ELSE 0 END) * 2 + " +
                            "MAX(CASE WHEN Loaidiem.Maloai = 'LD04' THEN Diem.Diem ELSE 0 END) * 6) / 10 >= 8 THEN N'Giỏi' " +
                            "WHEN(MAX(CASE WHEN Loaidiem.Maloai = 'LD01' THEN Diem.Diem ELSE 0 END) * 1 + " +
                            "MAX(CASE WHEN Loaidiem.Maloai = 'LD02' THEN Diem.Diem ELSE 0 END) * 1 + " +
                            "MAX(CASE WHEN Loaidiem.Maloai = 'LD03' THEN Diem.Diem ELSE 0 END) * 2 + " +
                            "MAX(CASE WHEN Loaidiem.Maloai = 'LD04' THEN Diem.Diem ELSE 0 END) * 6) / 10 >= 7 THEN N'Khá' " +
                            "WHEN(MAX(CASE WHEN Loaidiem.Maloai = 'LD01' THEN Diem.Diem ELSE 0 END) * 1 + " +
                            "MAX(CASE WHEN Loaidiem.Maloai = 'LD02' THEN Diem.Diem ELSE 0 END) * 1 + " +
                            "MAX(CASE WHEN Loaidiem.Maloai = 'LD03' THEN Diem.Diem ELSE 0 END) * 2 + " +
                            "MAX(CASE WHEN Loaidiem.Maloai = 'LD04' THEN Diem.Diem ELSE 0 END) * 6) / 10 >= 5 THEN N'Trung bình' " +
                            "ELSE N'Yếu' END AS[Xếp loại] FROM Diem " +
                            "INNER JOIN Hocsinh ON Diem.Mahs = Hocsinh.Mahs " +
                            "INNER JOIN Lop ON Diem.Malop = Lop.Malop " +
                            "INNER JOIN Namhoc ON Diem.Manam = Namhoc.Manam " +
                            "INNER JOIN Monhoc ON Diem.Mamon = Monhoc.Mamon " +
                            "INNER JOIN Hocky ON Diem.Mahocky = Hocky.Mahocky " +
                            "INNER JOIN Khoi ON Lop.Makhoi = Khoi.Makhoi INNER JOIN " +
                            "Loaidiem ON Diem.Maloai = Loaidiem.Maloai " +
                            "GROUP BY " +
                            "Diem.Mahs, " +
                            "Hocsinh.Tenhs, " +
                            "Monhoc.Tenmonhoc, " +
                            "Lop.Tenlop, " +
                            "Khoi.Tenkhoi, " +
                            "Hocky.Tenhocky, " +
                            "Namhoc.Tennamhoc; ";

                        SqlCommand cmd = new SqlCommand(query, cnn);

                        // Sử dụng SqlDataAdapter để thực thi truy vấn và lấy dữ liệu từ cơ sở dữ liệu
                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);

                        // Tạo một DataTable để chứa dữ liệu từ SqlDataAdapter
                        DataTable dataTable = new DataTable();

                        // Đổ dữ liệu từ SqlDataAdapter vào DataTable
                        adapter.Fill(dataTable);

                        // Gán DataTable làm nguồn dữ liệu cho DataGridView
                        dataGridView1.DataSource = dataTable;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
            else
            {
                tennguoidung = Properties.Settings.Default.tennguoidung;
                string max = LayMaxTuTenNguoiDung(tennguoidung);
                try
                {
                    using (SqlConnection cnn = connect.Connect())
                    {
                        cnn.Open();
                        string query = "SELECT Diem.Mahs AS [Mã học sinh], Hocsinh.Tenhs AS [Tên học sinh]," +
                            " Monhoc.Tenmonhoc AS [Tên môn], Lop.Tenlop AS [Tên Lớp], Khoi.Tenkhoi AS [Tên khối], " +
                            " Hocky.Tenhocky AS [Tên học kỳ], Namhoc.Tennamhoc AS [Năm học], " +
                            " MAX(CASE WHEN Loaidiem.Maloai = 'LD01' THEN Diem.Diem ELSE 0 END) AS [Điểm miệng], " +
                            " MAX(CASE WHEN Loaidiem.Maloai = 'LD02' THEN Diem.Diem ELSE 0 END) AS [Điểm 15p], " +
                            " MAX(CASE WHEN Loaidiem.Maloai = 'LD03' THEN Diem.Diem ELSE 0 END) AS [Điểm 1 tiết], " +
                            " MAX(CASE WHEN Loaidiem.Maloai = 'LD04' THEN Diem.Diem ELSE 0 END) AS [Điểm thi], " +
                            " (MAX(CASE WHEN Loaidiem.Maloai = 'LD01' THEN Diem.Diem ELSE 0 END) * 1 + " +
                            " MAX(CASE WHEN Loaidiem.Maloai = 'LD02' THEN Diem.Diem ELSE 0 END) * 1 + " +
                            " MAX(CASE WHEN Loaidiem.Maloai = 'LD03' THEN Diem.Diem ELSE 0 END) * 2 + " +
                            " MAX(CASE WHEN Loaidiem.Maloai = 'LD04' THEN Diem.Diem ELSE 0 END) * 6) / 10 AS [Điểm trung bình], " +
                            " CASE " +
                            " WHEN (MAX(CASE WHEN Loaidiem.Maloai = 'LD01' THEN Diem.Diem ELSE 0 END) * 1 + " +
                            " MAX(CASE WHEN Loaidiem.Maloai = 'LD02' THEN Diem.Diem ELSE 0 END) * 1 + " +
                            " MAX(CASE WHEN Loaidiem.Maloai = 'LD03' THEN Diem.Diem ELSE 0 END) * 2 + " +
                            " MAX(CASE WHEN Loaidiem.Maloai = 'LD04' THEN Diem.Diem ELSE 0 END) * 6) / 10 >= 8 THEN N'Giỏi' " +
                            " WHEN (MAX(CASE WHEN Loaidiem.Maloai = 'LD01' THEN Diem.Diem ELSE 0 END) * 1 + " +
                            " MAX(CASE WHEN Loaidiem.Maloai = 'LD02' THEN Diem.Diem ELSE 0 END) * 1 + " +
                            " MAX(CASE WHEN Loaidiem.Maloai = 'LD03' THEN Diem.Diem ELSE 0 END) * 2 + " +
                            " MAX(CASE WHEN Loaidiem.Maloai = 'LD04' THEN Diem.Diem ELSE 0 END) * 6) / 10 >= 7 THEN N'Khá' " +
                            " WHEN (MAX(CASE WHEN Loaidiem.Maloai = 'LD01' THEN Diem.Diem ELSE 0 END) * 1 + " +
                            " MAX(CASE WHEN Loaidiem.Maloai = 'LD02' THEN Diem.Diem ELSE 0 END) * 1 + " +
                            " MAX(CASE WHEN Loaidiem.Maloai = 'LD03' THEN Diem.Diem ELSE 0 END) * 2 + " +
                            " MAX(CASE WHEN Loaidiem.Maloai = 'LD04' THEN Diem.Diem ELSE 0 END) * 6) / 10 >= 5 THEN N'Trung bình' " +
                            " ELSE N'Yếu' END AS [Xếp loại] " +
                            " FROM Diem " +
                            " INNER JOIN Hocsinh ON Diem.Mahs = Hocsinh.Mahs " +
                            " INNER JOIN Lop ON Diem.Malop = Lop.Malop " +
                            " INNER JOIN Namhoc ON Diem.Manam = Namhoc.Manam " +
                            " INNER JOIN Monhoc ON Diem.Mamon = Monhoc.Mamon " +
                            " INNER JOIN Hocky ON Diem.Mahocky = Hocky.Mahocky " +
                            " INNER JOIN Khoi ON Lop.Makhoi = Khoi.Makhoi INNER JOIN " +
                            " Loaidiem ON Diem.Maloai = Loaidiem.Maloai " +
                            " WHERE Lop.MaGV = @MaGV " + // Thêm điều kiện lọc theo MaGV trong bảng Lop
                            " GROUP BY " +
                            " Diem.Mahs, " +
                            " Hocsinh.Tenhs, " +
                            " Monhoc.Tenmonhoc, " +
                            " Lop.Tenlop, " +
                            " Khoi.Tenkhoi, " +
                            " Hocky.Tenhocky, " +
                            " Namhoc.Tennamhoc; ";

                        SqlCommand cmd = new SqlCommand(query, cnn);
                        cmd.Parameters.AddWithValue("@MaGV", max); // Thêm tham số max

                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        DataTable dataTable = new DataTable();
                        adapter.Fill(dataTable);

                        dataGridView1.DataSource = dataTable;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }

            }
        }

        public string LayMaxTuTenNguoiDung(string tenNguoiDung)
        {
            string max = null;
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

        //Nam hoc
        private void LoadDepartmentsIntoComboBoxNamHoc()
        {
            try
            {// Sử dụng using để đảm bảo việc giải phóng tài nguyên sau khi sử dụng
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
        //hoc ky
        private void LoadDepartmentsIntoComboBoxHocKy()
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
                        string query = "SELECT DISTINCT Tenhocky FROM Hocky";
                        SqlCommand command = new SqlCommand(query, cnn);

                        SqlDataReader reader = command.ExecuteReader();
                        while (reader.Read())
                        {
                            cb_hocky.Items.Add(reader["Tenhocky"].ToString());
                        }
                        // Thêm giá trị mặc định vào ComboBox
                        cb_hocky.Items.Insert(0, "Chọn học kỳ"); // Thay bằng giá trị mặc định mong muốn
                                                                 // Chọn giá trị mặc định
                        cb_hocky.SelectedIndex = 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
        //khoi hoc
        private void LoadDepartmentsIntoComboBoxKhoi()
        {
            try
            {
                // Sử dụng using để đảm bảo việc giải phóng tài nguyên sau khi sử dụng
                using (SqlConnection cnn = connect.Connect())
                {
                    using (SqlCommand cmd = cnn.CreateCommand())
                    {
                        cnn.Open();//Load mã khối
                        string query = "SELECT DISTINCT Tenkhoi FROM Khoi";
                        SqlCommand command = new SqlCommand(query, cnn);

                        SqlDataReader reader = command.ExecuteReader();
                        while (reader.Read())
                        {
                            cb_khoihoc.Items.Add(reader["Tenkhoi"].ToString());
                        }
                        // Thêm giá trị mặc định vào ComboBox
                        cb_khoihoc.Items.Insert(0, "Chọn khối học"); // Thay bằng giá trị mặc định mong muốn
                                                                     // Chọn giá trị mặc định
                        cb_khoihoc.SelectedIndex = 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
        //lop hoc
        private void LoadDepartmentsIntoComboBoxLopHoc()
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
                        string query = "SELECT DISTINCT Tenlop FROM Lop";
                        SqlCommand command = new SqlCommand(query, cnn);

                        SqlDataReader reader = command.ExecuteReader();
                        while (reader.Read())
                        {
                            cb_lophoc.Items.Add(reader["Tenlop"].ToString());
                        }
                        // Thêm giá trị mặc định vào ComboBox
                        cb_lophoc.Items.Insert(0, "Chọn lớp học"); // Thay bằng giá trị mặc định mong muốn
                                                                   // Chọn giá trị mặc định
                        cb_lophoc.SelectedIndex = 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }

        }

        //mon hoc
        private void LoadDepartmentsIntoComboBoxMonHoc()
        {
            try
            {
                // Sử dụng using để đảm bảo việc giải phóng tài nguyên sau khi sử dụng
                using (SqlConnection cnn = connect.Connect())
                {
                    using (SqlCommand cmd = cnn.CreateCommand())
                    {
                        cnn.Open();

                        //Load môn học
                        string query = "SELECT DISTINCT Tenmonhoc FROM Monhoc";
                        SqlCommand command = new SqlCommand(query, cnn);

                        SqlDataReader reader = command.ExecuteReader();
                        while (reader.Read())
                        {
                            cb_monhoc.Items.Add(reader["Tenmonhoc"].ToString());
                        }
                        // Thêm giá trị mặc định vào ComboBox
                        cb_monhoc.Items.Insert(0, "Chọn môn học"); // Thay bằng giá trị mặc định mong muốn
                                                                   // Chọn giá trị mặc định
                        cb_monhoc.SelectedIndex = 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }


        private void btn_xacnhan_Click(object sender, EventArgs e)
        {
            bool search_namhoc = cbnamhoc.Checked;
            bool search_kyhoc = cbhocky.Checked;
            bool search_khoihoc = cbkhoihoc.Checked;
            bool search_lophoc = cblophoc.Checked;
            bool search_monhoc = cbmonhoc.Checked;
            bool search_diemTB = cb_diemTB.Checked;
            bool search_xeploai = cb_xeploai.Checked;
            int ltk = Properties.Settings.Default.loaitaikhoan;
            tennguoidung = Properties.Settings.Default.tennguoidung;
            string max = LayMaxTuTenNguoiDung(tennguoidung);
            try
            {
                using (SqlConnection cnn = connect.Connect())
                {
                    using (SqlCommand cmd = cnn.CreateCommand())
                    {
                        cnn.Open();
                        string query = "SELECT Diem.Mahs AS[Mã học sinh],Hocsinh.Tenhs AS[Tên học sinh], " +
                        "Monhoc.Tenmonhoc AS[Tên môn], Lop.Tenlop AS[Tên Lớp],Khoi.Tenkhoi AS[Tên khối], " +
                        "Hocky.Tenhocky AS[Tên học kỳ], Namhoc.Tennamhoc AS[Năm học], " +
                        "MAX(CASE WHEN Loaidiem.Maloai = 'LD01' THEN Diem.Diem ELSE 0 END) AS[Điểm miệng], " +
                        "MAX(CASE WHEN Loaidiem.Maloai = 'LD02' THEN Diem.Diem ELSE 0 END) AS[Điểm 15p], " +
                        "MAX(CASE WHEN Loaidiem.Maloai = 'LD03' THEN Diem.Diem ELSE 0 END) AS[Điểm 1 tiết], " +
                        "MAX(CASE WHEN Loaidiem.Maloai = 'LD04' THEN Diem.Diem ELSE 0 END) AS[Điểm thi], " +
                        "(MAX(CASE WHEN Loaidiem.Maloai = 'LD01' THEN Diem.Diem ELSE 0 END) * 1 + " +
                        "MAX(CASE WHEN Loaidiem.Maloai = 'LD02' THEN Diem.Diem ELSE 0 END) * 1 + " +
                        "MAX(CASE WHEN Loaidiem.Maloai = 'LD03' THEN Diem.Diem ELSE 0 END) * 2 + " +
                        "MAX(CASE WHEN Loaidiem.Maloai = 'LD04' THEN Diem.Diem ELSE 0 END) * 6) / 10 AS[Điểm trung bình], " +
                        "CASE " +
                        "WHEN(MAX(CASE WHEN Loaidiem.Maloai = 'LD01' THEN Diem.Diem ELSE 0 END) * 1 + " +
                        "MAX(CASE WHEN Loaidiem.Maloai = 'LD02' THEN Diem.Diem ELSE 0 END) * 1 + " +
                        "MAX(CASE WHEN Loaidiem.Maloai = 'LD03' THEN Diem.Diem ELSE 0 END) * 2 + " +
                        "MAX(CASE WHEN Loaidiem.Maloai = 'LD04' THEN Diem.Diem ELSE 0 END) * 6) / 10 >= 8 THEN N'Giỏi' " +
                        "WHEN(MAX(CASE WHEN Loaidiem.Maloai = 'LD01' THEN Diem.Diem ELSE 0 END) * 1 + " +
                        "MAX(CASE WHEN Loaidiem.Maloai = 'LD02' THEN Diem.Diem ELSE 0 END) * 1 + " +
                        "MAX(CASE WHEN Loaidiem.Maloai = 'LD03' THEN Diem.Diem ELSE 0 END) * 2 + " +
                        "MAX(CASE WHEN Loaidiem.Maloai = 'LD04' THEN Diem.Diem ELSE 0 END) * 6) / 10 >= 7 THEN N'Khá' " +
                        "WHEN(MAX(CASE WHEN Loaidiem.Maloai = 'LD01' THEN Diem.Diem ELSE 0 END) * 1 + " +
                        "MAX(CASE WHEN Loaidiem.Maloai = 'LD02' THEN Diem.Diem ELSE 0 END) * 1 + " +
                        "MAX(CASE WHEN Loaidiem.Maloai = 'LD03' THEN Diem.Diem ELSE 0 END) * 2 + " +
                        "MAX(CASE WHEN Loaidiem.Maloai = 'LD04' THEN Diem.Diem ELSE 0 END) * 6) / 10 >= 5 THEN N'Trung bình' " +
                        "ELSE N'Yếu' END AS[Xếp loại] FROM Diem " +
                        "INNER JOIN Hocsinh ON Diem.Mahs = Hocsinh.Mahs " +
                        "INNER JOIN Lop ON Diem.Malop = Lop.Malop " +
                        "INNER JOIN Namhoc ON Diem.Manam = Namhoc.Manam " +
                        "INNER JOIN Monhoc ON Diem.Mamon = Monhoc.Mamon " +
                        "INNER JOIN Hocky ON Diem.Mahocky = Hocky.Mahocky " +
                        "INNER JOIN Khoi ON Lop.Makhoi = Khoi.Makhoi INNER JOIN " +
                        "Loaidiem ON Diem.Maloai =  Loaidiem.Maloai " +
                        "WHERE 1=1 "; // Điều kiện mặc định

                        if (ltk == 1)
                        {
                            query += " AND Lop.MaGV = @MaGV";
                            cmd.Parameters.AddWithValue("@MaGV", max);
                        }

                        if (search_kyhoc && cb_hocky.SelectedIndex > 0)
                        {
                            query += " AND Hocky.Tenhocky = @Tenhocky";
                            cmd.Parameters.AddWithValue("@Tenhocky", cb_hocky.Text);
                        }

                        if (search_khoihoc && cb_khoihoc.SelectedIndex > 0)
                        {
                            query += " AND Khoi.Tenkhoi = @Khoi";
                            cmd.Parameters.AddWithValue("@Khoi", cb_khoihoc.Text);
                        }

                        if (search_lophoc && cb_lophoc.SelectedIndex > 0) // Thêm điều kiện kiểm tra ComboBox đã chọn giá trị
                        {
                            query += " AND Lop.Tenlop = @Tenlop";
                            cmd.Parameters.AddWithValue("@Tenlop", cb_lophoc.Text);
                        }

                        if (search_monhoc && cb_monhoc.SelectedIndex > 0) // Thêm điều kiện kiểm tra ComboBox đã chọn giá trị
                        {
                            query += " AND Monhoc.Tenmonhoc = @Tenmonhoc";
                            cmd.Parameters.AddWithValue("@Tenmonhoc", cb_monhoc.Text);
                        }

                        if (search_namhoc && cb_namhoc.SelectedIndex > 0) // Thêm điều kiện kiểm tra ComboBox đã chọn giá trị
                        {
                            query += " AND Namhoc.Tennamhoc = @Tennamhoc";
                            cmd.Parameters.AddWithValue("@Tennamhoc", cb_namhoc.Text);
                        }

                        query += " GROUP BY " +
                         "Diem.Mahs, " +
                         "Hocsinh.Tenhs, " +
                         "Monhoc.Tenmonhoc, " +
                         "Lop.Tenlop, " +
                         "Khoi.Tenkhoi, " +
                         "Hocky.Tenhocky, " +
                         "Namhoc.Tennamhoc";

                        //query += " HAVING ";

                        //if (search_diemTB)
                        //{
                        //    if (float.TryParse(tb_diemmin.Text, out float diem_a) && float.TryParse(tb_diemmax.Text, out float diem_b))
                        //    {
                        //        if (diem_a < diem_b)
                        //        {
                        //            query += "((MAX(CASE WHEN Loaidiem.Maloai = 'LD01' THEN Diem.Diem ELSE 0 END) * 1 + " +
                        //                     "MAX(CASE WHEN Loaidiem.Maloai = 'LD02' THEN Diem.Diem ELSE 0 END) * 1 + " +
                        //                     "MAX(CASE WHEN Loaidiem.Maloai = 'LD03' THEN Diem.Diem ELSE 0 END) * 2 + " +
                        //                     "MAX(CASE WHEN Loaidiem.Maloai = 'LD04' THEN Diem.Diem ELSE 0 END) * 6) / 10 >= @DiemTB_a " +
                        //                     "AND (MAX(CASE WHEN Loaidiem.Maloai = 'LD01' THEN Diem.Diem ELSE 0 END) * 1 + " +
                        //                     "MAX(CASE WHEN Loaidiem.Maloai = 'LD02' THEN Diem.Diem ELSE 0 END) * 1 + " +
                        //                     "MAX(CASE WHEN Loaidiem.Maloai = 'LD03' THEN Diem.Diem ELSE 0 END) * 2 + " +
                        //                     "MAX(CASE WHEN Loaidiem.Maloai = 'LD04' THEN Diem.Diem ELSE 0 END) * 6) / 10 <= @DiemTB_b";
                        //            cmd.Parameters.AddWithValue("@DiemTB_a", diem_a);
                        //            cmd.Parameters.AddWithValue("@DiemTB_b", diem_b);
                        //        }
                        //        else
                        //        {
                        //            MessageBox.Show("Giá trị a phải nhỏ hơn giá trị b.");
                        //            return;
                        //        }
                        //    }
                        //    else
                        //    {
                        //        MessageBox.Show("Giá trị a hoặc b không hợp lệ.");
                        //        return;
                        //    }
                        //}

                        //if (search_xeploai)
                        //{
                        //    if (search_diemTB)
                        //    {
                        //        query += " AND ";
                        //    }
                        //    query += "WHEN((MAX(CASE WHEN Loaidiem.Maloai = 'LD01' THEN Diem.Diem ELSE 0 END) * 1 + " +
                        //             "MAX(CASE WHEN Loaidiem.Maloai = 'LD02' THEN Diem.Diem ELSE 0 END) * 1 + " +
                        //             "MAX(CASE WHEN Loaidiem.Maloai = 'LD03' THEN Diem.Diem ELSE 0 END) * 2 + " +
                        //             "MAX(CASE WHEN Loaidiem.Maloai = 'LD04' THEN Diem.Diem ELSE 0 END) * 6) / 10 >= 8 THEN N'Giỏi' " +
                        //             "WHEN((MAX(CASE WHEN Loaidiem.Maloai = 'LD01' THEN Diem.Diem ELSE 0 END) * 1 + " +
                        //             "MAX(CASE WHEN Loaidiem.Maloai = 'LD02' THEN Diem.Diem ELSE 0 END) * 1 + " +
                        //             "MAX(CASE WHEN Loaidiem.Maloai = 'LD03' THEN Diem.Diem ELSE 0 END) * 2 + " +
                        //             "MAX(CASE WHEN Loaidiem.Maloai = 'LD04' THEN Diem.Diem ELSE 0 END) * 6) / 10 >= 7 THEN N'Khá' " +
                        //             "WHEN((MAX(CASE WHEN Loaidiem.Maloai = 'LD01' THEN Diem.Diem ELSE 0 END) * 1 + " +
                        //             "MAX(CASE WHEN Loaidiem.Maloai = 'LD02' THEN Diem.Diem ELSE 0 END) * 1 + " +
                        //             "MAX(CASE WHEN Loaidiem.Maloai = 'LD03' THEN Diem.Diem ELSE 0 END) * 2 + " +
                        //             "MAX(CASE WHEN Loaidiem.Maloai = 'LD04' THEN Diem.Diem ELSE 0 END) * 6) / 10 >= 5 THEN N'Trung bình' " +
                        //             "ELSE N'Yếu' END) = @XepLoai";
                        //    cmd.Parameters.AddWithValue("@XepLoai", tb_xeploai.Text);
                        //}

                        cmd.CommandText = query;
                        SqlDataAdapter adapter1 = new SqlDataAdapter(cmd);
                        DataTable dataTable1 = new DataTable();
                        adapter1.Fill(dataTable1);

                        if (dataTable1.Rows.Count > 0)
                        {
                            dataGridView1.DataSource = dataTable1;
                        }
                        else
                        {
                            MessageBox.Show("Không tìm thấy dữ liệu phù hợp.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }

        }

        private void cbnamhoc_CheckedChanged(object sender, EventArgs e)
        {
            // Kiểm tra xem CheckBox đã được chọn hay không
            if (cbnamhoc.Checked)
            {
                // Nếu CheckBox đã được chọn, hiển thị lại TextBox
                cb_namhoc.Visible = true;
            }
            else
            {
                // Nếu CheckBox không được chọn, ẩn TextBox
                cb_namhoc.Visible = false;
            }
        }

        private void cbhocky_CheckedChanged(object sender, EventArgs e)
        {
            // Kiểm tra xem CheckBox đã được chọn hay không
            if (cbhocky.Checked)
            {
                // Nếu CheckBox đã được chọn, hiển thị lại TextBox
                cb_hocky.Visible = true;
            }
            else
            {
                // Nếu CheckBox không được chọn, ẩn TextBox
                cb_hocky.Visible = false;
            }
        }

        private void cbkhoihoc_CheckedChanged(object sender, EventArgs e)
        {
            // Kiểm tra xem CheckBox đã được chọn hay không
            if (cbkhoihoc.Checked)
            {
                // Nếu CheckBox đã được chọn, hiển thị lại TextBox
                cb_khoihoc.Visible = true;
            }
            else
            {
                // Nếu CheckBox không được chọn, ẩn TextBox
                cb_khoihoc.Visible = false;
            }
        }

        private void cblophoc_CheckedChanged(object sender, EventArgs e)
        {
            // Kiểm tra xem CheckBox đã được chọn hay không
            if (cblophoc.Checked)
            {
                // Nếu CheckBox đã được chọn, hiển thị lại TextBox
                cb_lophoc.Visible = true;
            }
            else
            {
                // Nếu CheckBox không được chọn, ẩn TextBox
                cb_lophoc.Visible = false;
            }
        }

        private void cbmonhoc_CheckedChanged(object sender, EventArgs e)
        {
            // Kiểm tra xem CheckBox đã được chọn hay không
            if (cbmonhoc.Checked)
            {
                // Nếu CheckBox đã được chọn, hiển thị lại TextBox
                cb_monhoc.Visible = true;
            }
            else
            {
                // Nếu CheckBox không được chọn, ẩn TextBox
                cb_monhoc.Visible = false;
            }
        }

        private void Diem_Load(object sender, EventArgs e)
        {

        }
        private void btn_chucnang_Click(object sender, EventArgs e)
        {
            panel2.Visible = true;
        }
        private void btn_baocao1_Click(object sender, EventArgs e)
        {
            CrystalReport1_locdiem rt_locdiem = new CrystalReport1_locdiem();
            int ltk = Properties.Settings.Default.loaitaikhoan;
            tennguoidung = Properties.Settings.Default.tennguoidung;
            string max = LayMaxTuTenNguoiDung(tennguoidung);
            bool search_namhoc = cbnamhoc.Checked;
            bool search_kyhoc = cbhocky.Checked;
            bool search_khoihoc = cbkhoihoc.Checked;
            bool search_lophoc = cblophoc.Checked;
            bool search_monhoc = cbmonhoc.Checked;
            try
            {
                using (SqlConnection cnn = connect.Connect())
                {
                    using (SqlCommand cmd = cnn.CreateCommand())
                    {
                        cnn.Open();
                        string query = "SELECT Diem.Mahs AS[Mã học sinh],Hocsinh.Tenhs AS[Tên học sinh], " +
                        "Monhoc.Tenmonhoc AS[Tên môn], Lop.Tenlop AS[Tên Lớp],Khoi.Tenkhoi AS[Tên khối], " +
                        "Hocky.Tenhocky AS[Tên học kỳ], Namhoc.Tennamhoc AS[Năm học], " +
                        "MAX(CASE WHEN Loaidiem.Maloai = 'LD01' THEN Diem.Diem ELSE 0 END) AS[Điểm miệng], " +
                        "MAX(CASE WHEN Loaidiem.Maloai = 'LD02' THEN Diem.Diem ELSE 0 END) AS[Điểm 15p], " +
                        "MAX(CASE WHEN Loaidiem.Maloai = 'LD03' THEN Diem.Diem ELSE 0 END) AS[Điểm 1 tiết], " +
                        "MAX(CASE WHEN Loaidiem.Maloai = 'LD04' THEN Diem.Diem ELSE 0 END) AS[Điểm thi], " +
                        "(MAX(CASE WHEN Loaidiem.Maloai = 'LD01' THEN Diem.Diem ELSE 0 END) * 1 + " +
                        "MAX(CASE WHEN Loaidiem.Maloai = 'LD02' THEN Diem.Diem ELSE 0 END) * 1 + " +
                        "MAX(CASE WHEN Loaidiem.Maloai = 'LD03' THEN Diem.Diem ELSE 0 END) * 2 + " +
                        "MAX(CASE WHEN Loaidiem.Maloai = 'LD04' THEN Diem.Diem ELSE 0 END) * 6) / 10 AS[Điểm trung bình], " +
                        "CASE " +
                        "WHEN(MAX(CASE WHEN Loaidiem.Maloai = 'LD01' THEN Diem.Diem ELSE 0 END) * 1 + " +
                        "MAX(CASE WHEN Loaidiem.Maloai = 'LD02' THEN Diem.Diem ELSE 0 END) * 1 + " +
                        "MAX(CASE WHEN Loaidiem.Maloai = 'LD03' THEN Diem.Diem ELSE 0 END) * 2 + " +
                        "MAX(CASE WHEN Loaidiem.Maloai = 'LD04' THEN Diem.Diem ELSE 0 END) * 6) / 10 >= 8 THEN N'Giỏi' " +
                        "WHEN(MAX(CASE WHEN Loaidiem.Maloai = 'LD01' THEN Diem.Diem ELSE 0 END) * 1 + " +
                        "MAX(CASE WHEN Loaidiem.Maloai = 'LD02' THEN Diem.Diem ELSE 0 END) * 1 + " +
                        "MAX(CASE WHEN Loaidiem.Maloai = 'LD03' THEN Diem.Diem ELSE 0 END) * 2 + " +
                        "MAX(CASE WHEN Loaidiem.Maloai = 'LD04' THEN Diem.Diem ELSE 0 END) * 6) / 10 >= 7 THEN N'Khá' " +
                        "WHEN(MAX(CASE WHEN Loaidiem.Maloai = 'LD01' THEN Diem.Diem ELSE 0 END) * 1 + " +
                        "MAX(CASE WHEN Loaidiem.Maloai = 'LD02' THEN Diem.Diem ELSE 0 END) * 1 + " +
                        "MAX(CASE WHEN Loaidiem.Maloai = 'LD03' THEN Diem.Diem ELSE 0 END) * 2 + " +
                        "MAX(CASE WHEN Loaidiem.Maloai = 'LD04' THEN Diem.Diem ELSE 0 END) * 6) / 10 >= 5 THEN N'Trung bình' " +
                        "ELSE N'Yếu' END AS[Xếp loại] FROM Diem " +
                        "INNER JOIN Hocsinh ON Diem.Mahs = Hocsinh.Mahs " +
                        "INNER JOIN Lop ON Diem.Malop = Lop.Malop " +
                        "INNER JOIN Namhoc ON Diem.Manam = Namhoc.Manam " +
                        "INNER JOIN Monhoc ON Diem.Mamon = Monhoc.Mamon " +
                        "INNER JOIN Hocky ON Diem.Mahocky = Hocky.Mahocky " +
                        "INNER JOIN Khoi ON Lop.Makhoi = Khoi.Makhoi INNER JOIN " +
                        "Loaidiem ON Diem.Maloai =  Loaidiem.Maloai " +
                        "WHERE 1=1 "; // Điều kiện mặc định

                        if (ltk == 1)
                        {
                            query += " AND Lop.MaGV = @MaGV";
                            cmd.Parameters.AddWithValue("@MaGV", max);
                        }

                        if (search_kyhoc && cb_hocky.SelectedIndex > 0)
                        {
                            query += " AND Hocky.Tenhocky = @Tenhocky";
                            cmd.Parameters.AddWithValue("@Tenhocky", cb_hocky.Text);
                        }

                        if (search_khoihoc && cb_khoihoc.SelectedIndex > 0)
                        {
                            query += " AND Khoi.Tenkhoi = @Khoi";
                            cmd.Parameters.AddWithValue("@Khoi", cb_khoihoc.Text);
                        }

                        if (search_lophoc && cb_lophoc.SelectedIndex > 0) // Thêm điều kiện kiểm tra ComboBox đã chọn giá trị
                        {
                            query += " AND Lop.Tenlop = @Tenlop";
                            cmd.Parameters.AddWithValue("@Tenlop", cb_lophoc.Text);
                        }

                        if (search_monhoc && cb_monhoc.SelectedIndex > 0) // Thêm điều kiện kiểm tra ComboBox đã chọn giá trị
                        {
                            query += " AND Monhoc.Tenmonhoc = @Tenmonhoc";
                            cmd.Parameters.AddWithValue("@Tenmonhoc", cb_monhoc.Text);
                        }

                        if (search_namhoc && cb_namhoc.SelectedIndex > 0) // Thêm điều kiện kiểm tra ComboBox đã chọn giá trị
                        {
                            query += " AND Namhoc.Tennamhoc = @Tennamhoc";
                            cmd.Parameters.AddWithValue("@Tennamhoc", cb_namhoc.Text);
                        }

                        query += " GROUP BY " +
                         "Diem.Mahs, " +
                         "Hocsinh.Tenhs, " +
                         "Monhoc.Tenmonhoc, " +
                         "Lop.Tenlop, " +
                         "Khoi.Tenkhoi, " +
                         "Hocky.Tenhocky, " +
                         "Namhoc.Tennamhoc";

                        cmd.CommandText = query;
                        SqlDataAdapter adapter1 = new SqlDataAdapter(cmd);
                        DataTable dataTable1 = new DataTable();
                        adapter1.Fill(dataTable1);

                        // Gán dữ liệu cho báo cáo
                        rt_locdiem.SetDataSource(dataTable1);

                        // Tạo một phiên bản của form chứa báo cáo
                        FormReport s = new FormReport();
                        // Thêm CrystalReportViewer vào form
                        s.crystalReportViewer1.ReportSource = rt_locdiem;

                        // Hiển thị form chứa báo cáo
                        s.Show();
                    }
           
                }
                
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }

        }
        private void LoadDepartmentsIntoComboBoxMaMon()
        {
            try
            {
                // Sử dụng using để đảm bảo việc giải phóng tài nguyên sau khi sử dụng
                using (SqlConnection cnn = connect.Connect())
                {
                    using (SqlCommand cmd = cnn.CreateCommand())
                    {
                        cnn.Open();

                        //Load môn học
                        string query = "SELECT DISTINCT Mamon FROM Monhoc";
                        SqlCommand command = new SqlCommand(query, cnn);

                        SqlDataReader reader = command.ExecuteReader();
                        while (reader.Read())
                        {
                            cb_mamon.Items.Add(reader["Mamon"].ToString());
                        }
                        // Thêm giá trị mặc định vào ComboBox
                        cb_mamon.Items.Insert(0, "Chọn mã môn"); // Thay bằng giá trị mặc định mong muốn
                                                                 // Chọn giá trị mặc định
                        cb_mamon.SelectedIndex = 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
        private void LoadDepartmentsIntoComboBoxMaHocKy()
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
                        string query = "SELECT DISTINCT Mahocky FROM Hocky";
                        SqlCommand command = new SqlCommand(query, cnn);

                        SqlDataReader reader = command.ExecuteReader();
                        while (reader.Read())
                        {
                            cb_mahocky.Items.Add(reader["Mahocky"].ToString());
                        }
                        // Thêm giá trị mặc định vào ComboBox
                        cb_mahocky.Items.Insert(0, "Chọn mã học kỳ"); // Thay bằng giá trị mặc định mong muốn
                                                                 // Chọn giá trị mặc định
                        cb_mahocky.SelectedIndex = 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
        private void LoadDepartmentsIntoComboBoxMaNamHoc()
        {
            try
            {// Sử dụng using để đảm bảo việc giải phóng tài nguyên sau khi sử dụng
                using (SqlConnection cnn = connect.Connect())
                {
                    using (SqlCommand cmd = cnn.CreateCommand())
                    {
                        cnn.Open();

                        //Load mã năm
                        string query = "SELECT DISTINCT Manam FROM Namhoc";
                        SqlCommand command = new SqlCommand(query, cnn);

                        SqlDataReader reader = command.ExecuteReader();
                        while (reader.Read())
                        {
                            cb_manam.Items.Add(reader["Manam"].ToString());
                        }
                        // Thêm giá trị mặc định vào ComboBox
                        cb_manam.Items.Insert(0, "Chọn mã năm"); // Thay bằng giá trị mặc định mong muốn
                                                                  // Chọn giá trị mặc định
                        cb_manam.SelectedIndex = 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
        private void LoadDepartmentsIntoComboBoxMaLopHoc()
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
                        string query = "SELECT DISTINCT Malop FROM Lop";
                        SqlCommand command = new SqlCommand(query, cnn);

                        SqlDataReader reader = command.ExecuteReader();
                        while (reader.Read())
                        {
                            cb_malop.Items.Add(reader["Malop"].ToString());
                        }
                        // Thêm giá trị mặc định vào ComboBox
                        cb_malop.Items.Insert(0, "Chọn mã lớp"); // Thay bằng giá trị mặc định mong muốn
                                                                 // Chọn giá trị mặc định
                        cb_malop.SelectedIndex = 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
        private void LoadDepartmentsIntoComboBoxMaLoaiDiem()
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
                        string query = "SELECT DISTINCT Maloai FROM Loaidiem";
                        SqlCommand command = new SqlCommand(query, cnn);

                        SqlDataReader reader = command.ExecuteReader();
                        while (reader.Read())
                        {
                            cb_maloai.Items.Add(reader["Maloai"].ToString());
                        }
                        // Thêm giá trị mặc định vào ComboBox
                        cb_maloai.Items.Insert(0, "Chọn mã loại điểm"); // Thay bằng giá trị mặc định mong muốn
                                                                        // Chọn giá trị mặc định
                        cb_maloai.SelectedIndex = 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrEmpty(tb_mahs.Text))
            {
                MessageBox.Show("Vui lòng nhập mã học sinh");
                return false;
            }
            if (cb_mamon.SelectedIndex == 0)
            {
                MessageBox.Show("Vui lòng nhập mã môn");
                return false;
            }
            if (cb_mahocky.SelectedIndex == 0)
            {
                MessageBox.Show("Vui lòng chọn mã học kỳ");
                return false;
            }
            if (cb_manam.SelectedIndex == 0)
            {
                MessageBox.Show("Vui lòng chọn mã năm");
                return false;
            }
            if (cb_malop.SelectedIndex == 0)
            {
                MessageBox.Show("Vui lòng chọn mã lớp");
                return false;
            }
            if (cb_maloai.SelectedIndex == 0)
            {
                MessageBox.Show("Vui lòng chọn mã loại điểm");
                return false;
            }
            if (string.IsNullOrEmpty(tb_diem.Text))
            {
                MessageBox.Show("Vui lòng nhập điểm");
                return false;
            }
            if (tb_diem.Text.Length > 4)
            {
                MessageBox.Show("Điểm không hợp lệ. Vui lòng nhập điểm có tối đa 4 kí tự.");
                return false;
            }
            if (!float.TryParse(tb_diem.Text, out float diem) || diem < 0 || diem > 10)
            {
                MessageBox.Show("Điểm không hợp lệ. Vui lòng nhập điểm từ 0 đến 10.");
                return false;
            }

            return true;
        }
        // Hàm kiểm tra xem điểm đã tồn tại trong cơ sở dữ liệu hay không
        private bool IsMamonExists(string mahs, string mamon, string mahocky, string manam, string malop, string maloai)
        {
            try
            {
                using (SqlConnection cnn = connect.Connect())
                {
                    cnn.Open();

                    string query = "SELECT COUNT(*) FROM Diem WHERE Mahs = @Mahs AND Mamon = @Mamon AND " +
                        "Mahocky = @Mahocky AND Manam = @Manam AND Malop = @Malop AND Maloai = @Maloai";
                    using (SqlCommand cmd = new SqlCommand(query, cnn))
                    {
                        cmd.Parameters.AddWithValue("@Mahs", mahs);
                        cmd.Parameters.AddWithValue("@Mamon", mamon);
                        cmd.Parameters.AddWithValue("@Mahocky", mahocky);
                        cmd.Parameters.AddWithValue("@Manam", manam);
                        cmd.Parameters.AddWithValue("@Malop", malop);
                        cmd.Parameters.AddWithValue("@Maloai", maloai);

                        int count = Convert.ToInt32(cmd.ExecuteScalar());
                        return count > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
                return false;
            }
        }
        private void ResetForm()
        {
            Load_Data();
            tb_mahs.Text = "";
            cb_mamon.SelectedIndex = 0;
            cb_mahocky.SelectedIndex = 0;
            cb_manam.SelectedIndex = 0;
            cb_malop.SelectedIndex = 0;
            cb_maloai.SelectedIndex = 0;
            tb_diem.Text = "";
        }


        private DataTable GetDiemData(string mahs)
        {
            DataTable diemData = new DataTable();
            try
            {
                using (SqlConnection cnn = connect.Connect())
                {
                    cnn.Open();
                    string query = "SELECT Mamon, Mahocky, Manam, Malop FROM Diem WHERE Mahs = @Mahs";
                    using (SqlCommand cmd = new SqlCommand(query, cnn))
                    {
                        cmd.Parameters.AddWithValue("@Mahs", mahs);
                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        adapter.Fill(diemData);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            return diemData;
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                string mahs = row.Cells["Mã học sinh"].Value.ToString();

                DataTable diemData = GetDiemData(mahs);
                if (diemData.Rows.Count > 0)
                {
                    DataRow diemRow = diemData.Rows[0];
                    tb_mahs.Text = mahs;
                    cb_mamon.Text = diemRow["Mamon"].ToString();
                    //cb_mahocky.Text = diemRow["Mahocky"].ToString();
                    cb_manam.Text = diemRow["Manam"].ToString();
                    cb_malop.Text = diemRow["Malop"].ToString();

                    btn_update.Enabled = true;
                    btn_del.Enabled = true;
                }
                else
                {
                    MessageBox.Show("Không tìm thấy dữ liệu điểm cho học sinh này.");
                }
            }
        }



        private void btn_back_Click(object sender, EventArgs e)
        {
            panel2.Visible = false;
        }

        private void btn_add_Click_1(object sender, EventArgs e)
        {
            if (!ValidateInput())
            {
                return;
            }
            try
            {
                // Kiểm tra xem mã học sinh đã tồn tại trong cơ sở dữ liệu chưa
                if (IsMamonExists(tb_mahs.Text, cb_mamon.Text, cb_mahocky.Text, cb_manam.Text, cb_malop.Text, cb_maloai.Text))
                {
                    MessageBox.Show("Mã học sinh đã tồn tại trong cơ sở dữ liệu. Vui lòng kiểm tra lại!");
                    return;
                }

                // Tạo kết nối đến cơ sở dữ liệu
                using (SqlConnection cnn = connect.Connect())
                {
                    // Mở kết nối
                    cnn.Open();

                    // Tạo câu lệnh SQL để thêm một bản ghi mới vào cơ sở dữ liệu
                    string query = "INSERT INTO Diem (Mahs, Mamon, Mahocky, Manam, Malop, Maloai, Diem) " +
                                   "VALUES (@Mahs, @Mamon, @Mahocky, @Manam, @Malop, @Maloai, @Diem)";

                    // Tạo một đối tượng SqlCommand với câu lệnh SQL và kết nối
                    using (SqlCommand cmd = new SqlCommand(query, cnn))
                    {
                        // Thêm các tham số cho câu lệnh SQL
                        cmd.Parameters.AddWithValue("@Mahs", tb_mahs.Text);
                        cmd.Parameters.AddWithValue("@Mamon", cb_mamon.Text);
                        cmd.Parameters.AddWithValue("@Mahocky", cb_mahocky.Text);
                        cmd.Parameters.AddWithValue("@Manam", cb_manam.Text);
                        cmd.Parameters.AddWithValue("@Malop", cb_malop.Text);
                        cmd.Parameters.AddWithValue("@Maloai", cb_maloai.Text);
                        cmd.Parameters.AddWithValue("@Diem", Convert.ToDouble(tb_diem.Text)); // Chuyển đổi giá trị điểm sang kiểu dữ liệu FLOAT

                        // Thực thi câu lệnh SQL
                        int rowsAffected = cmd.ExecuteNonQuery();

                        // Kiểm tra xem có bản ghi nào được thêm thành công hay không
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Thêm bản ghi thành công!");

                            // Sau khi thêm thành công, làm mới form
                            ResetForm();

                            // Tải lại dữ liệu vào DataGridView để cập nhật
                            Load_Data();
                        }
                        else
                        {
                            MessageBox.Show("Không thể thêm bản ghi!");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btn_update_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection cnn = connect.Connect())
                {
                    // Mở kết nối
                    cnn.Open();

                    // Tạo câu lệnh SQL để cập nhật bản ghi trong cơ sở dữ liệu
                    string query = "UPDATE Diem SET Mamon = @Mamon, Mahocky = @Mahocky, Manam = @Manam," +
                        " Malop = @Malop, Maloai = @Maloai, Diem = @Diem WHERE Mahs = @Mahs AND Mamon = @Mamon" +
                        " AND Mahocky = @Mahocky AND Manam = @Manam AND Malop = @Malop AND Maloai = @Maloai";

                    // Tạo một đối tượng SqlCommand với câu lệnh SQL và kết nối
                    using (SqlCommand cmd = new SqlCommand(query, cnn))
                    {
                        // Thêm các tham số cho câu lệnh SQL
                        cmd.Parameters.AddWithValue("@Mahs", tb_mahs.Text);
                        cmd.Parameters.AddWithValue("@Mamon", cb_mamon.SelectedItem != null ? cb_mamon.SelectedItem.ToString() : string.Empty); // Thêm kiểm tra null cho ComboBox
                        cmd.Parameters.AddWithValue("@Mahocky", cb_mahocky.SelectedItem != null ? cb_mahocky.SelectedItem.ToString() : string.Empty); // Thêm kiểm tra null cho ComboBox
                        cmd.Parameters.AddWithValue("@Manam", cb_manam.SelectedItem != null ? cb_manam.SelectedItem.ToString() : string.Empty); // Thêm kiểm tra null cho ComboBox
                        cmd.Parameters.AddWithValue("@Malop", cb_malop.SelectedItem != null ? cb_malop.SelectedItem.ToString() : string.Empty); // Thêm kiểm tra null cho ComboBox
                        cmd.Parameters.AddWithValue("@Maloai", cb_maloai.SelectedItem != null ? cb_maloai.SelectedItem.ToString() : string.Empty); // Thêm kiểm tra null cho ComboBox
                        //cmd.Parameters.AddWithValue("@Diem", tb_diem.Text);
                        float diemValue;
                        if (float.TryParse(tb_diem.Text, out diemValue))
                        {
                            // Nếu việc chuyển đổi thành công, thêm giá trị vào tham số của SqlCommand
                            cmd.Parameters.AddWithValue("@Diem", diemValue);
                        }
                        else
                        {
                            // Nếu không thể chuyển đổi, hiển thị thông báo lỗi hoặc thực hiện xử lý phù hợp
                            MessageBox.Show("Giá trị điểm không hợp lệ.");
                            return; // hoặc thực hiện xử lý phù hợp với trường hợp không hợp lệ
                        }

                        // Thực thi câu lệnh SQL
                        int rowsAffected = cmd.ExecuteNonQuery();

                        // Kiểm tra xem có bản ghi nào được cập nhật thành công hay không
                        if (rowsAffected > 0)
                        {
                            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn thay đổi thông tin không!", "Thong bao", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                            if (result == DialogResult.Yes)
                                MessageBox.Show("Sửa thông tin thành công!");

                            // Sau khi cập nhật thành công, làm mới form
                            ResetForm();

                            // Tải lại dữ liệu vào DataGridView để cập nhật
                            Load_Data();
                        }
                        else
                        {
                            MessageBox.Show("Không có bản ghi nào được cập nhật!");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btn_del_Click(object sender, EventArgs e)
        {
            // Hiển thị hộp thoại xác nhận xóa
            DialogResult result = MessageBox.Show("Bạn có chắc muốn xóa thông tin này không?", "Xác nhận", MessageBoxButtons.YesNo);
            if (result == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection cnn = connect.Connect())
                    {
                        // Mở kết nối
                        cnn.Open();

                        // Tạo câu lệnh SQL để xóa bản ghi từ cơ sở dữ liệu
                        string query = "DELETE FROM Diem WHERE Mahs = @Mahs AND Mamon = @Mamon" +
                            " AND Mahocky = @Mahocky AND Manam = @Manam AND Malop = @Malop AND Maloai = @Maloai";

                        // Tạo một đối tượng SqlCommand với câu lệnh SQL và kết nối
                        using (SqlCommand cmd = new SqlCommand(query, cnn))
                        {
                            // Thêm các tham số cho câu lệnh SQL
                            cmd.Parameters.AddWithValue("@Mahs", tb_mahs.Text);
                            cmd.Parameters.AddWithValue("@Mamon", cb_mamon.Text);
                            cmd.Parameters.AddWithValue("@Mahocky", cb_mahocky.Text);
                            cmd.Parameters.AddWithValue("@Manam", cb_manam.Text);
                            cmd.Parameters.AddWithValue("@Malop", cb_malop.Text);
                            cmd.Parameters.AddWithValue("@Maloai", cb_maloai.Text);

                            // Thực thi câu lệnh SQL
                            int rowsAffected = cmd.ExecuteNonQuery();

                            // Kiểm tra xem có bản ghi nào được xóa thành công hay không
                            if (rowsAffected > 0)
                            {
                                MessageBox.Show("Xóa bản ghi thành công!");

                                // Sau khi xóa thành công, làm mới form
                                ResetForm();

                                // Tải lại dữ liệu vào DataGridView để cập nhật
                                Load_Data();
                            }
                            else
                            {
                                MessageBox.Show("Không có bản ghi nào được xóa!");
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }

        private void btn_baocao2_Click(object sender, EventArgs e)
        {
            tennguoidung = Properties.Settings.Default.tennguoidung;
            int ltk = Properties.Settings.Default.loaitaikhoan;
            CrystalReport1_diemhs rt_diem = new CrystalReport1_diemhs();
            try
            {
                using (SqlConnection cnn = connect.Connect())
                {
                    cnn.Open();
                    string query = "SELECT * FROM BangDiemView"; // Thay đổi truy vấn SQL tại đây
                    SqlDataAdapter dataAdapter = new SqlDataAdapter(query, cnn);
                    DataTable dataTable = new DataTable();
                    dataAdapter.Fill(dataTable);
                    rt_diem.SetDataSource(dataTable);
                    // Gán giá trị cho tham số 'tennguoidung'
                    if (ltk == 0)
                    {
                        rt_diem.SetParameterValue("chucvu", "Hiệu trưởng");

                    }
                    else
                    {
                        rt_diem.SetParameterValue("chucvu", "Giáo viên");

                    }
                    rt_diem.SetParameterValue("Tennguoilap", tennguoidung);
                }

                // Tạo một phiên bản của form chứa báo cáo
                FormReport s = new FormReport();
                s.crystalReportViewer1.ReportSource = rt_diem;

                // Hiển thị form chứa báo cáo
                s.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btn_reset_Click(object sender, EventArgs e)
        {
            Load_Data();
            tb_mahs.Text = "";
            cb_mamon.SelectedIndex = 0;
            cb_mahocky.SelectedIndex = 0;
            cb_manam.SelectedIndex = 0;
            cb_malop.SelectedIndex = 0;
            cb_maloai.SelectedIndex = 0;
            tb_diem.Text = "";
        }

        private void cb_diemTB_CheckedChanged(object sender, EventArgs e)
        {
            // Kiểm tra xem CheckBox đã được chọn hay không
            if (cb_diemTB.Checked)
            {
                // Nếu CheckBox đã được chọn, hiển thị lại TextBox
                panel3.Visible = true;
            }
            else
            {
                // Nếu CheckBox không được chọn, ẩn TextBox
                panel3.Visible = false;
            }
        }

        private void cb_xeploai_CheckedChanged(object sender, EventArgs e)
        {
            // Kiểm tra xem CheckBox đã được chọn hay không
            if (cb_xeploai.Checked)
            {
                // Nếu CheckBox đã được chọn, hiển thị lại TextBox
                tb_xeploai.Visible = true;
            }
            else
            {
                // Nếu CheckBox không được chọn, ẩn TextBox
                tb_xeploai.Visible = false;
            }
        }
    }
}



