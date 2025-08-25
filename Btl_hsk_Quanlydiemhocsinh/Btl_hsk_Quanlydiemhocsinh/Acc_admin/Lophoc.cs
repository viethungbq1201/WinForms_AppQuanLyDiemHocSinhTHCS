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
using Btl_hsk_Quanlydiemhocsinh.Acc_admin.Report;
using Btl_hsk_Quanlydiemhocsinh.Connectionstring;

namespace Btl_hsk_Quanlydiemhocsinh.Acc_admin
{
    public partial class Lophoc : Form
    {
        connect connect = new connect();
        public Lophoc()
        {
            InitializeComponent();
            Load_Data();

            LoadDepartmentsIntoComboBox();
            LoadDepartmentsIntoComboBox1();
            LoadDepartmentsIntoComboBox2();
            LoadDepartmentsIntoComboBox3();
            btn_update.Enabled = false;
            btn_del.Enabled = false;
        }

        private void Lophoc_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'btl_QuanlydiemhocsinhDataSet1.Lop' table. You can move, or remove it, as needed.
            //this.lopTableAdapter1.Fill(this.btl_QuanlydiemhocsinhDataSet1.Lop);
            //// TODO: This line of code loads data into the 'btl_QuanlydiemhocsinhDataSet.Lop' table. You can move, or remove it, as needed.
            //this.lopTableAdapter.Fill(this.btl_QuanlydiemhocsinhDataSet.Lop);
        }
        private void Load_Data()
        {
            try
            {
                // Sử dụng using để đảm bảo việc giải phóng tài nguyên sau khi sử dụng
                using (SqlConnection cnn = connect.Connect())
                {
                    using (SqlCommand cmd = cnn.CreateCommand())
                    {
                        cnn.Open();

                        string query = "select Malop as [Mã lớp học], Tenlop as [Tên lớp học]," +
                            " Makhoi  as [Mã khối], Manam as[Mã năm], Ngaybatdau as[Ngày bắt đầu]," +
                            " Makieulop as[Mã kiểu lớp], MaGV as[Mã giáo viên] from Lop";

                        SqlDataAdapter adapter = new SqlDataAdapter(query, cnn);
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
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                tb_malop.Text = row.Cells["Mã lớp học"].Value.ToString();
                tb_tenlop.Text = row.Cells["Tên lớp học"].Value.ToString();
                cb_makhoi.Text = row.Cells["Mã khối"].Value.ToString();
                cb_manam.Text = row.Cells["Mã năm"].Value.ToString();
                dt_ngaybt.Text = row.Cells["Ngày bắt đầu"].Value.ToString();
                // Lấy giá trị từ row.Cells["Mã kiểu lớp"]
                bool isTypeA = Convert.ToBoolean(row.Cells["Mã kiểu lớp"].Value);

                // Hiển thị "A" khi isTypeA là true và "B" khi isTypeA là false
                string displayValue = isTypeA ? "A" : "B";

                // Gán giá trị vào cb_makieu.Text
                cb_makieu.Text = displayValue;

                cb_magv.Text = row.Cells["Mã giáo viên"].Value.ToString();

                btn_update.Enabled = true;
                btn_del.Enabled = true;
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
                        string query = "SELECT DISTINCT Makhoi FROM Khoi";
                        SqlCommand command = new SqlCommand(query, cnn);

                        SqlDataReader reader = command.ExecuteReader();
                        while (reader.Read())
                        {
                            cb_makhoi.Items.Add(reader["Makhoi"].ToString());
                        }
                        // Thêm giá trị mặc định vào ComboBox
                        cb_makhoi.Items.Insert(0, "Chọn mã khối"); // Thay bằng giá trị mặc định mong muốn
                        // Chọn giá trị mặc định
                        cb_makhoi.SelectedIndex = 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
        private void LoadDepartmentsIntoComboBox1()
        {
            try
            {
                // Sử dụng using để đảm bảo việc giải phóng tài nguyên sau khi sử dụng
                using (SqlConnection cnn = connect.Connect())
                {
                    using (SqlCommand cmd = cnn.CreateCommand())
                    {
                        cnn.Open();

                        // Load mã năm học
                        string queryYears = "SELECT DISTINCT Manam FROM Namhoc";
                        SqlCommand commandYears = new SqlCommand(queryYears, cnn);
                        SqlDataReader readerYears = commandYears.ExecuteReader();
                        while (readerYears.Read())
                        {
                            cb_manam.Items.Add(readerYears["Manam"].ToString());
                        }
                        cb_manam.Items.Insert(0, "Chọn mã năm học");
                        cb_manam.SelectedIndex = 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
        private void LoadDepartmentsIntoComboBox2()
        {
            try
            {
                // Sử dụng using để đảm bảo việc giải phóng tài nguyên sau khi sử dụng
                using (SqlConnection cnn = connect.Connect())
                {
                    using (SqlCommand cmd = cnn.CreateCommand())
                    {
                        cnn.Open();

                        // Load kiểu lớp
                        string queryClassTypes = "SELECT DISTINCT Makieulop FROM Lop";
                        SqlCommand commandClassTypes = new SqlCommand(queryClassTypes, cnn);
                        SqlDataReader readerClassTypes = commandClassTypes.ExecuteReader();
                        while (readerClassTypes.Read())
                        {
                            bool isTypeA = readerClassTypes.GetBoolean(0); // Lấy giá trị boolean từ cột Makieulop

                            // Hiển thị "A" khi isTypeA là true và "B" khi isTypeA là false
                            string displayValue = isTypeA ? "A" : "B";

                            // Thêm giá trị vào ComboBox
                            cb_makieu.Items.Add(displayValue);
                        }
                        cb_makieu.Items.Insert(0, "Chọn mã kiểu lớp");
                        cb_makieu.SelectedIndex = 0;

                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
        private void LoadDepartmentsIntoComboBox3()
        {
            try
            {
                // Sử dụng using để đảm bảo việc giải phóng tài nguyên sau khi sử dụng
                using (SqlConnection cnn = connect.Connect())
                {
                    using (SqlCommand cmd = cnn.CreateCommand())
                    {
                        cnn.Open();

                        // Load mã giáo viên
                        string queryTeachers = "SELECT DISTINCT MaGV FROM Giaovien";
                        SqlCommand commandTeachers = new SqlCommand(queryTeachers, cnn);
                        SqlDataReader readerTeachers = commandTeachers.ExecuteReader();
                        while (readerTeachers.Read())
                        {
                            cb_magv.Items.Add(readerTeachers["MaGV"].ToString());
                        }
                        cb_magv.Items.Insert(0, "Chọn mã giáo viên");
                        cb_magv.SelectedIndex = 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void ResetForm()
        {
            Load_Data();
            tb_malop.Text = "";
            tb_tenlop.Text = "";

            cb_makhoi.SelectedIndex = 0;
            cb_manam.SelectedIndex = 0;
            cb_makieu.SelectedIndex = 0;
            cb_magv.SelectedIndex = 0;
        }
        private bool ValidateInput()
        {
            if (string.IsNullOrEmpty(tb_malop.Text))
            {
                MessageBox.Show("Vui lòng nhập mã lớp học");
                return false;
            }
            if (string.IsNullOrEmpty(tb_tenlop.Text))
            {
                MessageBox.Show("Vui lòng nhập tên lớp học");
                return false;
            }
            if (cb_makhoi.SelectedIndex == 0)
            {
                MessageBox.Show("Vui lòng chọn mã khối");
                return false;
            }
            if (cb_manam.SelectedIndex == 0)
            {
                MessageBox.Show("Vui lòng chọn mã năm học");
                return false;
            }
            if (cb_makieu.SelectedIndex == 0)
            {
                MessageBox.Show("Vui lòng chọn mã kiểu lớp");
                return false;
            }
            if (cb_magv.SelectedIndex == 0)
            {
                MessageBox.Show("Vui lòng chọn mã giáo viên");
                return false;
            }
            return true;
        }

        // Hàm kiểm tra xem mã lớp và tên lớp học đã tồn tại trong cơ sở dữ liệu hay không
        private bool IsMamonExists(string malop)
        {
            try
            {
                using (SqlConnection cnn = connect.Connect())
                {
                    cnn.Open();

                    string query = "SELECT COUNT(*) FROM Lop WHERE LOWER(Malop) = LOWER(@Malop)";
                    using (SqlCommand cmd = new SqlCommand(query, cnn))
                    {
                        cmd.Parameters.AddWithValue("@Malop", malop);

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

        private void cb_manam_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btn_quaylai_Click(object sender, EventArgs e)
        {
            ResetForm();
        }

        private void btn_add_Click(object sender, EventArgs e)
        {
            if (!ValidateInput())
            {
                return;
            }
            try
            {
                // Kiểm tra xem mã giáo viên đã tồn tại hay không
                if (IsMamonExists(tb_malop.Text))
                {
                    MessageBox.Show("Mã lớp học đã tồn tại trong cơ sở dữ liệu.");
                    return;
                }
                // Tạo một kết nối đến cơ sở dữ liệu
                using (SqlConnection cnn = connect.Connect())
                {
                    // Mở kết nối
                    cnn.Open();
                    // Tạo câu lệnh SQL để thêm một bản ghi mới vào cơ sở dữ liệu
                    string query = "INSERT INTO Lop (Malop, Tenlop, Makhoi, Manam, Ngaybatdau, Makieulop, MaGV) " +
                                   "VALUES (@Malop, @Tenlop, @Makhoi, @Manam, @Ngaybatdau, @Makieulop, @MaGV)";

                    // Tạo một đối tượng SqlCommand với câu lệnh SQL và kết nối
                    using (SqlCommand cmd = new SqlCommand(query, cnn))
                    {
                        // Thêm các tham số cho câu lệnh SQL
                        cmd.Parameters.AddWithValue("@Malop", tb_malop.Text);
                        cmd.Parameters.AddWithValue("@Tenlop", tb_tenlop.Text);
                        cmd.Parameters.AddWithValue("@Makhoi", cb_makhoi.Text);
                        cmd.Parameters.AddWithValue("@Manam", cb_manam.Text);
                        cmd.Parameters.AddWithValue("@Ngaybatdau", dt_ngaybt.Value.Date);

                        // Kiểm tra nếu combobox chứa giá trị "A" thì isTypeA sẽ là true, ngược lại là false
                        bool isTypeA = (cb_makieu.Text == "A");
                        // Thêm tham số @Makieulop vào câu lệnh SQL với giá trị tương ứng là isTypeA
                        cmd.Parameters.AddWithValue("@Makieulop", isTypeA);

                        cmd.Parameters.AddWithValue("@MaGV", cb_magv.Text);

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

        private void btn_add_namhoc_Click(object sender, EventArgs e)
        {
            Namhoc formnam = new Namhoc();
            formnam.Show();
        }

        private void btn_search_Click(object sender, EventArgs e)
        {
            // Khởi tạo và mở kết nối tới cơ sở dữ liệu
            using (SqlConnection cnn = connect.Connect())
            {
                using (SqlCommand command = cnn.CreateCommand())
                {
                    // Khởi tạo câu truy vấn cơ bản
                    string query = "Search_Lop";
                    command.CommandType = CommandType.StoredProcedure; // Đặt kiểu của command là stored procedure

                    //Thêm tham số cho mỗi điều kiện tìm kiếm
                    if (tb_malop.Text == null)
                    {
                        command.Parameters.AddWithValue("@Malop", "");
                    }
                    else
                    {
                        command.Parameters.AddWithValue("@Malop", tb_malop.Text);
                    }
                    if (tb_tenlop.Text == null)
                    {
                        command.Parameters.AddWithValue("@Tenlop", "");
                    }
                    else
                    {
                        command.Parameters.AddWithValue("@Tenlop", tb_tenlop.Text);
                    }
                    if (cb_makhoi.SelectedIndex == 0)
                                {
                        command.Parameters.AddWithValue("@Makhoi", "");
                    }
                                else
                    {
                        command.Parameters.AddWithValue("@Makhoi", cb_makhoi.Text);
                    }
                    if (cb_manam.SelectedIndex == 0)
                    {
                        command.Parameters.AddWithValue("@Manam", "");
                    }
                    else
                    {
                        command.Parameters.AddWithValue("@Manam", cb_manam.Text);
                    }
                    if (cb_magv.SelectedIndex == 0)
                    {
                        command.Parameters.AddWithValue("@MaGV", "");
                    }
                    else
                    {
                        command.Parameters.AddWithValue("@MaGV", cb_magv.Text);
                    }
                    //// Thêm tham số cho mỗi điều kiện tìm kiếm
                    //command.Parameters.AddWithValue("@Malop", string.IsNullOrEmpty(tb_malop.Text) ? (object)DBNull.Value : tb_malop.Text);
                    //command.Parameters.AddWithValue("@Tenlop", string.IsNullOrEmpty(tb_tenlop.Text) ? (object)DBNull.Value : tb_tenlop.Text);
                    //command.Parameters.AddWithValue("@Makhoi", string.IsNullOrEmpty(cb_makhoi.Text) ? (object)DBNull.Value : cb_makhoi.Text);
                    //command.Parameters.AddWithValue("@Manam", string.IsNullOrEmpty(cb_manam.Text) ? (object)DBNull.Value : cb_manam.Text);
                    //command.Parameters.AddWithValue("@MaGV", string.IsNullOrEmpty(cb_magv.Text) ? (object)DBNull.Value : cb_magv.Text);

                    // Mở kết nối và thực hiện truy vấn
                    try
                    {
                        cnn.Open();
                        command.CommandText = query;
                        SqlDataAdapter adapter = new SqlDataAdapter(command);
                        DataTable dataTable = new DataTable();
                        adapter.Fill(dataTable);

                        // Load dữ liệu vào DataGridView
                        dataGridView1.DataSource = dataTable;
                        // reset();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi: " + ex.Message);
                    }
                }
            }
        }

        //private void btn_search_Click(object sender, EventArgs e)
        //{
        //    // Khởi tạo và mở kết nối tới cơ sở dữ liệu
        //    using (SqlConnection cnn = connect.Connect())
        //    {
        //        using (SqlCommand command = cnn.CreateCommand())
        //        {
        //            // Khởi tạo câu truy vấn cơ bản
        //            string query = "Search_Lop";
        //            command.CommandType = CommandType.StoredProcedure; // Đặt kiểu của command là stored procedure

        //            // Thêm tham số cho mỗi điều kiện tìm kiếm
        //            if (!string.IsNullOrEmpty(tb_malop.Text))
        //            {
        //                command.Parameters.AddWithValue("@Malop", "");
        //            }
        //            else
        //            {
        //                command.Parameters.AddWithValue("@Malop", tb_malop.Text);
        //            }
        //            if (!string.IsNullOrEmpty(tb_tenlop.Text))
        //            {
        //                command.Parameters.AddWithValue("@Tenlop", "");
        //            }
        //            else
        //            {
        //                command.Parameters.AddWithValue("@Tenlop", tb_tenlop.Text);
        //            }
        //            if (cb_makhoi.SelectedIndex = 0;)
        //            {
        //                command.Parameters.AddWithValue("@Makhoi", "");
        //            }
        //            else
        //            {
        //                command.Parameters.AddWithValue("@Makhoi", cb_makhoi.Text);
        //            }
        //            if (!string.IsNullOrEmpty(cb_manam.Text))
        //            {
        //                command.Parameters.AddWithValue("@Manam", "");
        //            }
        //            else
        //            {
        //                command.Parameters.AddWithValue("@Manam", cb_manam.Text);
        //            }
        //            if (!string.IsNullOrEmpty(cb_magv.Text))
        //            {
        //                command.Parameters.AddWithValue("@MaGV", "");
        //            }
        //            else
        //            {
        //                command.Parameters.AddWithValue("@MaGV", cb_magv.Text);
        //            }
        //            //command.Parameters.AddWithValue("@Tenlop", string.IsNullOrEmpty(tb_tenlop.Text) ? (object)DBNull.Value : tb_tenlop.Text);
        //            //command.Parameters.AddWithValue("@Makhoi", string.IsNullOrEmpty(cb_makhoi.Text) ? (object)DBNull.Value : cb_makhoi.Text);
        //            //command.Parameters.AddWithValue("@Manam", string.IsNullOrEmpty(cb_manam.Text) ? (object)DBNull.Value : cb_manam.Text);
        //            //command.Parameters.AddWithValue("@MaGV", string.IsNullOrEmpty(cb_magv.Text) ? (object)DBNull.Value : cb_magv.Text);

        //            // Mở kết nối và thực hiện truy vấn
        //            try
        //            {
        //                cnn.Open();
        //                command.CommandText = query;
        //                SqlDataAdapter adapter = new SqlDataAdapter(command);
        //                DataTable dataTable = new DataTable();
        //                adapter.Fill(dataTable);

        //                // Load dữ liệu vào DataGridView
        //                dataGridView1.DataSource = dataTable;
        //                // reset();
        //            }
        //            catch (Exception ex)
        //            {
        //                MessageBox.Show("Lỗi: " + ex.Message);
        //            }

        //        }
        //    }
        //}

        private void btn_del_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                DataGridViewRow selectedRow = dataGridView1.SelectedRows[0];
                if (selectedRow != null)
                {
                    // Lấy mã lớp học từ dòng được chọn
                    string malop = selectedRow.Cells["Mã lớp học"].Value.ToString();

                    // Hiển thị hộp thoại xác nhận xóa
                    DialogResult result = MessageBox.Show("Bạn có chắc muốn xóa lớp học này không?", "Xác nhận", MessageBoxButtons.YesNo);
                    if (result == DialogResult.Yes)
                    {
                        try
                        {
                            using (SqlConnection cnn = connect.Connect())
                            {
                                cnn.Open();

                                string query = "DELETE FROM Lop WHERE Malop = @Malop";
                                SqlCommand cmd = new SqlCommand(query, cnn);
                                cmd.Parameters.AddWithValue("@Malop", malop);

                                int rowsAffected = cmd.ExecuteNonQuery();
                                if (rowsAffected > 0)
                                {
                                    MessageBox.Show("Xóa lớp học thành công!");

                                    // Load lại danh sách sách sau khi xóa
                                    Load_Data();
                                    ResetForm();
                                }
                                else
                                {
                                    MessageBox.Show("Xóa lớp học không thành công!");
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Error: " + ex.Message);
                        }
                    }
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một dòng để xóa!");
            }
        }

        private void btn_update_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection cnn = connect.Connect())
                {
                    cnn.Open();
                    string query = "UPDATE Lop SET Tenlop = @Tenlop, Makhoi = @Makhoi, Manam = @Manam, Ngaybatdau = @Ngaybatdau, Makieulop = @Makieulop, MaGV = @MaGV WHERE Malop = @Malop";

                    SqlCommand cmd = new SqlCommand(query, cnn);
                    cmd.Parameters.AddWithValue("@Malop", tb_malop.Text);
                    cmd.Parameters.AddWithValue("@Tenlop", tb_tenlop.Text);
                    cmd.Parameters.AddWithValue("@Makhoi", cb_makhoi.Text);
                    cmd.Parameters.AddWithValue("@Manam", cb_manam.Text);
                    cmd.Parameters.AddWithValue("@Ngaybatdau", dt_ngaybt.Value.Date);
                    // Kiểm tra nếu combobox chứa giá trị "A" thì isTypeA sẽ là true, ngược lại là false
                    bool isTypeA = (cb_makieu.Text == "A");
                    // Thêm tham số @Makieulop vào câu lệnh SQL với giá trị tương ứng là isTypeA
                    cmd.Parameters.AddWithValue("@Makieulop", isTypeA);

                    cmd.Parameters.AddWithValue("@MaGV", cb_magv.Text);

                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn thay đổi thông tin không!", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                        if (result == DialogResult.Yes)
                            MessageBox.Show("Sửa thông tin thành công!");

                        // Reset form
                        ResetForm();

                        // Load lại danh sách lớp sau khi sửa
                        Load_Data();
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

        private void btn_baocao_Click(object sender, EventArgs e)
        {
            CrystalReport1_lophoc rt_lophoc = new CrystalReport1_lophoc();
            try
            {
                using (SqlConnection cnn = connect.Connect())
                {
                    cnn.Open();
                    string query = "SELECT * FROM Lop"; // Thay đổi truy vấn SQL tại đây
                    SqlDataAdapter dataAdapter = new SqlDataAdapter(query, cnn);
                    DataTable dataTable = new DataTable();
                    dataAdapter.Fill(dataTable);
                    rt_lophoc.SetDataSource(dataTable); 

                    // Tạo một phiên bản của form chứa báo cáo
                    FormReport s = new FormReport();
                    s.crystalReportViewer1.ReportSource = rt_lophoc;

                    // Hiển thị form chứa báo cáo
                    s.Show();

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }
    }
}
