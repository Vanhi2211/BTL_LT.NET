using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace QLChoThueThietBi.Class
{
    internal class Functions
    {
        public static SqlConnection Conn;
        public static string connString;
        public static void Connect()
        {
            connString = "Data Source=DESKTOP-JJSNBRH\\SQLEXPRESS;Initial Catalog=QLCHOTHUETHIETBI_DULIEU;Integrated Security=True;Encrypt=False";
            Conn = new SqlConnection();
            Conn.ConnectionString = connString;
            Conn.Open();
            MessageBox.Show("Kết nối thành công");
        }
        public static void Disconnect()
        {
            if (Conn.State == ConnectionState.Open)
            {
                Conn.Close();
                Conn.Dispose();
                Conn = null;
            }
        }
        public static DataTable GetDataToTable(string sql)
        {
            SqlDataAdapter Mydata = new SqlDataAdapter();
            Mydata.SelectCommand = new SqlCommand();
            Mydata.SelectCommand.Connection = Class.Functions.Conn;
            Mydata.SelectCommand.CommandText = sql;
            DataTable table = new DataTable();
            Mydata.Fill(table);
            return table;
        }
        public static void FillCombo(string sql, ComboBox cbo, string ma, string ten)
        {
            SqlDataAdapter Mydata = new SqlDataAdapter(sql, Functions.Conn);
            DataTable table = new DataTable();
            Mydata.Fill(table);
            cbo.DataSource = table;

            cbo.ValueMember = ma;    // Truong gia tri
            cbo.DisplayMember = ten;    // Truong hien thi
        }
        public static string GetFieldValues(string sql)
        {
            string ma = "";
            //Tạo câu lệnh sql
            SqlCommand cmd = new SqlCommand(sql, Functions.Conn);
            // Thực thi và lấy dữ liệu 
            SqlDataReader reader = cmd.ExecuteReader();
            // Duyệt từng dòng kết quả
            while (reader.Read())
            {
                // Lấy giá trị cột đầu tiên (index 0)
                ma = reader.GetValue(0).ToString();
            }
            reader.Close();
            return ma;
        }

    }
}
