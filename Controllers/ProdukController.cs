using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using dotnetcrudapi.Data;
using dotnetcrudapi.Models.DTOs;
using dotnetcrudapi.Models.Entities;

namespace dotnetcrudapi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProdukController : ControllerBase
    {
        private readonly AplikasiDbContext _db;

        public ProdukController(AplikasiDbContext db)
        {
            _db = db;
        }

        // CREATE
        [HttpPost]
        public async Task<IActionResult> CreateProduk([FromBody] ProdukCreateDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var kategori = await _db.Kategori.FindAsync(dto.KategoriId);
            if (kategori == null) return BadRequest(new { Message = $"Kategori ID {dto.KategoriId} tidak ditemukan." });

            var produk = new Produk
            {
                Nama = dto.Nama,
                Harga = dto.Harga,
                KategoriId = dto.KategoriId,
                TanggalDibuat = DateTime.UtcNow
            };

            try
            {
                _db.Produk.Add(produk);
                await _db.SaveChangesAsync();

                var readDto = new ProdukReadDto
                {
                    Id = produk.Id,
                    Nama = produk.Nama,
                    Harga = produk.Harga,
                    KategoriNama = kategori.Nama
                };

                return CreatedAtAction(nameof(GetProdukById), new { id = produk.Id }, readDto);
            }
            catch (DbUpdateException)
            {
                return StatusCode(500, "Gagal menyimpan produk karena kesalahan database.");
            }
        }

        // READ ALL
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProdukReadDto>>> GetAllProduk()
        {
            var list = await _db.Produk
                .Include(p => p.Kategori)
                .Select(p => new ProdukReadDto
                {
                    Id = p.Id,
                    Nama = p.Nama,
                    Harga = p.Harga,
                    KategoriNama = p.Kategori.Nama
                })
                .ToListAsync();

            return Ok(list);
        }

        // READ SINGLE
        [HttpGet("{id}")]
        public async Task<ActionResult<ProdukReadDto>> GetProdukById(int id)
        {
            var p = await _db.Produk.Include(x => x.Kategori).FirstOrDefaultAsync(x => x.Id == id);
            if (p == null) return NotFound();

            return Ok(new ProdukReadDto { Id = p.Id, Nama = p.Nama, Harga = p.Harga, KategoriNama = p.Kategori?.Nama });
        }

        // UPDATE
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateProduk(int id, [FromBody] ProdukUpdateDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var produk = await _db.Produk.FindAsync(id);
            if (produk == null) return NotFound();

            var kategoriExists = await _db.Kategori.AnyAsync(k => k.Id == dto.KategoriId);
            if (!kategoriExists) return BadRequest(new { Message = $"Kategori ID {dto.KategoriId} tidak ditemukan." });

            produk.Nama = dto.Nama;
            produk.Harga = dto.Harga;
            produk.KategoriId = dto.KategoriId;

            try
            {
                await _db.SaveChangesAsync();
                return NoContent();
            }
            catch (DbUpdateConcurrencyException)
            {
                return StatusCode(500, "Gagal memperbarui: Kesalahan konkurensi.");
            }
        }

        // DELETE
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProduk(int id)
        {
            var produk = await _db.Produk.FindAsync(id);
            if (produk == null) return NotFound();

            _db.Produk.Remove(produk);
            await _db.SaveChangesAsync();
            return NoContent();
        }
    }
}
