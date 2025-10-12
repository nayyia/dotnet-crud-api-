using System.ComponentModel.DataAnnotations;

namespace dotnetcrudapi.Models.DTOs
{
    public class ProdukCreateDto
    {
        [Required(ErrorMessage = "Nama produk harus diisi.")]
        public string Nama { get; set; }
        [Range(1000, 1000000, ErrorMessage = "Harga minimal adalah 1000.")]
        public decimal Harga { get; set; }
        [Required(ErrorMessage = "ID Kategori wajib diisi.")]
        public int KategoriId { get; set; }
    }
}

