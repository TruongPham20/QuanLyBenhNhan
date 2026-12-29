using QuanLyBenhNhan.BLL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace QuanLyBenhNhan.GUI
{
    public partial class FormThongKe : Form
    {
        private readonly TinhTrangService _tinhTrangService = new();
        private readonly BenhNhanService _benhNhanService = new();

        public FormThongKe()
        {
            InitializeComponent();
            Load += FormThongKe_Load;
            btnTimKiem.Click += btnTimKiem_Click;
        }

        private void FormThongKe_Load(object? sender, EventArgs e)
        {
            cboTinhTrang.DataSource = _tinhTrangService.LayTatCa();
            cboTinhTrang.DisplayMember = "TenTT";
            cboTinhTrang.ValueMember = "MaTT";

            TimKiem();
        }

        private void btnTimKiem_Click(object? sender, EventArgs e)
        {
            TimKiem();
        }

        private void TimKiem()
        {
            if (cboTinhTrang.SelectedValue == null) return;

            int maTT = Convert.ToInt32(cboTinhTrang.SelectedValue);
            var ds = _benhNhanService.LayTheoTinhTrang(maTT)
                .Select(b => new { b.MaBN, b.TenBN, b.GhiChu })
                .ToList();

            dgvThongKe.DataSource = ds;
        }
    }
}
