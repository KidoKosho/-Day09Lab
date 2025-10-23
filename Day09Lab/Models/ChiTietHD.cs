using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Day09Lab.Models
{
    [Table("ChiTietHD")]
    public class ChiTietHD
    {
        [Key]
        public int Id { get; set; }
      
        public int MaHoaDon { get; set; }
       
        public int MaSP { get; set; }

        public int SoLuongMua { get; set; }
        public decimal DonGiaMua { get; set; }
        public decimal ThanhTien { get; set; }
        public bool TrangThai { get; set; }
        [ForeignKey(nameof(MaHoaDon))]
        public virtual HoaDon HoaDon { get; set; }
        [ForeignKey(nameof(MaSP))]
        public virtual SanPham SanPham { get; set; }
    }
}
