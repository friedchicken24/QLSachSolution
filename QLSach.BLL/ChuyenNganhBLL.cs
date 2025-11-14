using QLSach.DAL;
using QLSach.DTO;
using System.Collections.Generic;

public class ChuyenNganhBLL
{
    private ChuyenNganhDAL _dal = new ChuyenNganhDAL();

    public List<ChuyenNganhDTO> GetAllChuyenNganh()
    {
        return _dal.GetAllChuyenNganh();
    }
}