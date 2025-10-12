using System.ComponentModel.DataAnnotations;

namespace dotnetcrudapi.Models.DTOs
{
    public class ProdukUpdateDto
    {
        [Required(ErrorMessage = "Nama produk harus diisi.")]
        public string Nama { get; set; }

        [Range(0.01, 1000000)]
        public decimal Harga { get; set; }

        [Required(ErrorMessage = "ID Kategori wajib diisi.")]
        public int KategoriId { get; set; }
    }
}
