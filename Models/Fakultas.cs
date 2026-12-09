using System.ComponentModel.DataAnnotations;

namespace SistemAkademik.Models;

// Tabel turunan: hanya menyimpan referensi ke MasterFakultas.
public class Fakultas
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Pilih data dari master")]
    [Display(Name = "Data Master")]
    public int? MasterFakultasId { get; set; }

    // Diisi dari master (hasil join), mengikuti perubahan master.
    public string? Kode { get; set; }
    public string? Nama { get; set; }

    public string Tampil => $"{Kode} - {Nama}";
}
