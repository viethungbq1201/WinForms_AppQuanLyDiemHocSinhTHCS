using System;
using System.Data.SqlClient;
using Btl_hsk_Quanlydiemhocsinh.Connectionstring;

namespace Btl_hsk_Quanlydiemhocsinh.Xulydulieu.Xulydangnhap
{
    class Dangnhap
    {
        private int loaitaikhoan;
        private string tennguoidung;
        Connectionstring.connect connect = new Connectionstring.connect();


        public Dangnhap()
        {
        }

        public Dangnhap(int loaitaikhoan, string tennguoidung, connect connect)
        {
            this.loaitaikhoan = loaitaikhoan;
            this.tennguoidung = tennguoidung;
            this.connect = connect;
        }
        public int Loaitaikhoan
        {
            set { loaitaikhoan = value; }
            get
            {
                return loaitaikhoan;
            }
        }
        public string Tennguoidung
        {
            set { tennguoidung = value; }
            get
            {
                return tennguoidung;
            }
        }


        public bool kiemtraDangnhap(string Tendangnhap, string matkhau)
        {

            string kiemtrataikhoan = "Dangnhaptk";

            using (SqlConnection connection = connect.Connect())
            {
                using (SqlCommand command = connection.CreateCommand())
                {
                    connection.Open();
                    command.CommandType = System.Data.CommandType.StoredProcedure;
                    command.CommandText = kiemtrataikhoan;
                    command.Parameters.AddWithValue("@Tendn", Tendangnhap);
                    command.Parameters.AddWithValue("@Matkhau", matkhau);
                    SqlDataReader dr;

                    dr = command.ExecuteReader();
                    while (dr.Read())
                    {
                        loaitaikhoan = int.Parse(dr["loaitaikhoan"].ToString());
                        Properties.Settings.Default.loaitaikhoan = loaitaikhoan;
                        Properties.Settings.Default.Save();
                        tennguoidung = dr["Tennguoidung"].ToString();
                    }
                    if (dr.HasRows)
                    {
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                    connection.Close();
                }
            }
        }
    }
}
