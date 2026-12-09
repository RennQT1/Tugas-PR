using System.ComponentModel.DataAnnotations;

namespace SistemAkademik.Models;

// Tabel turunan: hanya menyimpan referensi ke MasterDosen.
public class Dosen
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Pilih data dari master")]
    [Display(Name = "Data Master")]
    public int? MasterDosenId { get; set; }

    // Diisi dari master (hasil join), mengikuti perubahan master.
    public int? MasterProdiId { get; set; }
    public string? Nidn { get; set; }
    public string? Nama { get; set; }
    public string? Email { get; set; }
    public string? ProdiNama { get; set; }
    public string? FakultasNama { get; set; }

    public string Tampil => $"{Nidn} - {Nama}";
}
