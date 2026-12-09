using System.ComponentModel.DataAnnotations;

namespace SistemAkademik.Models;

public class Mahasiswa
{
    public int Id { get; set; }

    [Required(ErrorMessage = "NPM wajib diisi")]
    [RegularExpression(@"^\d{8,10}$", ErrorMessage = "NPM harus 8-10 digit angka")]
    [Display(Name = "NPM")]
    public string Npm { get; set; } = "";

    [Required(ErrorMessage = "Nama wajib diisi")]
    [StringLength(100, ErrorMessage = "Nama maksimal 100 karakter")]
    public string Nama { get; set; } = "";

    [Required(ErrorMessage = "Jurusan wajib diisi")]
    [StringLength(100, ErrorMessage = "Jurusan maksimal 100 karakter")]
    public string Jurusan { get; set; } = "";

    [Required(ErrorMessage = "Email wajib diisi")]
    [EmailAddress(ErrorMessage = "Format email tidak valid")]
    public string Email { get; set; } = "";
}