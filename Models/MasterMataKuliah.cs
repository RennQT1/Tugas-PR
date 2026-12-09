using System.ComponentModel.DataAnnotations;

namespace SistemAkademik.Models;

public class MasterMataKuliah
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Kode wajib diisi")]
    [StringLength(10, ErrorMessage = "Kode maksimal 10 karakter")]
    public string Kode { get; set; } = "";

    [Required(ErrorMessage = "Nama mata kuliah wajib diisi")]
    [StringLength(100, ErrorMessage = "Nama maksimal 100 karakter")]
    [Display(Name = "Nama Mata Kuliah")]
    public string Nama { get; set; } = "";

    [Required(ErrorMessage = "SKS wajib diisi")]
    [Range(1, 6, ErrorMessage = "SKS harus antara 1 sampai 6")]
    [Display(Name = "SKS")]
    public int Sks { get; set; } = 3;

    [Required(ErrorMessage = "Prodi wajib dipilih")]
    [Display(Name = "Prodi")]
    public int? ProdiId { get; set; }

    // Hanya untuk tampilan daftar (hasil join), bukan input form.
    public string? ProdiNama { get; set; }

    public string Tampil => $"{Kode} - {Nama}";
}
