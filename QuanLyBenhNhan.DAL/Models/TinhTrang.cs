using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using System.ComponentModel.DataAnnotations;
namespace QuanLyBenhNhan.DAL.Models
{
    [Table("TinhTrang")]
    public class TinhTrang
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int MaTT { get; set; }

        [Required]
        [StringLength(150)]
        public string TenTT { get; set; } = string.Empty;
        public ICollection<BenhNhan> BenhNhans { get; set; } = new List<BenhNhan>();
    }
}
