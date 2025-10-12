using System;
using System.ComponentModel.DataAnnotations;

namespace dotnetcrudapi.Models.Entities
{
    public class Produk
    {
        public int Id { get; set; }

        [Required]
        public string Nama { get; set; }
        public decimal Harga { get; set; }

        public int KategoriId { get; set; }
        public Kategori Kategori { get; set; }

        public DateTime TanggalDibuat { get; set; }
    }
}
