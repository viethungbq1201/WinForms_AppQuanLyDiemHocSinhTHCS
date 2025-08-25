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
using Btl_hsk_Quanlydiemhocsinh.Connectionstring;

namespace Btl_hsk_Quanlydiemhocsinh.Acc_admin
{
    public partial class Namhoc : Form
    {
        connect connect = new connect();
        public Namhoc()
        {
            InitializeComponent();
            Load_Data();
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

                        string query = "select Manam as [Mã năm học], Tennamhoc as [Tên năm học] from Namhoc";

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
        private void ResetForm()
        {
            tb_manam.Text = "";
            tb_tennam.Text = "";
        }
        private bool ValidateInput()
        {
            if (string.IsNullOrEmpty(tb_manam.Text))
            {
                MessageBox.Show("Vui lòng nhập mã năm học");
                return false;
            }
            if (string.IsNullOrEmpty(tb_tennam.Text))
            {
                MessageBox.Show("Vui lòng nhập tên năm học");
                return false;
            }
            return true;
        }
        // Hàm kiểm tra xem mã môn và tên môn học đã tồn tại trong cơ sở dữ liệu hay không
        private bool IsMamonExists(string manam, string tennamhoc)
        {
            try
            {
                using (SqlConnection cnn = connect.Connect())
                {
                    cnn.Open();

                    string query = "SELECT COUNT(*) FROM Namhoc WHERE LOWER(Manam) = LOWER(@Manam) OR LOWER(Tennamhoc) = LOWER(@Tennamhoc)";
                    using (SqlCommand cmd = new SqlCommand(query, cnn))
                    {
                        cmd.Parameters.AddWithValue("@Manam", manam);
                        cmd.Parameters.AddWithValue("@Tennamhoc", tennamhoc);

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
        private void Namhoc_Load(object sender, EventArgs e)
        {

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
                if (IsMamonExists(tb_manam.Text, tb_tennam.Text))
                {
                    MessageBox.Show("Năm học đã tồn tại trong cơ sở dữ liệu.");
                    return;
                }
                // Tạo một kết nối đến cơ sở dữ liệu
                using (SqlConnection cnn = connect.Connect())
                {
                    // Mở kết nối
                    cnn.Open();
                    // Tạo câu lệnh SQL để thêm một bản ghi mới vào cơ sở dữ liệu
                    string query = "INSERT INTO Namhoc (Manam,Tennamhoc) " +
                                   "VALUES (@Manam, @Tennamhoc)";

                    // Tạo một đối tượng SqlCommand với câu lệnh SQL và kết nối
                    using (SqlCommand cmd = new SqlCommand(query, cnn))
                    {
                        // Thêm các tham số cho câu lệnh SQL
                        cmd.Parameters.AddWithValue("@Manam", tb_manam.Text);
                        cmd.Parameters.AddWithValue("@Tennamhoc", tb_tennam.Text);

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
        //Namhoc formnam = new Namhoc();
        private void btn_exit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btn_del_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                DataGridViewRow selectedRow = dataGridView1.SelectedRows[0];
                if (selectedRow != null)
                {
                    // Lấy mã sách từ dòng được chọn
                    string manam = selectedRow.Cells["Mã năm học"].Value.ToString();

                    // Hiển thị hộp thoại xác nhận xóa
                    DialogResult result = MessageBox.Show("Bạn có chắc muốn xóa bỏ năm học này không?", "Xác nhận", MessageBoxButtons.YesNo);
                    if (result == DialogResult.Yes)
                    {
                        try
                        {
                            using (SqlConnection cnn = connect.Connect())
                            {
                                cnn.Open();

                                string query = "DELETE FROM Namhoc WHERE Manam = @Manam";
                                SqlCommand cmd = new SqlCommand(query, cnn);
                                cmd.Parameters.AddWithValue("@Manam", manam);

                                int rowsAffected = cmd.ExecuteNonQuery();
                                if (rowsAffected > 0)
                                {
                                    MessageBox.Show("Xóa năm học thành công!");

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
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                tb_manam.Text = row.Cells["Mã năm học"].Value.ToString();
                tb_tennam.Text = row.Cells["Tên năm học"].Value.ToString();
            }
        }

        private void tb_manam_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
