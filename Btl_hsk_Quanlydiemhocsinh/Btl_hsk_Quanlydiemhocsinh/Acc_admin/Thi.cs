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
using Btl_hsk_Quanlydiemhocsinh.Connectionstring;
using Btl_hsk_Quanlydiemhocsinh.Acc_admin.Report;

namespace Btl_hsk_Quanlydiemhocsinh.Acc_admin
{
    public partial class Thi : Form
    {

        connect connect = new connect();
        public string tennguoidung;
        public string Tennguoidung
        {
            get { return tennguoidung; }
            set { tennguoidung = value; }
        }

        public Thi()
        {
            InitializeComponent();
            Load_Data();
        }

        private void Thi_Load(object sender, EventArgs e)
        {
            
        }

        private void Load_Data()
        {
            try
            {
                using (SqlConnection cnn = connect.Connect())
                {
                    using (SqlCommand cmd = cnn.CreateCommand())
                    {
                        cnn.Open();
                        string query = "SELECT * FROM Thi";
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
                tb_Monhoc.Text = row.Cells["Mã giáo viên"].Value.ToString();
            }
            
        }

        private void timKiemMonhoc()
        {
            try
            {
                using (SqlConnection cnn = connect.Connect())
                {
                    using (SqlCommand cmd = cnn.CreateCommand())
                    {
                        cnn.Open();
                        string query = "SELECT * FROM Thi WHERE 1=1";
                        if (!string.IsNullOrEmpty(tb_Monhoc.Text))
                        {
                            query += "AND Thi.Tenmon = @Tenmon";
                            cmd.Parameters.AddWithValue("@Tenmon", tb_Monhoc.Text);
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
                            MessageBox.Show("Không tìm thấy học sinh phù hợp.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            timKiemMonhoc();
        }
    }
}
