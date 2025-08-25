using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.Text.RegularExpressions;
using Btl_hsk_Quanlydiemhocsinh.Connectionstring;
using Btl_hsk_Quanlydiemhocsinh.Acc_admin.Report;

namespace Btl_hsk_Quanlydiemhocsinh.Acc_admin
{
    public partial class Giaovien : Form
    {
        connect connect = new connect();
        public string tennguoidung;
        public string Tennguoidung
        {
            get { return tennguoidung; }
            set { tennguoidung = value; }
        }
        public Giaovien()
        {
            InitializeComponent();
            Load_Data();
            pd_timkiem.Visible = false;
            btn_update.Enabled = false;
            btn_del.Enabled = false;

            magv1.Visible = false;
            tengv2.Visible = false;
            pd_gt.Visible = false;
            tenmon.Visible = false;
        }

        private void Giaovien_Load(object sender, EventArgs e)
        {
        }

        private void Load_Data()
        {
            ResetForm();
            try
            {
                // Sử dụng using để đảm bảo việc giải phóng tài nguyên sau khi sử dụng
                using (SqlConnection cnn = connect.Connect())
                {
                    using (SqlCommand cmd = cnn.CreateCommand())
                    {
                        cnn.Open();

                        string query = "select MaGV as [Mã giáo viên], TenGV as [Tên giáo viên], Gioitinh  as [Giới tính], Ngaysinh as[Ngày sinh],Diachi as [Địa chỉ], Sodt as [Điện thoại],Mamon as [Mã môn] from Giaovien";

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
                magv.Text = row.Cells["Mã giáo viên"].Value.ToString();
                tengv.Text = row.Cells["Tên giáo viên"].Value.ToString();

                // Lấy giá trị DateTime từ cột "Ngaysinh" của dòng row trong DataGridView
                DateTime ngaySinh = (DateTime)row.Cells["Ngày sinh"].Value;
                // Hiển thị ngày/tháng/năm trong TextBox
                ngaysinh.Text = ngaySinh.ToString("dd/MM/yyyy");
                diachi.Text = row.Cells["Địa chỉ"].Value.ToString();
                sodt.Text = row.Cells["Điện thoại"].Value.ToString();
                mamon.Text = row.Cells["Mã môn"].Value.ToString();

                string gioiTinh = row.Cells["Giới tính"].Value.ToString();
                if (gioiTinh == "Nam")
                {
                    rd_nam.Checked = true;
                }
                else if (gioiTinh == "Nữ")
                {
                    rd_nu.Checked = true;
                }
                btn_update.Enabled = true;
                btn_del.Enabled = true;
            }
        }

        private void ResetForm()
        {
            magv.Text = "";
            tengv.Text = "";
            ngaysinh.Text = "";
            diachi.Text = "";
            sodt.Text = "";
            mamon.Text = "";

            rd_nam.Checked = false;
            rd_nu.Checked = false;

            magv1.Text = "";
            tengv2.Text = "";
            tenmon.Text = "";

            nam.Checked = false;
            nu.Checked = false;

            cb_magv.Checked = false;
            cb_tengv.Checked = false;
            cb_gioitinh.Checked = false;
            cb_mon.Checked = false;
        }
        private bool ValidateInput()
        {       
            string phoneNumber = sodt.Text;
            string prefix = magv.Text.Substring(0, 2);
            DateTime ngaySinh;
            if (DateTime.TryParse(ngaysinh.Text, out ngaySinh))
            {
                // Gán giá trị DateTime cho ngaysinh.Text
                ngaysinh.Text = ngaySinh.ToShortDateString(); // hoặc ngaysinh.Text = ngaySinh.ToString("dd/MM/yyyy");
            }
            else
            {
                // Xử lý lỗi khi chuỗi không thể chuyển đổi thành DateTime
                MessageBox.Show("Định dạng ngày không hợp lệ.");
                return false;
            }
            int tuoi = DateTime.Today.Year - ngaySinh.Year;
            if (prefix != "GV")
            {
                MessageBox.Show("Mã giáo viên không hợp lệ nếu không bắt đầu bằng GV.");
                return false; // Mã giáo viên không hợp lệ nếu không bắt đầu bằng "GV"
            }
            if (string.IsNullOrEmpty(magv.Text) || magv.Text.Length > 5)
            {
                MessageBox.Show("Mã giáo viên chưa được nhập hoặc số kí tự vượt quá 6.");
                return false;
            }
            if (string.IsNullOrEmpty(tengv.Text))
            {
                MessageBox.Show("Vui lòng nhập Tên giáo viên.");
                return false;
            }
            if (!rd_nam.Checked && !rd_nu.Checked)
            {
                MessageBox.Show("Vui lòng chọn giới tính.");
                return false;
            }
            if (string.IsNullOrEmpty(ngaysinh.Text))
            {
                MessageBox.Show("Vui lòng nhập Ngày sinh.");
                return false;
            }
            if (ngaySinh > DateTime.Today)
            {
                MessageBox.Show("Ngày sinh không được lớn hơn ngày hiện tại.");
                return false;
            }
            if (tuoi < 22)
            {
                MessageBox.Show("Giáo viên phải trên 22 tuổi.");
                return false;
            }
            if (string.IsNullOrEmpty(diachi.Text))
            {
                MessageBox.Show("Vui lòng nhập Địa chỉ.");
                return false;
            }
            if (string.IsNullOrEmpty(sodt.Text))
            {
                MessageBox.Show("Vui lòng nhập Số điện thoại.");
                return false;
            }
            foreach (char c in phoneNumber)
            {
                if (!char.IsDigit(c))
                {
                    MessageBox.Show("Số điện thoại không được chứa các kí tự đặc biệt hoặc chữ!!!");
                    return false; // Trả về false nếu tìm thấy kí tự không phải số
                }
            }
            if (string.IsNullOrEmpty(phoneNumber) || phoneNumber.Length != 10)
            {
                MessageBox.Show("Số điện thoại phải đúng 10 kí tự!");
                return false; // Số điện thoại không hợp lệ nếu không đủ 10 chữ số
            }
            if (string.IsNullOrEmpty(mamon.Text))
            {
                MessageBox.Show("Vui lòng nhập Mã môn học.");
                return false;
            }
            // Kiểm tra xem mã môn có tồn tại trong bảng môn học hay không
            string query = "SELECT COUNT(*) FROM Monhoc WHERE Mamon = @Mamon";
            using (SqlConnection cnn = connect.Connect())
            {
                using (SqlCommand cmd = new SqlCommand(query, cnn))
                {
                    cmd.Parameters.AddWithValue("@Mamon", mamon.Text);

                    try
                    {
                        cnn.Open();
                        int count = (int)cmd.ExecuteScalar();

                        if (count == 0)
                        {
                            MessageBox.Show("Mã môn học không tồn tại.");
                            return false;
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi: " + ex.Message);
                        return false;
                    }
                }
            }
            return true;
        }
        // Hàm kiểm tra xem mã giáo viên đã tồn tại trong cơ sở dữ liệu hay không
        private bool IsMaGVExists(string maGV)
        {
            try
            {
                using (SqlConnection cnn = connect.Connect())
                {
                    cnn.Open();

                    string query = "SELECT COUNT(*) FROM Giaovien WHERE MaGV = @MaGV";
                    using (SqlCommand cmd = new SqlCommand(query, cnn))
                    {
                        cmd.Parameters.AddWithValue("@MaGV", maGV);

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
        private void button1_Click(object sender, EventArgs e)
        {
            if (!ValidateInput())
            {
                return;
            }
            try
            {
                // Kiểm tra xem mã giáo viên đã tồn tại hay không
                if (IsMaGVExists(magv.Text))
                {
                    MessageBox.Show("Mã giáo viên đã tồn tại trong cơ sở dữ liệu.");
                    return;
                }
                // Tạo một kết nối đến cơ sở dữ liệu
                using (SqlConnection cnn = connect.Connect())
                {
                    // Mở kết nối
                    cnn.Open();
                    // Tạo câu lệnh SQL để thêm một bản ghi mới vào cơ sở dữ liệu
                    string query = "INSERT INTO Giaovien (MaGV, TenGV, GioiTinh, Ngaysinh, Diachi, Sodt, Mamon) " +
                                   "VALUES (@MaGV, @TenGV,@GioiTinh, @Ngaysinh, @Diachi, @Sodt, @Mamon)";

                    // Tạo một đối tượng SqlCommand với câu lệnh SQL và kết nối
                    using (SqlCommand cmd = new SqlCommand(query, cnn))
                    {
                        // Thêm các tham số cho câu lệnh SQL
                        cmd.Parameters.AddWithValue("@MaGV", magv.Text);
                        cmd.Parameters.AddWithValue("@TenGV", tengv.Text);
                        cmd.Parameters.AddWithValue("@GioiTinh", rd_nam.Checked ? "Nam" : "Nữ");
                        cmd.Parameters.AddWithValue("@Ngaysinh", ngaysinh.Text);
                        cmd.Parameters.AddWithValue("@Diachi", diachi.Text);
                        cmd.Parameters.AddWithValue("@Sodt", sodt.Text);
                        cmd.Parameters.AddWithValue("@Mamon", mamon.Text);
                        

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

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection cnn = connect.Connect())
                {
                    cnn.Open();
                    string query = "UPDATE Giaovien SET TenGV = @TenGV, Gioitinh = @Gioitinh,Ngaysinh = @Ngaysinh, Diachi = @Diachi, " +
                        "Sodt = @Sodt, Mamon = @Mamon Where MaGV = @MaGV; ";

                    SqlCommand cmd = new SqlCommand(query, cnn);
                    cmd.Parameters.AddWithValue("@MaGV", magv.Text);
                    cmd.Parameters.AddWithValue("@TenGV", tengv.Text);
                    cmd.Parameters.AddWithValue("@Gioitinh", rd_nam.Checked ? "Nam" : "Nữ");

                    // Chuyển đổi chuỗi ngày tháng từ TextBox sang kiểu DateTime
                    DateTime ngaySinh;
                    if (DateTime.TryParseExact(ngaysinh.Text, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out ngaySinh))
                    {
                        cmd.Parameters.AddWithValue("@Ngaysinh", ngaySinh);
                    }
                    else
                    {
                        MessageBox.Show("Ngày sinh không hợp lệ! Vui lòng nhập theo định dạng dd/MM/yyyy.");
                        return;
                    }

                    cmd.Parameters.AddWithValue("@Diachi", diachi.Text);
                    cmd.Parameters.AddWithValue("@Sodt", sodt.Text);
                    cmd.Parameters.AddWithValue("@Mamon", mamon.Text);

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

        private void button3_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                DataGridViewRow selectedRow = dataGridView1.SelectedRows[0];
                if (selectedRow != null)
                {
                    // Lấy mã sách từ dòng được chọn
                    string magv = selectedRow.Cells["Mã giáo viên"].Value.ToString();

                    // Hiển thị hộp thoại xác nhận xóa
                    DialogResult result = MessageBox.Show("Bạn có chắc muốn xóa giáo viên này không?", "Xác nhận", MessageBoxButtons.YesNo);
                    if (result == DialogResult.Yes)
                    {
                        try
                        {
                            using (SqlConnection cnn = connect.Connect())
                            {
                                cnn.Open();

                                string query = "DELETE FROM Giaovien WHERE MaGV = @MaGV";
                                SqlCommand cmd = new SqlCommand(query, cnn);
                                cmd.Parameters.AddWithValue("@MaGV", magv);

                                int rowsAffected = cmd.ExecuteNonQuery();
                                if (rowsAffected > 0)
                                {
                                    MessageBox.Show("Xóa giáo viên thành công!");

                                    // Load lại danh sách sách sau khi xóa
                                    Load_Data();
                                    ResetForm();
                                }
                                else
                                {
                                    MessageBox.Show("Xóa giáo viên không thành công!");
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

        private void btn_timkiem_Click(object sender, EventArgs e)
        {
            pd_timkiem.Visible = true;
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btn_thoat_Click(object sender, EventArgs e)
        {
            pd_timkiem.Visible = false;
            Load_Data();
        }

        private void cb_magv_CheckedChanged_1(object sender, EventArgs e)
        {
            // Kiểm tra xem CheckBox đã được chọn hay không
            if (cb_magv.Checked)
            {
                // Nếu CheckBox đã được chọn, hiển thị lại TextBox
                magv1.Visible = true;
            }
            else
            {
                // Nếu CheckBox không được chọn, ẩn TextBox
                magv1.Visible = false;
            }
        }

        private void cb_tengv_CheckedChanged(object sender, EventArgs e)
        {
            // Kiểm tra xem CheckBox đã được chọn hay không
            if (cb_tengv.Checked)
            {
                // Nếu CheckBox đã được chọn, hiển thị lại TextBox
                tengv2.Visible = true;
            }
            else
            {
                // Nếu CheckBox không được chọn, ẩn TextBox
                tengv2.Visible = false;
            }
        }

        private void cb_gioitinh_CheckedChanged(object sender, EventArgs e)
        {
            // Kiểm tra xem CheckBox đã được chọn hay không
            if (cb_gioitinh.Checked)
            {
                // Nếu CheckBox đã được chọn, hiển thị lại TextBox
                pd_gt.Visible = true;
            }
            else
            {
                // Nếu CheckBox không được chọn, ẩn TextBox
                pd_gt.Visible = false;
            }
        }

        private void cb_mon_CheckedChanged(object sender, EventArgs e)
        {
            // Kiểm tra xem CheckBox đã được chọn hay không
            if (cb_mon.Checked)
            {
                // Nếu CheckBox đã được chọn, hiển thị lại TextBox
                tenmon.Visible = true;
            }
            else
            {
                // Nếu CheckBox không được chọn, ẩn TextBox
                tenmon.Visible = false;
            }
        }
        
        private void TimKiemGiaoVien()
        {
            bool search_magv = cb_magv.Checked;
            bool search_tengv = cb_tengv.Checked;
            bool search_gioitinh = cb_gioitinh.Checked;
            bool search_tenmon = cb_mon.Checked;
            try
            {
                using (SqlConnection cnn = connect.Connect())
                {
                    using (SqlCommand cmd = cnn.CreateCommand())
                    {
                        cnn.Open();
                        string query = "SELECT gv.MaGV as [Mã giáo viên], gv.TenGV as [Tên giáo viên], " +
                            "gv.Gioitinh as [Giới tính], gv.Ngaysinh as [Ngày sinh], gv.Diachi as [Địa chỉ]" +
                            ", gv.Sodt as [Số điện thoại], mh.Tenmonhoc as [Tên môn học] FROM Giaovien gv " +
                             "JOIN Monhoc mh ON gv.Mamon = mh.Mamon WHERE 1 = 1";

                        if (search_magv && !string.IsNullOrWhiteSpace(magv1.Text))
                        {
                            query += " AND gv.MaGV = @MaGV";
                            cmd.Parameters.AddWithValue("@MaGV", magv1.Text);
                        }
                        if (search_tengv && !string.IsNullOrWhiteSpace(tengv2.Text))
                        {
                            query += " AND gv.TenGV LIKE '%' + @TenGV + '%'";
                            cmd.Parameters.AddWithValue("@TenGV", tengv2.Text);
                        }
                        if (search_gioitinh)
                        {
                            if (nam.Checked)
                            {
                                query += " AND gv.Gioitinh = 'Nam'";
                            }
                            else if (nu.Checked)
                            {
                                query += " AND gv.Gioitinh = N'Nữ'";
                            }
                            else
                            {
                                MessageBox.Show("Vui lòng chọn giới tính.");
                                return;
                            }
                        }
                        if (search_tenmon && !string.IsNullOrWhiteSpace(tenmon.Text))
                        {
                            query += " AND mh.Tenmonhoc LIKE '%' + @Tenmonhoc + '%'";
                            cmd.Parameters.AddWithValue("@Tenmonhoc", tenmon.Text);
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
                            MessageBox.Show("Không tìm thấy giáo viên phù hợp.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
        
        private void btn_xacnhan_Click_1(object sender, EventArgs e)
        {
            //bool search_magv = cb_magv.Checked;
            //bool search_tengv = cb_tengv.Checked;
            //bool search_gioitinh = cb_gioitinh.Checked;
            //bool search_monhoc = cb_mon.Checked;

            //try
            //{
            //    using(SqlConnection cnn = connect.Connect())
            //    {
            //        cnn.Open();

            //        SqlCommand cmd = new SqlCommand("searchGiaoVien", cnn);
            //        cmd.CommandType = CommandType.StoredProcedure;
            //        if (search_magv && !string.IsNullOrWhiteSpace(magv1.Text))
            //        {
            //            cmd.Parameters.AddWithValue("@magv", magv1.Text);
            //        }
            //        if (search_tengv && !string.IsNullOrWhiteSpace(tengv2.Text))
            //        {
            //            cmd.Parameters.AddWithValue("@tengv", tengv2.Text);
            //        }
            //        if (search_gioitinh && !string.IsNullOrWhiteSpace(cb_gioitinh.Text))
            //        {
            //            cmd.Parameters.AddWithValue("@gioitinh", cb_gioitinh.Text);
            //        }
            //        if (search_monhoc && !string.IsNullOrWhiteSpace(tenmon.Text))
            //        {
            //            cmd.Parameters.AddWithValue("@tenmon", tenmon.Text);
            //        }

            //        SqlDataAdapter da = new SqlDataAdapter(cmd);
            //        DataTable dt = new DataTable();
            //        da.Fill(dt);

            //        if (dt.Rows.Count > 0)
            //        {
            //            dataGridView1.DataSource = dt;
            //        }
            //    }
            //}
            //catch ()
            //{

            //}
            TimKiemGiaoVien();


        }

        private void btnBaoCao_Click(object sender, EventArgs e)
        {
            CrystalReport1_GiaoVien report_GiaoVien = new CrystalReport1_GiaoVien();
            try
            {
                using(SqlConnection cnn = connect.Connect())
                {
                    cnn.Open();
                    string qry = "select * from Giaovien";
                    SqlDataAdapter da = new SqlDataAdapter(qry, cnn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    report_GiaoVien.SetDataSource(dt);
                }

                // Tạo một phiên bản của form chứa báo cáo
                FormReport fR = new FormReport();
                fR.crystalReportViewer1.ReportSource = report_GiaoVien;

                // Hiên thị form chứa báo cáo
                fR.Show();
            }
            catch (Exception ex) { Console.WriteLine(ex.Message); }
        }

        private void btnBaoCao2_Click(object sender, EventArgs e)
        {
            CrystalReport1_LocGiaovien report_LocGiaoVien = new CrystalReport1_LocGiaovien();
            bool search_magv = cb_magv.Checked;
            bool search_tengv = cb_tengv.Checked;
            bool search_gioitinh = cb_gioitinh.Checked;
            bool search_monhoc = cb_mon.Checked;

            try {
                using(SqlConnection cnn = connect.Connect())
                {
                    SqlCommand cmd = new SqlCommand("searchGiaoVien", cnn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    if(search_magv && !string.IsNullOrWhiteSpace(magv1.Text))
                    {
                        cmd.Parameters.AddWithValue("@MaGV", magv1.Text);
                    }
                    if(search_tengv && !string.IsNullOrWhiteSpace(tengv2.Text))
                    {
                        cmd.Parameters.AddWithValue("@TenGV", tengv2.Text);
                    }
                    if (search_gioitinh)
                    {
                        string gioitinh = "";
                        if (nam.Checked) gioitinh = "Nam";
                        if (nu.Checked) gioitinh = "Nữ";

                        if (!string.IsNullOrEmpty(gioitinh))
                        {
                            cmd.Parameters.AddWithValue("@GioiTinh", gioitinh);
                        }
                    }

                    if (search_monhoc && !string.IsNullOrWhiteSpace(tenmon.Text))
                    {
                        cmd.Parameters.AddWithValue("@Tenmonhoc", tenmon.Text);
                    }

                    cnn.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    // gán dữ liệu cho báo cáo
                    report_LocGiaoVien.SetDataSource(dt);

                    // khởi tạo form báo cáo 
                    FormReport rpt = new FormReport();
                    // them crytalReportViewer vào form 
                    rpt.crystalReportViewer1.ReportSource = report_LocGiaoVien;

                    rpt.Show();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}
