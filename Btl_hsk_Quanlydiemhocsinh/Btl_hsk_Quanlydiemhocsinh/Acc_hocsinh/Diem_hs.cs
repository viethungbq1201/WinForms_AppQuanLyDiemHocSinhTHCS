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

namespace Btl_hsk_Quanlydiemhocsinh.Acc_hocsinh
{
    public partial class Diem_hs : Form
    {
        Connectionstring.connect connect = new Connectionstring.connect();
        private string mahs;
        private string nam;
        public Diem_hs(string masv, string selectNam)
        {
            InitializeComponent();
            LoadDepartmentsIntoComboBox();
            this.mahs = masv;
            this.nam = selectNam;
            load_diem(masv, selectNam);
        }
        private void Diem_hs_Load(object sender, EventArgs e)
        {
            LayThongTinHocSinh(mahs, nam);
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

        public void LayThongTinHocSinh(string mahs, string nam)
        {
            string query = "SELECT hs.Tenhs  , nh.Tennamhoc  , l.Tenlop " +
                "FROM Hocsinh hs INNER JOIN Hocsinh_Lop hl ON hs.Mahs = hl.Mahs " +
                "INNER JOIN Lop l ON hl.Malop = l.Malop " +
                "INNER JOIN Namhoc nh ON l.Manam = nh.Manam " +
                "INNER JOIN Diem d ON hs.Mahs = d.Mahs " +
                "where hs.Mahs=@Mahs " +
                "and nh.Tennamhoc=@tennh";

            try
            {
                using (SqlConnection cnn = connect.Connect())
                {
                    using (SqlCommand cmd = cnn.CreateCommand())
                    {
                        cmd.CommandText = query;
                        cmd.Parameters.AddWithValue("@Mahs", mahs);
                        cmd.Parameters.AddWithValue("@tennh", nam);

                        cnn.Open();
                        SqlDataReader reader = cmd.ExecuteReader();
                        if (reader.Read())
                        {
                            // Lấy thông tin từ cơ sở dữ liệu và gán vào các ô dữ liệu tương ứng
                            // Ví dụ:

                            tb_tenhs.Text = reader["Tenhs"].ToString();
                            tb_tennamhoc.Text = reader["Tennamhoc"].ToString();
                            tb_tenlop.Text = reader["Tenlop"].ToString();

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

        public void load_diem(string masv, string selectNam)
        {
            try
            {
                using (SqlConnection cnn = connect.Connect())
                {
                    cnn.Open();
                    string query = "Tim_diem_theo_sinhvien"; // Sử dụng tên của stored procedure
                    using (SqlCommand cmd = new SqlCommand(query, cnn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure; // Đặt loại câu lệnh là stored procedure

                        // Thêm tham số cho stored procedure
                        cmd.Parameters.AddWithValue("@mahs", masv);
                        cmd.Parameters.AddWithValue("@tennh", selectNam);

                        // Tạo đối tượng SqlDataAdapter và DataTable để lấy dữ liệu từ stored procedure
                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        DataTable dataTable = new DataTable();
                        adapter.Fill(dataTable);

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

        private void btn_back_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void cb_hocky_SelectedIndexChanged(object sender, EventArgs e)
        {
            string maHS = mahs;
            string selectNam = nam;
            if(cb_hocky.SelectedIndex != 0){
                try
                {
                    using (SqlConnection cnn = connect.Connect())
                    {
                        using (SqlCommand cmd = cnn.CreateCommand())
                        {
                            cnn.Open();

                            string query = @"SELECT Diem.Mahs AS[Mã học sinh],Hocsinh.Tenhs AS[Tên học sinh]," +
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
                            " WHERE Diem.Mahs=@maxx and Namhoc.Tennamhoc=@tennh and Hocky.Tenhocky=@thk " +
                            "GROUP BY " +
                            "Diem.Mahs, " +
                            "Hocsinh.Tenhs, " +
                            "Monhoc.Tenmonhoc, " +
                            "Lop.Tenlop, " +
                            "Khoi.Tenkhoi, " +
                            "Hocky.Tenhocky, " +
                            "Namhoc.Tennamhoc ";


                            SqlDataAdapter adapter = new SqlDataAdapter(query, cnn);

                            adapter.SelectCommand.Parameters.AddWithValue("@maxx", maHS);

                            adapter.SelectCommand.Parameters.AddWithValue("@tennh", selectNam);
                            adapter.SelectCommand.Parameters.AddWithValue("@thk", cb_hocky.Text);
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
        }

        private void btn_baocao_Click(object sender, EventArgs e)
        {

        }
    }
}
