using System.ComponentModel.DataAnnotations;

namespace SistemAkademik.Models;

public class MasterProdi
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Kode wajib diisi")]
    [StringLength(10, ErrorMessage = "Kode maksimal 10 karakter")]
    public string Kode { get; set; } = "";

    [Required(ErrorMessage = "Nama prodi wajib diisi")]
    [StringLength(100, ErrorMessage = "Nama maksimal 100 karakter")]
    [Display(Name = "Nama Prodi")]
    public string Nama { get; set; } = "";

    [Required(ErrorMessage = "Jenjang wajib dipilih")]
    [StringLength(10)]
    public string Jenjang { get; set; } = "S1";

    [Required(ErrorMessage = "Fakultas wajib dipilih")]
    [Display(Name = "Fakultas")]
    public int? FakultasId { get; set; }

    // Hanya untuk tampilan daftar (hasil join), bukan input form.
    public string? FakultasNama { get; set; }

    public string Tampil => $"{Kode} - {Nama}";
}
