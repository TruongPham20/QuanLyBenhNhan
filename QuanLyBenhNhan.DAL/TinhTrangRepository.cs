using System;
using System.Collections.Generic;
using System.Text;
using QuanLyBenhNhan.DAL.Models;
using Microsoft.EntityFrameworkCore;
namespace QuanLyBenhNhan.DAL
{
    public class TinhTrangRepository
    {
        public List<TinhTrang> LayTatCa()
        {
            using var db = new Covid19Context();
            return db.TinhTrangs.OrderBy(t => t.MaTT).ToList();
        }
    }
    
}
