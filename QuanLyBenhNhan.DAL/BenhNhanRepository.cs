using Microsoft.EntityFrameworkCore;
using QuanLyBenhNhan.DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace QuanLyBenhNhan.DAL
{
    public class BenhNhanRepository
    {
        public List<BenhNhan> LayTatCa()
        {
            using var db = new Covid19Context();
            return db.BenhNhans.Include(b => b.TinhTrang).ToList();
        }

        public BenhNhan? LayTheoMa(string maBN)
        {
            using var db = new Covid19Context();
            return db.BenhNhans.FirstOrDefault(b => b.MaBN == maBN);
        }

        public void Them(BenhNhan bn)
        {
            using var db = new Covid19Context();
            db.BenhNhans.Add(bn);
            db.SaveChanges();
        }

        public void CapNhat(BenhNhan bn)
        {
            using var db = new Covid19Context();
            db.BenhNhans.Update(bn);
            db.SaveChanges();
        }
    }
}
