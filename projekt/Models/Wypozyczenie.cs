namespace projekt.Models;

public class Wypozyczenie
{
    public int Id { get; set; }
    public int SprzetId { get; set; }
    public string NazwaSprzetu { get; set; } = string.Empty;
    public string Klient { get; set; } = string.Empty;
    public DateTime DataOd { get; set; } = DateTime.Today;
    public DateTime? DataZwrotu { get; set; }
    public int PlanowaneDni { get; set; } = 1;
    public decimal CenaZaDzien { get; set; }

    public int LiczbaDni()
    {
        if (DataZwrotu is null)
            return Math.Max(1, PlanowaneDni);

        var dni = (DataZwrotu.Value.Date - DataOd.Date).Days + 1;
        return Math.Max(Math.Max(1, PlanowaneDni), dni);
    }

    public decimal KosztCalkowity => LiczbaDni() * CenaZaDzien;

    public override string ToString() =>
        DataZwrotu is null
            ? $"#{Id} {NazwaSprzetu} -> {Klient} (od {DataOd:yyyy-MM-dd}, {LiczbaDni()} dni, {KosztCalkowity:0.00} zł)"
            : $"#{Id} {NazwaSprzetu} <- {Klient} ({LiczbaDni()} dni, {KosztCalkowity:0.00} zł)";
}
