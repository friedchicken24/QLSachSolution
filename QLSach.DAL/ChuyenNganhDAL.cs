using QLSach.DTO;
using System.Collections.Generic;
using System.Data.SqlClient;

public class ChuyenNganhDAL : DBConnection
{
    public List<ChuyenNganhDTO> GetAllChuyenNganh()
    {
        var chuyenNganhs = new List<ChuyenNganhDTO>();
        string sql = "SELECT * FROM tblChuyenNganh";
        try
        {
            _conn.Open();
            var cmd = new SqlCommand(sql, _conn);
            var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                var cn = new ChuyenNganhDTO
                {
                    MaCN = reader["MaCN"].ToString(),
                    TenCN = reader["TenCN"].ToString()
                };
                chuyenNganhs.Add(cn);
            }
        }
        finally
        {
            _conn.Close();
        }
        return chuyenNganhs;
    }
}