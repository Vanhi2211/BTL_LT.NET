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
            connString = "Data Source=DESKTOP-VTNKBPI\\SQLEXPRESS;Initial Catalog=QLCHOTHUETHIETBI_DULIEU;Integrated Security=True;Encrypt=False";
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
        public static string CreateKey(string tiento)
        {
            string sql = "";

            if (tiento == "TT")
            {
                sql = @"SELECT ISNULL(MAX(
                    TRY_CAST(SUBSTRING(MaThanhToan, 3, 8)
                    AS INT)), 0)
                FROM tblThanhToan
                WHERE MaThanhToan LIKE 'TT%'";
            }
            else if (tiento == "BBT")
            {
                sql = @"SELECT ISNULL(MAX(
                    TRY_CAST(SUBSTRING(MaBienBanTra, 4, 7)
                    AS INT)), 0)
                FROM tblBienBanTra
                WHERE MaBienBanTra LIKE 'BBT%'";
            }
            else
            {
                throw new ArgumentException("Tiền tố không hợp lệ!");
            }

            int so = Convert.ToInt32(GetFieldValues(sql));

            so++;

            return tiento + so.ToString("D2");
        }
        public static bool CheckKey(string sql,
    params SqlParameter[] parameters)
        {
            using (SqlCommand cmd = new SqlCommand(sql, Conn))
            {
                cmd.Parameters.AddRange(parameters);

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                        return true;
                    else
                        return false;
                }
            }
        }
        public static bool CheckKey(string sql,
    SqlTransaction tran, params SqlParameter[] parameters)
        {
            using (SqlCommand cmd =
                new SqlCommand(sql, Conn, tran))
            {
                cmd.Parameters.AddRange(parameters);

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                        return true;
                    else
                        return false;
                }
            }
        }
        public static int RunSql(string sql,
    params SqlParameter[] parameters)
        {
            using (SqlCommand cmd = new SqlCommand(sql, Conn))
            {
                cmd.Parameters.AddRange(parameters);
                return cmd.ExecuteNonQuery();
            }
        }
        public static int RunSql(string sql,
    SqlTransaction tran,
    params SqlParameter[] parameters)
        {
            using (SqlCommand cmd = new SqlCommand(sql, Conn, tran))
            {
                cmd.Parameters.AddRange(parameters);
                return cmd.ExecuteNonQuery();
            }
        }
        public static int RunSqlDel(string sql,
    params SqlParameter[] parameters)
        {
            try
            {
                using (SqlCommand cmd = new SqlCommand(sql, Conn))
                {
                    cmd.Parameters.AddRange(parameters);
                    return cmd.ExecuteNonQuery();
                }
            }
            catch (SqlException ex)
            {
                if (ex.Number == 547)
                {
                    MessageBox.Show(
                        "Dữ liệu đang được sử dụng, không thể xóa!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show(
                        "Lỗi xóa dữ liệu: " + ex.Message,
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }

                return -1;
            }
        }

    }
}
