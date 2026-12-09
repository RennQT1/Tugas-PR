using System.ComponentModel.DataAnnotations;

namespace SistemAkademik.Models;

public class MasterFakultas
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Kode wajib diisi")]
    [StringLength(10, ErrorMessage = "Kode maksimal 10 karakter")]
    public string Kode { get; set; } = "";

    [Required(ErrorMessage = "Nama fakultas wajib diisi")]
    [StringLength(100, ErrorMessage = "Nama maksimal 100 karakter")]
    [Display(Name = "Nama Fakultas")]
    public string Nama { get; set; } = "";

    public string Tampil => $"{Kode} - {Nama}";
}
