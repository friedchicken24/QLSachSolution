using System;
using System.Windows.Forms;
using QLSach.BLL;
using QLSach.DTO;

namespace QLSach.UI
{
    public partial class frmQuanLySach : Form
    {
        // Khai báo các đối tượng BLL để sử dụng trong Form
        private readonly ChuyenNganhBLL _chuyenNganhBLL = new ChuyenNganhBLL();
        private readonly SachBLL _sachBLL = new SachBLL();

        public frmQuanLySach()
        {
            InitializeComponent();
        }

        // === CÁC HÀM SỰ KIỆN CỦA CONTROL ===

        // (Câu 3) Sự kiện khi Form được tải lên lần đầu
        private void frmQuanLySach_Load(object sender, EventArgs e)
        {
            // Nạp danh sách chuyên ngành vào ComboBox
            cboMaCN.DataSource = _chuyenNganhBLL.GetAllChuyenNganh();
            cboMaCN.DisplayMember = "TenCN";
            cboMaCN.ValueMember = "MaCN";

            // Thiết lập trạng thái ban đầu cho các nút và textbox
            ResetControls();
        }

        // (Câu 3) Sự kiện khi người dùng thay đổi lựa chọn trên ComboBox
        private void cboMaCN_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboMaCN.SelectedValue != null)
            {
                string maCN = cboMaCN.SelectedValue.ToString();
                dgvHienThi.DataSource = _sachBLL.GetSachByMaCN(maCN);
            }
        }

        // (Câu 4) Sự kiện khi người dùng click vào một ô trong DataGridView
        private void dgvHienThi_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return; // Bỏ qua khi click vào header

            DataGridViewRow row = dgvHienThi.Rows[e.RowIndex];

            // Đổ dữ liệu từ dòng được chọn lên các control
            txtMaSach.Text = row.Cells["MaSach"].Value.ToString();
            txtTuaSach.Text = row.Cells["TuaSach"].Value.ToString();
            txtTacGia.Text = row.Cells["TacGia"].Value.ToString();
            txtNamXB.Text = row.Cells["NamXB"].Value.ToString();
            txtGia.Text = row.Cells["Gia"].Value.ToString();
            cboMaCN.SelectedValue = row.Cells["MaCN"].Value;

            // Quản lý trạng thái các nút
            b