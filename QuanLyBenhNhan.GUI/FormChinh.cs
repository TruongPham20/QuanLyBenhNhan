using QuanLyBenhNhan.BLL;
namespace QuanLyBenhNhan.GUI
{
    public partial class FormChinh : Form
    {
        private readonly TinhTrangService _tinhTrangService = new();
        private readonly BenhNhanService _benhNhanService = new();

        public FormChinh()
        {
            InitializeComponent();
            Load += FormChinh_Load;
            dgvBenhNhan.SelectionChanged += dgvBenhNhan_SelectionChanged;
            btnCapNhat.Click += btnCapNhat_Click;
            mnuThongKe.Click += (_, _) => new FormThongKe().ShowDialog();
            mnuBieuDo.Click += (_, _) => new FormBieuDo().ShowDialog();
            mnuThoat.Click += (_, _) => Close();
        }

        private void FormChinh_Load(object? sender, EventArgs e)
        {
            TaiDuLieuBanDau();
        }

        private void TaiDuLieuBanDau()
        {
            var dsTinhTrang = _tinhTrangService.LayTatCa();
            cboTinhTrang.DataSource = dsTinhTrang;
            cboTinhTrang.DisplayMember = "TenTT";
            cboTinhTrang.ValueMember = "MaTT";
            cboTinhTrang.DropDownStyle = ComboBoxStyle.DropDownList;

            var dsBenhNhan = _benhNhanService.LayDanhSachHienThi();
            var dsLayNhiemTu = new List<string> { string.Empty };
            dsLayNhiemTu.AddRange(dsBenhNhan.Select(x => x.MaBN));
            cboLayNhiemTu.DataSource = dsLayNhiemTu;
            cboLayNhiemTu.DropDownStyle = ComboBoxStyle.DropDownList;

            dgvBenhNhan.DataSource = null;
            dgvBenhNhan.DataSource = dsBenhNhan;

            ResetFormNhap();
        }

        private void ResetFormNhap()
        {
            txtMaBN.Clear();
            txtTenBN.Clear();
            txtGhiChu.Clear();
            if (cboTinhTrang.Items.Count > 0) cboTinhTrang.SelectedIndex = 0;
            if (cboLayNhiemTu.Items.Count > 0) cboLayNhiemTu.SelectedIndex = 0;
        }

        private void dgvBenhNhan_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvBenhNhan.CurrentRow?.DataBoundItem is not BenhNhanHienThi item)
                return;

            txtMaBN.Text = item.MaBN;
            txtTenBN.Text = item.TenBN;
            cboTinhTrang.SelectedValue = item.MaTT;
            txtGhiChu.Text = item.GhiChu ?? string.Empty;
            cboLayNhiemTu.SelectedItem = item.LayNhiemTu ?? string.Empty;
        }

        private void btnCapNhat_Click(object? sender, EventArgs e)
        {
            try
            {
                int maTT = Convert.ToInt32(cboTinhTrang.SelectedValue);
                string? layNhiemTu = cboLayNhiemTu.SelectedItem?.ToString();

                _benhNhanService.LuuBenhNhan(
                    txtMaBN.Text,
                    txtTenBN.Text,
                    maTT,
                    txtGhiChu.Text,
                    layNhiemTu
                );

                MessageBox.Show("Cập nhật dữ liệu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                TaiDuLieuBanDau();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "cập nhật thất bại!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}