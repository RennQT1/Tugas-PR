using System.ComponentModel.DataAnnotations;

namespace SistemAkademik.Models;

public class MasterMahasiswa
{
    public int Id { get; set; }

    [Required(ErrorMessage = "NPM wajib diisi")]
    [RegularExpression(@"^\d{8,10}$", ErrorMessage = "NPM harus 8-10 digit angka")]
    [Display(Name = "NPM")]
    public string Npm { get; set; } = "";

    [Required(ErrorMessage = "Nama wajib diisi")]
    [StringLength(100, ErrorMessage = "Nama maksimal 100 karakter")]
    public string Nama { get; set; } = "";

    [Required(ErrorMessage = "Email wajib diisi")]
    [EmailAddress(ErrorMessage = "Format email tidak valid")]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "Prodi wajib dipilih")]
    [Display(Name = "Prodi")]
    public int? ProdiId { get; set; }

    // Hanya untuk tampilan (hasil join), bukan input form.
    public string? ProdiNama { get; set; }
    public string? FakultasNama { get; set; }
}
