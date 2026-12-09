using System.ComponentModel.DataAnnotations;

namespace SistemAkademik.Models;

public class Jadwal : IValidatableObject
{
    private static readonly string[] NamaHari =
        { "Minggu", "Senin", "Selasa", "Rabu", "Kamis", "Jumat", "Sabtu" };

    public int Id { get; set; }

    [Required(ErrorMessage = "Dosen wajib dipilih")]
    [Display(Name = "Dosen")]
    public int? DosenId { get; set; }

    [Required(ErrorMessage = "Mata kuliah wajib dipilih")]
    [Display(Name = "Mata Kuliah")]
    public int? MataKuliahId { get; set; }

    [Required(ErrorMessage = "Ruang wajib dipilih")]
    [Display(Name = "Ruang")]
    public int? RuangId { get; set; }

    [Required(ErrorMessage = "Waktu mulai wajib diisi")]
    [DataType(DataType.DateTime)]
    [DisplayFormat(DataFormatString = "{0:yyyy-MM-ddTHH:mm}", ApplyFormatInEditMode = true)]
    [Display(Name = "Waktu Mulai")]
    public DateTime? WaktuMulai { get; set; }

    [Required(ErrorMessage = "Waktu selesai wajib diisi")]
    [DataType(DataType.DateTime)]
    [DisplayFormat(DataFormatString = "{0:yyyy-MM-ddTHH:mm}", ApplyFormatInEditMode = true)]
    [Display(Name = "Waktu Selesai")]
    public DateTime? WaktuSelesai { get; set; }

    // Hanya untuk tampilan (hasil join), bukan input form.
    public string? DosenNama { get; set; }
    public string? DosenNidn { get; set; }
    public string? MataKuliahNama { get; set; }
    public string? RuangNama { get; set; }

    // Hari dihitung otomatis dari tanggal waktu mulai.
    public string Hari => WaktuMulai is null ? "-" : NamaHari[(int)WaktuMulai.Value.DayOfWeek];

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (WaktuMulai.HasValue && WaktuSelesai.HasValue && WaktuSelesai <= WaktuMulai)
            yield return new ValidationResult(
                "Waktu selesai harus setelah waktu mulai.", new[] { nameof(WaktuSelesai) });
    }
}
