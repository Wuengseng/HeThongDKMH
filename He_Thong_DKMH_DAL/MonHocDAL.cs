using System.Data;
using Microsoft.Data.SqlClient;

namespace He_Thong_DKMH_DAL
{
    public class MonHocDAL
    {
        private string connString = @"Data Source=localhost;Initial Catalog=DKHP_DB;Integrated Security=True;Encrypt=False;TrustServerCertificate=True";

        public DataTable GetDanhSachMonHoc()
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(connString))
            {
                string query = "SELECT * FROM MONHOC";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                da.Fill(dt);
            }
            return dt;
        }
    }
}
