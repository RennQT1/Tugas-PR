using System.ComponentModel.DataAnnotations;

namespace SistemAkademik.Models;

// Tabel turunan: hanya menyimpan referensi ke MasterProdi.
public class Prodi
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Pilih data dari master")]
    [Display(Name = "Data Master")]
    public int? MasterProdiId { get; set; }

    // Diisi dari master (hasil join), mengikuti perubahan master.
    public int? MasterFakultasId { get; set; }
    public string? Kode { get; set; }
    public string? Nama { get; set; }
    public string? Jenjang { get; set; }
    public string? FakultasNama { get; set; }

    public string Tampil => $"{Kode} - {Nama}";
}
