using QuanLyBenhNhan.DAL;
using QuanLyBenhNhan.DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace QuanLyBenhNhan.BLL
{
    internal class Class1
    {
    }
    public record BenhNhanHienThi(
        string MaBN,
        string TenBN,
        int MaTT,
        string TinhTrang,
        string? GhiChu,
        string? LayNhiemTu,
        string F
    );

    public class TinhTrangService
    {
        private readonly TinhTrangRepository _repo = new();

        public List<TinhTrang> LayTatCa() => _repo.LayTatCa();
    }
    public class BenhNhanService
    {
        private readonly BenhNhanRepository _repo = new();

        public List<BenhNhanHienThi> LayDanhSachHienThi()
        {
            var ds = _repo.LayTatCa();
            var map = ds.ToDictionary(b => b.MaBN, b => b, StringComparer.OrdinalIgnoreCase);

            return ds.Select(b => new BenhNhanHienThi(
                b.MaBN,
                b.TenBN,
                b.MaTT,
                b.TinhTrang?.TenTT ?? string.Empty,
                b.GhiChu,
                b.BNTXG,
                TinhF(b, map)
            )).ToList();
        }

        public List<BenhNhan> LayTheoTinhTrang(int maTT)
        {
            return _repo.LayTatCa()
                .Where(b => b.MaTT == maTT)
                .OrderBy(b => b.MaBN)
                .ToList();
        }

        public void LuuBenhNhan(string maBN, string tenBN, int maTT, string? ghiChu, string? layNhiemTu)
        {
            maBN = maBN.Trim();
            tenBN = tenBN.Trim();
            layNhiemTu = string.IsNullOrWhiteSpace(layNhiemTu) ? null : layNhiemTu.Trim();

            if (string.IsNullOrWhiteSpace(maBN) || string.IsNullOrWhiteSpace(tenBN))
                throw new ArgumentException("Vui lòng nhập đầy đủ thông tin bệnh nhân!");

            if (maBN.Length != 6)
                throw new ArgumentException("Mã bệnh nhân phải có 6 kí tự!");

            var bn = new BenhNhan
            {
                MaBN = maBN,
                TenBN = tenBN,
                MaTT = maTT,
                GhiChu = ghiChu,
                BNTXG = layNhiemTu
            };

            if (_repo.LayTheoMa(maBN) == null)
                _repo.Them(bn);
            else
                _repo.CapNhat(bn);
        }

        public Dictionary<string, int> ThongKeTheoTinhTrang(List<TinhTrang> dsTinhTrang)
        {
            var ds = _repo.LayTatCa();
            return dsTinhTrang.ToDictionary(t => t.TenTT, t => ds.Count(b => b.MaTT == t.MaTT));
        }

        public Dictionary<string, int> ThongKeTheoF()
        {
            return LayDanhSachHienThi()
                .Where(x => !string.IsNullOrEmpty(x.F))
                .GroupBy(x => x.F)
                .OrderBy(g => g.Key)
                .ToDictionary(g => g.Key, g => g.Count());
        }

        private static string TinhF(BenhNhan current, Dictionary<string, BenhNhan> map)
        {
            if (string.IsNullOrWhiteSpace(current.BNTXG))
                return "F0";

            var visited = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { current.MaBN };
            string? nextKey = current.BNTXG.Trim();
            int level = 0;

            while (!string.IsNullOrWhiteSpace(nextKey))
            {
                level++;
                if (!map.TryGetValue(nextKey, out var parent))
                    return string.Empty;

                if (string.IsNullOrWhiteSpace(parent.BNTXG))
                    return $"F{level}";

                if (!visited.Add(parent.MaBN))
                    return string.Empty;

                nextKey = parent.BNTXG.Trim();
            }

            return string.Empty;
        }
    }
}
