using QLSach.DTO;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace QLSach.DAL
{
    public class SachDAL : DBConnection
    {
        // Lấy danh sách sách theo chuyên ngành (Câu 3)
        public List<SachDTO> GetSachByMaCN(string maCN)
        {
            var sachList = new List<SachDTO>();
            string sql = "SELECT * FROM tblSach WHERE MaCN = @MaCN";
            try
            {
                _conn.Open();
                var cmd = new SqlCommand(sql, _conn);
                cmd.Parameters.AddWithValue("@MaCN", maCN);

                var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    var sach = new SachDTO
                    {
                        MaSach = reader["MaSach"].ToString(),
                        TuaSach = reader["TuaSach"].ToString(),
                        TacGia = reader["TacGia"].ToString(),
                        NamXB = (int)reader["NamXB"],
                        Gia = (int)reader["Gia"],
                        MaCN = reader["MaCN"].ToString()
                    };
                    sachList.Add(sach);
                }
            }
            catch (Exception ex)
            {
                // Xử lý lỗi (ví dụ: ghi log)
                Console.WriteLine("Lỗi khi lấy sách theo chuyên ngành: " + ex.Message);
            }
            finally
            {
                _conn.Close();
            }
            return sachList;
        }

        // Cập nhật thông tin sách (Câu 5)
        public bool UpdateSach(SachDTO sach)
        {
            string sql = "UPDATE tblSach SET TuaSach=@TuaSach, TacGia=@TacGia, NamXB=@NamXB, Gia=@Gia, MaCN=@MaCN WHERE MaSach=@MaSach";
            try
            {
                _conn.Open();
                var cmd = new SqlCommand(sql, _conn);
                cmd.Parameters.AddWithValue("@TuaSach", sach.TuaSach);
                cmd.Parameters.AddWithValue("@TacGia", sach.TacGia);
                cmd.Parameters.AddWithValue("@NamXB", sach.NamXB);
                cmd.Parameters.AddWithValue("@Gia", sach.Gia);
                cmd.Parameters.AddWithValue("@MaCN", sach.MaCN);
                cmd.Parameters.AddWithValue("@MaSach", sach.MaSach);

                int rowsAffected = cmd.ExecuteNonQuery();
                return rowsAffected > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi khi cập nhật sách: " + ex.Message);
                return false;
            }
            finally
            {
                _conn.Close();
            }
        }

        // Tìm sách theo tác giả và chuyên ngành (Câu 6)
        public List<SachDTO> FindSachByAuthor(string keyword, string maCN)
        {
            var sachList = new List<SachDTO>();
            string sql = "SELECT * FROM tblSach WHERE TacGia LIKE @keyword AND MaCN = @maCN";
            try
            {
                _conn.Open();
                var cmd = new SqlCommand(sql, _conn);
                cmd.Parameters.AddWithValue("@keyword", "%" + keyword + "%");
                cmd.Parameters.AddWithValue("@maCN", maCN);

                var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    var sach = new SachDTO
                    {
                        MaSach = reader["MaSach"].ToString(),
                        TuaSach = reader["TuaSach"].ToString(),
                        TacGia = reader["TacGia"].ToString(),
                        NamXB = (int)reader["NamXB"],
                        Gia = (int)reader["Gia"],
                        MaCN = reader["MaCN"].ToString()
                    };
                    sachList.Add(sach);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi khi tìm sách: " + ex.Message);
            }
            finally
            {
                _conn.Close();
            }
            return sachList;
        }

        // Các hàm cho nút Nhập, Xóa (cần cho UI)
        public bool InsertSach(SachDTO sach) { /* Tương tự UpdateSach, dùng câu lệnh INSERT */ return true; }
        public bool DeleteSach(string maSach) { /* Dùng câu lệnh DELETE WHERE MaSach = @MaSach */ return true; }
    }
}