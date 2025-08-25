using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using Btl_hsk_Quanlydiemhocsinh.Acc_admin.Report;
using Btl_hsk_Quanlydiemhocsinh.Connectionstring;
using CrystalDecisions.Windows.Forms;
using CrystalDecisions.CrystalReports.Engine;

namespace Btl_hsk_Quanlydiemhocsinh.Acc_admin
{
    public partial class Hocsinh : Form
    {
        connect connect = new connect();
        public string Tennamhoc { get; private set; }
        public string Tenlop { get; private set; }

        public string tennguoidung;
        public string Tennguoidung
        {
            get { return tennguoidung; }
            set { tennguoidung = value; }
        }
        public Hocsinh()
        {
            InitializeComponent();
            LoadDepartmentsIntoComboBox();
            LoadDepartmentsIntoComboBox1();
            LoadDepartmentsIntoComboBox2();
            Load_Data();

            pd_timkiem.Visible = false;
            btn_update.Enabled = false;
            btn_del.Enabled = false;
            tb_mahs2.Visible = false;
            tb_tenhs2.Visible = false;
            cb_gioitinh2.Visible = false;
            tb_diachi2.Visible = false;
            tb_dantoc2.Visible = false;
            cb_namhoc2.Visible = false;
            cb_lophoc2.Visible = false;
        }

        private void Load_Data()
        {
            int ltk = Properties.Settings.Default.loaitaikhoan;
            if (ltk == 0)
            {
                try
                {
                    // Sử dụng using để đảm bảo việc giải phóng tài nguyên sau khi sử dụng
                    using (SqlConnection cnn = connect.Connect())
                    {
                        using (SqlCommand cmd = cnn.CreateCommand())
                        {
                            cnn.Open();

                            string query = "select Mahs as [Mã học sinh], Tenhs as [Tên học sinh]," +
                                " Ngaysinh  as [Ngày sinh], Gioitinh as[Giới tính], Diachi as[Địa chỉ]," +
                                " Dantoc as[Dân tộc] from Hocsinh";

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
            else
            {
                tennguoidung = Properties.Settings.Default.tennguoidung;
                string max = LayMaxTuTenNguoiDung(tennguoidung);
                if (max == null)
                {
                    MessageBox.Show("Không tìm thấy mã.");
                }
                else
                {
                    try
                    {
                        using (SqlConnection cnn = connect.Connect())
                        {
                            cnn.Open();

                            SqlCommand cmd = new SqlCommand("Tim_hocsinh", cnn);
                            cmd.CommandType = CommandType.StoredProcedure;

                            // Thêm tham số và gán giá trị
                            cmd.Parameters.AddWithValue("@MaGV", max);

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
                        string query = "SELECT DISTINCT Gioitinh FROM Hocsinh";
                        SqlCommand command = new SqlCommand(query, cnn);

                        SqlDataReader reader = command.ExecuteReader();
                        while (reader.Read())
                        {
                            cb_gioitinh.Items.Add(reader["Gioitinh"].ToString());
                            cb_gioitinh2.Items.Add(reader["Gioitinh"].ToString());
                        }
                        // Thêm giá trị mặc định vào ComboBox
                        cb_gioitinh.Items.Insert(0, "Chọn giới tính"); // Thay bằng giá trị mặc định mong muốn
                        cb_gioitinh2.Items.Insert(0, "Chọn giới tính");
                        // Chọn giá trị mặc định
                        cb_gioitinh.SelectedIndex = 0;
                        cb_gioitinh2.SelectedIndex = 0;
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
                tb_mahs.Text = row.Cells["Mã học sinh"].Value.ToString();
                tb_tenhs.Text = row.Cells["Tên học sinh"].Value.ToString();
                dt_ngaysinh.Text = row.Cells["Ngày sinh"].Value.ToString();
                cb_gioitinh.Text = row.Cells["Giới tính"].Value.ToString();
                tb_diachi.Text = row.Cells["Địa chỉ"].Value.ToString();
                tb_dantoc.Text = row.Cells["Dân tộc"].Value.ToString();

                btn_update.Enabled = true;
                btn_del.Enabled = true;
            }
        }

        private void ResetForm()
        {
            Load_Data();
            tb_mahs.Text = "";
            tb_tenhs.Text = "";

            cb_gioitinh.SelectedIndex = 0;
            tb_diachi.Text = "";
            tb_dantoc.Text = "";
        }

        private bool ValidateInput()
        {
            string prefix = tb_mahs.Text.Substring(0, 2);
            DateTime ngaySinh;
            if (DateTime.TryParse(dt_ngaysinh.Text, out ngaySinh))
            {
                // Gán giá trị DateTime cho ngaysinh.Text
                dt_ngaysinh.Text = ngaySinh.ToShortDateString(); // hoặc ngaysinh.Text = ngaySinh.ToString("dd/MM/yyyy");
            }
            else
            {
                // Xử lý lỗi khi chuỗi không thể chuyển đổi thành DateTime
                MessageBox.Show("Định dạng ngày không hợp lệ.");
                return false;
            }
            int tuoi = DateTime.Today.Year - ngaySinh.Year;
            if (string.IsNullOrEmpty(tb_mahs.Text))
            {
                MessageBox.Show("Vui lòng nhập mã học sinh");
                return false;
            }
            if (prefix != "HS")
            {
                MessageBox.Show("Mã học sinh phải bắt đầu bằng 'HS'.");
                return false; // Mã giáo viên không hợp lệ nếu không bắt đầu bằng "GV"
            }
            if (string.IsNullOrEmpty(tb_tenhs.Text))
            {
                MessageBox.Show("Vui lòng nhập tên học sinh");
                return false;
            }
            if (cb_gioitinh.SelectedIndex == 0)
            {
                MessageBox.Show("Vui lòng chọn giới tính");
                return false;
            }
            if (ngaySinh > DateTime.Today)
            {
                MessageBox.Show("Học sinh này có vẻ chưa được sinh ra:>");
                return false;
            }
            if (tuoi < 10 || tuoi > 15)
            {
                MessageBox.Show("Học sinh không đủ hoặc đã quá tuổi.");
                return false;
            }
            if (string.IsNullOrEmpty(tb_diachi.Text))
            {
                MessageBox.Show("Vui lòng nhập địa chỉ");
                return false;
            }
            if (string.IsNullOrEmpty(tb_dantoc.Text))
            {
                MessageBox.Show("Vui lòng nhập dân tộc");
                return false;
            }
            return true;
        }

        // Hàm kiểm tra xem mã lớp và tên lớp học đã tồn tại trong cơ sở dữ liệu hay không
        private bool IsMamonExists(string mahs)
        {
            try
            {
                using (SqlConnection cnn = connect.Connect())
                {
                    cnn.Open();

                    string query = "SELECT COUNT(*) FROM Hocsinh WHERE LOWER(Mahs) = LOWER(@Mahs)";
                    using (SqlCommand cmd = new SqlCommand(query, cnn))
                    {
                        cmd.Parameters.AddWithValue("@Mahs", mahs);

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

        private void btn_add_Click_1(object sender, EventArgs e)
        {
            if (!ValidateInput())
            {
                return;
            }
            try
            {
                // Kiểm tra xem mã giáo viên đã tồn tại hay không
                if (IsMamonExists(tb_mahs.Text))
                {
                    MessageBox.Show("Mã học sinh đã tồn tại trong cơ sở dữ liệu.");
                    return;
                }
                // Tạo một kết nối đến cơ sở dữ liệu
                using (SqlConnection cnn = connect.Connect())
                {
                    // Mở kết nối
                    cnn.Open();
                    // Tạo câu lệnh SQL để thêm một bản ghi mới vào cơ sở dữ liệu
                    string query = "INSERT INTO Hocsinh (Mahs, Tenhs, Ngaysinh, Gioitinh, Diachi, Dantoc) " +
                                   "VALUES (@Mahs, @Tenhs, @Ngaysinh, @Gioitinh, @Diachi, @Dantoc)";

                    // Tạo một đối tượng SqlCommand với câu lệnh SQL và kết nối
                    using (SqlCommand cmd = new SqlCommand(query, cnn))
                    {
                        // Thêm các tham số cho câu lệnh SQL
                        cmd.Parameters.AddWithValue("@Mahs", tb_mahs.Text);
                        cmd.Parameters.AddWithValue("@Tenhs", tb_tenhs.Text);
                        cmd.Parameters.AddWithValue("@Ngaysinh", dt_ngaysinh.Value.Date);
                        cmd.Parameters.AddWithValue("@Gioitinh", cb_gioitinh.Text);
                        cmd.Parameters.AddWithValue("@Diachi", tb_diachi.Text);
                        cmd.Parameters.AddWithValue("@Dantoc", tb_dantoc.Text);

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

        private void Hocsinh_Load(object sender, EventArgs e)
        {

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


        private void btn_update_Click(object sender, EventArgs e)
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
                    cmd.Parameters.AddWithValue("@Gioitinh", cb_gioitinh.Text);
                    cmd.Parameters.AddWithValue("@Diachi", tb_diachi.Text);
                    cmd.Parameters.AddWithValue("@Dantoc", tb_dantoc.Text);

                    int rowsAffected = cmd.ExecuteNonQuery();
                    // Kiểm tra rowsAffected và xử lý tùy thuộc vào giá trị của nó
                    if (rowsAffected > 0)
                    {
                        DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn thay đổi thông tin không!", "Thong bao", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                        if (result == DialogResult.Yes)
                            MessageBox.Show("Sửa thông tin thành công!");
                        // Reset form
                        ResetForm();
                        // Load lại danh sách sách sau khi sửa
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

        private void btn_del_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                DataGridViewRow selectedRow = dataGridView1.SelectedRows[0];
                if (selectedRow != null)
                {
                    // Lấy mã sách từ dòng được chọn
                    string mahs = selectedRow.Cells["Mã học sinh"].Value.ToString();

                    // Hiển thị hộp thoại xác nhận xóa
                    DialogResult result = MessageBox.Show("Bạn có chắc muốn xóa học sinh này không?", "Xác nhận", MessageBoxButtons.YesNo);
                    if (result == DialogResult.Yes)
                    {
                        try
                        {
                            using (SqlConnection cnn = connect.Connect())
                            {
                                cnn.Open();

                                string query = "DELETE FROM Hocsinh WHERE Mahs = @Mahs";
                                SqlCommand cmd = new SqlCommand(query, cnn);
                                cmd.Parameters.AddWithValue("@Mahs", mahs);

                                int rowsAffected = cmd.ExecuteNonQuery();
                                if (rowsAffected > 0)
                                {
                                    MessageBox.Show("Xóa học sinh thành công!");

                                    // Load lại danh sách sách sau khi xóa
                                    Load_Data();
                                    ResetForm();
                                }
                                else
                                {
                                    MessageBox.Show("Xóa học sinh không thành công!");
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
                MessageBox.Show("Vui lòng chọn một sách để xóa!");
            }
        }

        private void btn_baocao_Click(object sender, EventArgs e)
        {
            CrystalReport1_hocsinh rt_hocsinh = new CrystalReport1_hocsinh();
            try
            {
                using (SqlConnection cnn = connect.Connect())
                {
                    cnn.Open();
                    string query = "SELECT * FROM Hocsinh"; // Thay đổi truy vấn SQL tại đây
                    SqlDataAdapter dataAdapter = new SqlDataAdapter(query, cnn);
                    DataTable dataTable = new DataTable();
                    dataAdapter.Fill(dataTable);
                    rt_hocsinh.SetDataSource(dataTable);
                }

                // Tạo một phiên bản của form chứa báo cáo
                FormReport s = new FormReport();
                s.crystalReportViewer1.ReportSource = rt_hocsinh;

                // Hiển thị form chứa báo cáo
                s.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
        private void btn_load_Click(object sender, EventArgs e)
        {
            ResetForm();
        }

        private void btn_tim_Click(object sender, EventArgs e)
        {
            pd_timkiem.Visible = true;
        }

        
        private void btn_quaylai_Click(object sender, EventArgs e)
        {
            pd_timkiem.Visible = false;
            ResetForm();
        }
        
        private void cb_mahs_CheckedChanged(object sender, EventArgs e)
        {
            // Kiểm tra xem CheckBox đã được chọn hay không
            if (cb_mahs.Checked)
            {
                // Nếu CheckBox đã được chọn, hiển thị lại TextBox
                tb_mahs2.Visible = true;
            }
            else
            {
                // Nếu CheckBox không được chọn, ẩn TextBox
                tb_mahs2.Visible = false;
            }
        }

        private void cb_tenhs_CheckedChanged(object sender, EventArgs e)
        {
            // Kiểm tra xem CheckBox đã được chọn hay không
            if (cb_tenhs.Checked)
            {
                // Nếu CheckBox đã được chọn, hiển thị lại TextBox
                tb_tenhs2.Visible = true;
            }
            else
            {
                // Nếu CheckBox không được chọn, ẩn TextBox
                tb_tenhs2.Visible = false;
            }
        }

        private void cb_gtinh_CheckedChanged(object sender, EventArgs e)
        {
            // Kiểm tra xem CheckBox đã được chọn hay không
            if (cb_gtinh.Checked)
            {
                // Nếu CheckBox đã được chọn, hiển thị lại TextBox
                cb_gioitinh2.Visible = true;
            }
            else
            {
                // Nếu CheckBox không được chọn, ẩn TextBox
                cb_gioitinh2.Visible = false;
            }
        }

        private void cb_diachi_CheckedChanged(object sender, EventArgs e)
        {
            // Kiểm tra xem CheckBox đã được chọn hay không
            if (cb_diachi.Checked)
            {
                // Nếu CheckBox đã được chọn, hiển thị lại TextBox
                tb_diachi2.Visible = true;
            }
            else
            {
                // Nếu CheckBox không được chọn, ẩn TextBox
                tb_diachi2.Visible = false;
            }
        }

        private void cb_dantoc_CheckedChanged(object sender, EventArgs e)
        {
            // Kiểm tra xem CheckBox đã được chọn hay không
            if (cb_dantoc.Checked)
            {
                // Nếu CheckBox đã được chọn, hiển thị lại TextBox
                tb_dantoc2.Visible = true;
            }
            else
            {
                // Nếu CheckBox không được chọn, ẩn TextBox
                tb_dantoc2.Visible = false;
            }
        }

        private void cb_namhoc_CheckedChanged(object sender, EventArgs e)
        {
            // Kiểm tra xem CheckBox đã được chọn hay không
            if (cb_namhoc.Checked)
            {
                // Nếu CheckBox đã được chọn, hiển thị lại TextBox
                cb_namhoc2.Visible = true;
            }
            else
            {
                // Nếu CheckBox không được chọn, ẩn TextBox
                cb_namhoc2.Visible = false;
            }
        }

        private void cb_lophoc_CheckedChanged(object sender, EventArgs e)
        {
            // Kiểm tra xem CheckBox đã được chọn hay không
            if (cb_lophoc.Checked)
            {
                // Nếu CheckBox đã được chọn, hiển thị lại TextBox
                cb_lophoc2.Visible = true;
            }
            else
            {
                // Nếu CheckBox không được chọn, ẩn TextBox
                cb_lophoc2.Visible = false;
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

                        //Load mã khối
                        string query = "SELECT DISTINCT Tennamhoc FROM Namhoc";
                        SqlCommand command = new SqlCommand(query, cnn);

                        SqlDataReader reader = command.ExecuteReader();
                        while (reader.Read())
                        {
                            cb_namhoc2.Items.Add(reader["Tennamhoc"].ToString());
                        }
                        // Thêm giá trị mặc định vào ComboBox
                        cb_namhoc2.Items.Insert(0, "Chọn năm học"); // Thay bằng giá trị mặc định mong muốn
                        // Chọn giá trị mặc định
                        cb_namhoc2.SelectedIndex = 0;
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

                        //Load mã khối
                        string query = "SELECT DISTINCT Tenlop FROM Lop";
                        SqlCommand command = new SqlCommand(query, cnn);

                        SqlDataReader reader = command.ExecuteReader();
                        while (reader.Read())
                        {
                            cb_lophoc2.Items.Add(reader["Tenlop"].ToString());
                        }
                        // Thêm giá trị mặc định vào ComboBox
                        cb_lophoc2.Items.Insert(0, "Chọn lớp học"); // Thay bằng giá trị mặc định mong muốn
                        // Chọn giá trị mặc định
                        cb_lophoc2.SelectedIndex = 0;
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
            bool search_mahs = cb_mahs.Checked;
            bool search_tenhs = cb_tenhs.Checked;
            bool search_gioitinh = cb_gtinh.Checked;
            bool search_diachi = cb_diachi.Checked;
            bool search_dantoc = cb_dantoc.Checked;
            bool search_namhoc = cb_namhoc.Checked;
            bool search_lophoc = cb_lophoc.Checked;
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
                        string query = "SELECT hs.Mahs AS[Mã học sinh], hs.Tenhs AS[Tên học sinh]," +
                            "hs.Ngaysinh AS[Ngày sinh], hs.Gioitinh AS[Giới tính], hs.Diachi AS[Địa chỉ]," +
                            "hs.Dantoc AS[Dân tộc]" +
                            "FROM Hocsinh hs JOIN Hocsinh_Lop hs_l ON hs.Mahs = hs_l.Mahs " +
                            "JOIN Lop lh ON hs_l.Malop = lh.Malop JOIN Namhoc nh ON lh.Manam = nh.Manam WHERE 1 = 1 ";
                        if (ltk==1)
                        {
                            query += " AND lh.MaGV = @MaGV";
                            cmd.Parameters.AddWithValue("@MaGV", max);
                        }
                        if (search_mahs && !string.IsNullOrWhiteSpace(tb_mahs2.Text))
                        {
                            query += " AND hs.Mahs = @Mahs";
                            cmd.Parameters.AddWithValue("@Mahs", tb_mahs2.Text);
                        }
                        if (search_tenhs && !string.IsNullOrWhiteSpace(tb_tenhs2.Text))
                        {
                            query += " AND hs.Tenhs LIKE '%' + @Tenhs + '%'";
                            cmd.Parameters.AddWithValue("@Tenhs", tb_tenhs2.Text);
                        }
                        if (search_gioitinh && !string.IsNullOrWhiteSpace(cb_gioitinh2.Text))
                        {
                            query += " AND hs.Gioitinh LIKE '%' + @Gioitinh + '%'";
                            cmd.Parameters.AddWithValue("@Gioitinh", cb_gioitinh2.Text);
                        }
                        if (search_diachi && !string.IsNullOrWhiteSpace(tb_diachi2.Text))
                        {
                            query += " AND hs.Diachi LIKE '%' + @Diachi + '%'";
                            cmd.Parameters.AddWithValue("@Diachi", tb_diachi2.Text);
                        }
                        if (search_dantoc && !string.IsNullOrWhiteSpace(tb_dantoc2.Text))
                        {
                            query += " AND hs.Dantoc LIKE '%' + @Dantoc + '%'";
                            cmd.Parameters.AddWithValue("@Dantoc", tb_dantoc2.Text);
                        }
                        if (search_namhoc && !string.IsNullOrWhiteSpace(cb_namhoc2.Text))
                        {
                            query += " AND nh.Tennamhoc LIKE '%' + @Tennamhoc + '%'";
                            cmd.Parameters.AddWithValue("@Tennamhoc", cb_namhoc2.Text);
                        }
                        if (search_lophoc && !string.IsNullOrWhiteSpace(cb_lophoc2.Text))
                        {
                            query += " AND lh.Tenlop LIKE '%' + @Tenlop + '%'";
                            cmd.Parameters.AddWithValue("@Tenlop", cb_lophoc2.Text);
                        }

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

        private void btn_baocao2_Click(object sender, EventArgs e)
        {
            CrystalReport1_Lochocsinh rt_lochs = new CrystalReport1_Lochocsinh();
            bool search_mahs = cb_mahs.Checked;
            bool search_tenhs = cb_tenhs.Checked;
            bool search_gioitinh = cb_gtinh.Checked;
            bool search_diachi = cb_diachi.Checked;
            bool search_dantoc = cb_dantoc.Checked;
            bool search_namhoc = cb_namhoc.Checked;
            bool search_lophoc = cb_lophoc.Checked;

            try
            {
                using (SqlConnection cnn = connect.Connect())
                {
                        SqlCommand cmd = new SqlCommand("SearchHocSinh", cnn);
                        cmd.CommandType = CommandType.StoredProcedure;

                        if (search_mahs && !string.IsNullOrWhiteSpace(tb_mahs2.Text))
                        {
                            cmd.Parameters.AddWithValue("@Mahs", tb_mahs2.Text);
                        }
                        if (search_tenhs && !string.IsNullOrWhiteSpace(tb_tenhs2.Text))
                        {
                            cmd.Parameters.AddWithValue("@Tenhs", tb_tenhs2.Text);
                        }
                        if (search_gioitinh && !string.IsNullOrWhiteSpace(cb_gioitinh2.Text))
                        {
                            cmd.Parameters.AddWithValue("@Gioitinh", cb_gioitinh2.Text);
                        }
                        if (search_diachi && !string.IsNullOrWhiteSpace(tb_diachi2.Text))
                        {
                            cmd.Parameters.AddWithValue("@Diachi", tb_diachi2.Text);
                        }
                        if (search_dantoc && !string.IsNullOrWhiteSpace(tb_dantoc2.Text))
                        {
                            cmd.Parameters.AddWithValue("@Dantoc", tb_dantoc2.Text);
                        }
                        if (search_namhoc && !string.IsNullOrWhiteSpace(cb_namhoc2.Text))
                        {
                            cmd.Parameters.AddWithValue("@Tennamhoc", cb_namhoc2.Text);
                        }
                        if (search_lophoc && !string.IsNullOrWhiteSpace(cb_lophoc2.Text))
                        {
                            cmd.Parameters.AddWithValue("@Tenlop", cb_lophoc2.Text);
                        }

                        cnn.Open();
                        //cmd.CommandText = query;
                        SqlDataAdapter adapter1 = new SqlDataAdapter(cmd);
                        DataTable dataTable1 = new DataTable();
                        adapter1.Fill(dataTable1);

                        // Gán dữ liệu cho báo cáo
                        rt_lochs.SetDataSource(dataTable1);

                        // Tạo một phiên bản của form chứa báo cáo
                        FormReport s = new FormReport();
                        // Thêm CrystalReportViewer vào form
                        s.crystalReportViewer1.ReportSource = rt_lochs;

                        // Hiển thị form chứa báo cáo
                        s.Show();
                    
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }

        }
    }
}
