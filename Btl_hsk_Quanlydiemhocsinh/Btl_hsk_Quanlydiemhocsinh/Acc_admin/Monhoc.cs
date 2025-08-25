using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using Btl_hsk_Quanlydiemhocsinh.Acc_admin.Report;
using Btl_hsk_Quanlydiemhocsinh.Connectionstring;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Windows.Forms;

namespace Btl_hsk_Quanlydiemhocsinh.Acc_admin
{
    public partial class Monhoc : Form
    {
        connect connect = new connect();
        public Monhoc()
        {
            InitializeComponent();
            Load_Data();
            update.Enabled = false;
            del.Enabled = false;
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

                        string query = "select Mamon as [Mã môn học], Tenmonhoc as [Tên môn học], Sotiet  as [Số tiết], Heso as[Hệ số] from Monhoc";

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
                mamon.Text = row.Cells["Mã môn học"].Value.ToString();
                tenmon.Text = row.Cells["Tên môn học"].Value.ToString();
                sotiet.Text = row.Cells["Số tiết"].Value.ToString();
                heso.Text = row.Cells["Hệ số"].Value.ToString();

                update.Enabled = true;
                del.Enabled = true;
            }
        }
        private void ResetForm()
        {
            mamon.Text = "";
            tenmon.Text = "";
            sotiet.Text = "";
            heso.Text = "";
        }
        private bool ValidateInput()
        {
            if (string.IsNullOrEmpty(mamon.Text))
            {
                MessageBox.Show("Vui lòng nhập mã môn học");
                return false;
            }
            if (string.IsNullOrEmpty(tenmon.Text))
            {
                MessageBox.Show("Vui lòng nhập tên môn học");
                return false;
            }
            if (string.IsNullOrEmpty(sotiet.Text))
            {
                MessageBox.Show("Vui lòng nhập số tiết học");
                return false;
            }
            if (string.IsNullOrEmpty(heso.Text))
            {
                MessageBox.Show("Vui lòng nhập hệ số môn ");
                return false;
            }
            return true;
        }
        // Hàm kiểm tra xem mã môn và tên môn học đã tồn tại trong cơ sở dữ liệu hay không
        private bool IsMamonExists(string mamon, string tenMonHoc)
        {
            try
            {
                using (SqlConnection cnn = connect.Connect())
                {
                    cnn.Open();

                    string query = "SELECT COUNT(*) FROM Monhoc WHERE LOWER(Mamon) = LOWER(@Mamon) OR LOWER(TenMonHoc) = LOWER(@TenMonHoc)";
                    using (SqlCommand cmd = new SqlCommand(query, cnn))
                    {
                        cmd.Parameters.AddWithValue("@Mamon", mamon);
                        cmd.Parameters.AddWithValue("@TenMonHoc", tenMonHoc);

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

        private void add_Click(object sender, EventArgs e)
        {
            if (!ValidateInput())
            {
                return;
            }
            try
            {
                // Kiểm tra xem mã giáo viên đã tồn tại hay không
                if (IsMamonExists(mamon.Text,tenmon.Text))
                {
                    MessageBox.Show("Mã môn học và tên môn học đã tồn tại trong cơ sở dữ liệu.");
                    return;
                }
                // Tạo một kết nối đến cơ sở dữ liệu
                using (SqlConnection cnn = connect.Connect())
                {
                    // Mở kết nối
                    cnn.Open();
                    // Tạo câu lệnh SQL để thêm một bản ghi mới vào cơ sở dữ liệu
                    string query = "INSERT INTO Monhoc (Mamon, Tenmonhoc, Sotiet, Heso) " +
                                   "VALUES (@Mamon, @Tenmonhoc,@Sotiet, @Heso)";

                    // Tạo một đối tượng SqlCommand với câu lệnh SQL và kết nối
                    using (SqlCommand cmd = new SqlCommand(query, cnn))
                    {
                        // Thêm các tham số cho câu lệnh SQL
                        cmd.Parameters.AddWithValue("@Mamon", mamon.Text);
                        cmd.Parameters.AddWithValue("@Tenmonhoc", tenmon.Text);
                        cmd.Parameters.AddWithValue("@Sotiet", sotiet.Text);
                        cmd.Parameters.AddWithValue("@Heso", heso.Text);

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

        private void update_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection cnn = connect.Connect())
                {
                    cnn.Open();
                    string query = "UPDATE Monhoc SET Tenmonhoc = @Tenmonhoc, Sotiet = @Sotiet,Heso = @Heso Where Mamon = @Mamon;";

                    SqlCommand cmd = new SqlCommand(query, cnn);
                    cmd.Parameters.AddWithValue("@Mamon", mamon.Text);
                    cmd.Parameters.AddWithValue("@Tenmonhoc", tenmon.Text);
                    cmd.Parameters.AddWithValue("@Sotiet", sotiet.Text);
                    cmd.Parameters.AddWithValue("@Heso", heso.Text);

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

        private void del_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                DataGridViewRow selectedRow = dataGridView1.SelectedRows[0];
                if (selectedRow != null)
                {
                    // Lấy mã sách từ dòng được chọn
                    string mamon = selectedRow.Cells["Mã môn học"].Value.ToString();

                    // Hiển thị hộp thoại xác nhận xóa
                    DialogResult result = MessageBox.Show("Bạn có chắc muốn xóa bỏ môn học này không?", "Xác nhận", MessageBoxButtons.YesNo);
                    if (result == DialogResult.Yes)
                    {
                        try
                        {
                            using (SqlConnection cnn = connect.Connect())
                            {
                                cnn.Open();

                                string query = "DELETE FROM Monhoc WHERE Mamon = @Mamon";
                                SqlCommand cmd = new SqlCommand(query, cnn);
                                cmd.Parameters.AddWithValue("@Mamon", mamon);

                                int rowsAffected = cmd.ExecuteNonQuery();
                                if (rowsAffected > 0)
                                {
                                    MessageBox.Show("Xóa môn học thành công!");

                                    // Load lại danh sách sách sau khi xóa
                                    Load_Data();
                                    ResetForm();
                                }
                                else
                                {
                                    MessageBox.Show("Xóa không thành công!");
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
                MessageBox.Show("Vui lòng chọn một môn học để xóa!");
            }
        }
        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void search_Click(object sender, EventArgs e)
        {
            // Khởi tạo câu truy vấn cơ bảns
            string query = "SELECT Mamon AS [Mã môn học], Tenmonhoc AS [Tên môn học], Sotiet AS [Số tiết], Heso AS [Heso] FROM Monhoc";

            // Khởi tạo danh sách điều kiện tìm kiếm
            List<string> conditions = new List<string>();

            // Thêm điều kiện tìm kiếm vào danh sách nếu ô tìm kiếm tương ứng không trống
            if (!string.IsNullOrEmpty(mamon.Text))
            {
                conditions.Add("Mamon LIKE @Mamon");
            }
            if (!string.IsNullOrEmpty(tenmon.Text))
            {
                conditions.Add("Tenmonhoc LIKE @Tenmonhoc");
            }
            if (!string.IsNullOrEmpty(sotiet.Text))
            {
                conditions.Add("Sotiet LIKE @Sotiet");
            }
            if (!string.IsNullOrEmpty(heso.Text))
            {
                conditions.Add("Heso LIKE @Heso ");
            }
            // Thêm các điều kiện tìm kiếm khác ở đây (nếu có)

            // Nếu có ít nhất một điều kiện tìm kiếm, thêm phần WHERE vào câu truy vấn
            if (conditions.Count > 0)
            {
                query += " WHERE " + string.Join(" AND ", conditions);
            }

            // Khởi tạo và mở kết nối tới cơ sở dữ liệu
            using (SqlConnection cnn = connect.Connect())
            {
                using (SqlCommand command = new SqlCommand(query, cnn))
                {
                    // Thêm tham số cho mỗi điều kiện tìm kiếm
                    if (!string.IsNullOrEmpty(mamon.Text))
                    {
                        command.Parameters.AddWithValue("@Mamon", "%" + mamon.Text + "%");
                    }
                    if (!string.IsNullOrEmpty(tenmon.Text))
                    {
                        command.Parameters.AddWithValue("@Tenmonhoc", "%" + tenmon.Text + "%");
                    }

                    if (!string.IsNullOrEmpty(sotiet.Text))
                    {
                        command.Parameters.AddWithValue("@Sotiet", "%" + sotiet.Text + "%");
                    }
                    if (!string.IsNullOrEmpty(heso.Text))
                    {
                        command.Parameters.AddWithValue("@Heso", "%" + heso.Text + "%");
                    }
                    // Thêm các tham số cho các điều kiện tìm kiếm khác ở đây (nếu có)

                    // Mở kết nối và thực hiện truy vấn
                    try
                    {
                        cnn.Open();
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

        private void button1_Click(object sender, EventArgs e)
        {
            // Reset form
            ResetForm();
            // Tải lại dữ liệu vào DataGridView để cập nhật
            Load_Data();
        }

        private void Monhoc_Load(object sender, EventArgs e)
        {

        }

        private void baocao_Click(object sender, EventArgs e)
        {
            CrystalReport1_Monhoc rt_monhoc = new CrystalReport1_Monhoc();
            try
            {
                using (SqlConnection cnn = connect.Connect())
                {
                    SqlCommand cmd = new SqlCommand("searchMonHoc", cnn);
                    cmd.CommandType = CommandType.StoredProcedure;

                    // Lọc theo mã môn nếu người dùng nhập
                    if (!string.IsNullOrWhiteSpace(mamon.Text))
                    {
                        cmd.Parameters.AddWithValue("@mamh", mamon.Text);
                    }

                    // Lọc theo tên môn nếu người dùng nhập
                    if (!string.IsNullOrWhiteSpace(tenmon.Text))
                    {
                        cmd.Parameters.AddWithValue("@tenmh", tenmon.Text);
                    }

                    // Lọc theo số tiết nếu người dùng nhập
                    if (!string.IsNullOrWhiteSpace(sotiet.Text))
                    {
                        cmd.Parameters.AddWithValue("@sotiet", sotiet.Text);
                    }

                    // Lọc theo hệ số nếu người dùng nhập
                    if (!string.IsNullOrWhiteSpace(heso.Text))
                    {
                        cmd.Parameters.AddWithValue("@heso", heso.Text);
                    }

                    cnn.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    // Gán dữ liệu cho báo cáo
                    rt_monhoc.SetDataSource(dt);

                    // Khởi tạo form báo cáo
                    FormReport rpt = new FormReport();
                    rpt.crystalReportViewer1.ReportSource = rt_monhoc;

                    rpt.Show();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tạo báo cáo: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
