using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Day09Lab.Models
{
    [Table("Sanpham")]
    public class SanPham
    {
        [Key]
        public int Id { get; set; }
        public string MaSP { get; set; }
        public string TenSP { get; set; }
        public string HinhAnh { get; set; }
        public int SoLuong { get; set; }
        public decimal DonGia { get; set; } = decimal.Zero;
        public string TrangThai { get; set; }
        public int MaLoai { get; set; }
        [ForeignKey(nameof(MaLoai))]
        public virtual LoaiSanPham LoaiSanPham { get; set; }
        public virtual List<ChiTietHD> ChiTietHDs { get; set; }
    }
}
