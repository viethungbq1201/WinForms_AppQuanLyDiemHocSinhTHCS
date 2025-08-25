using System;
using System.Data.SqlClient;

namespace Btl_hsk_Quanlydiemhocsinh.Connectionstring
{
    class connect
    {
        string cnect = @"Data Source=DESKTOP-VSPHR0N;Initial Catalog=Btl_Quanlydiemhocsinh;Integrated Security=True";

        public connect()
        {
        }

        public connect(string cnn)
        {
            this.cnect = cnn;
        }

        
        public SqlConnection Connect()
        {
            SqlConnection Connection = new SqlConnection(cnect);
            return Connection;
        }

    }
}

