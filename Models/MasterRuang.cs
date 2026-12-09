using System.ComponentModel.DataAnnotations;

namespace SistemAkademik.Models;

public class MasterRuang
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Kode wajib diisi")]
    [StringLength(10, ErrorMessage = "Kode maksimal 10 karakter")]
    public string Kode { get; set; } = "";

    [Required(ErrorMessage = "Nama ruang wajib diisi")]
    [StringLength(100, ErrorMessage = "Nama maksimal 100 karakter")]
    [Display(Name = "Nama Ruang")]
    public string Nama { get; set; } = "";

    [Required(ErrorMessage = "Kapasitas wajib diisi")]
    [Range(1, 1000, ErrorMessage = "Kapasitas harus antara 1 sampai 1000")]
    public int Kapasitas { get; set; } = 30;

    public string Tampil => $"{Kode} - {Nama}";
}
