using System.ComponentModel.DataAnnotations;

namespace SistemAkademik.Models;

// Tabel turunan: hanya menyimpan referensi ke MasterRuang.
public class Ruang
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Pilih data dari master")]
    [Display(Name = "Data Master")]
    public int? MasterRuangId { get; set; }

    // Diisi dari master (hasil join), mengikuti perubahan master.
    public string? Kode { get; set; }
    public string? Nama { get; set; }
    public int Kapasitas { get; set; }

    public string Tampil => $"{Kode} - {Nama}";
}
