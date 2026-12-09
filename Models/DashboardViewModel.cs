namespace SistemAkademik.Models;

public class DashboardViewModel
{
    public int JumlahFakultas { get; set; }
    public int JumlahProdi { get; set; }
    public int JumlahDosen { get; set; }
    public int JumlahRuang { get; set; }
    public int JumlahMataKuliah { get; set; }
    public int JumlahMahasiswa { get; set; }
    public int JumlahJadwal { get; set; }
    public int TotalSks { get; set; }

    public List<Jadwal> JadwalTerdekat { get; set; } = new();
}
