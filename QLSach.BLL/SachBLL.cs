using QLSach.DAL;
using QLSach.DTO;
using System.Collections.Generic;

namespace QLSach.BLL
{
    public class SachBLL
    {
        private readonly SachDAL _sachDAL = new SachDAL();

        // (Câu 3)
        public List<SachDTO> GetSachByMaCN(string maCN)
        {
            return _sachDAL.GetSachByMaCN(maCN);
        }

        // (Câu 5)
        public bool SuaSach(SachDTO sach)
        {
            // Validate dữ liệu ở đây trước khi gọi DAL
            if (string.IsNullOrWhiteSpace(sach.TuaSach) || sach.NamXB <= 0 || sach.Gia < 0)
            {
                return false; // Dữ liệu không hợp lệ
            }
            return _sachDAL.UpdateSach(sach);
        }

        // (Câu 6)
        public List<SachDTO> TimSachTheoTacGia(string keyword, string maCN)
        {
            if (string.IsNullOrWhiteSpace(keyword) || string.IsNullOrWhiteSpace(maCN))
            {
                // Nếu từ khóa hoặc mã chuyên ngành rỗng, trả về danh sách rỗng
                return new List<SachDTO>();
            }
            return _sachDAL.FindSachByAuthor(keyword, maCN);
        }

        // Các hàm cho nút Nhập, Xóa
        public bool ThemSach(SachDTO sach)
        {
            // Validate tương tự hàm Sửa
            if (string.IsNullOrWhiteSpace(sach.MaSach) || string.IsNullOrWhiteSpace(sach.TuaSach))
            {
                return false;
            }
            // Có thể thêm logic kiểm tra trùng mã sách ở đây
            return _sachDAL.InsertSach(sach);
        }

        public bool XoaSach(string maSach)
        {
            if (string.IsNullOrWhiteSpace(maSach))
            {
                return false;
            }
            return _sachDAL.DeleteSach(maSach);
        }
    }
}