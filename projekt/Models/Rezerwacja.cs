using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace projekt.Models;

public enum StatusRezerwacji
{
    Oczekujaca,
    Potwierdzona,
    Zrealizowana,
    Anulowana
}

public class Rezerwacja
{
    public int Id { get; set; }
    public int SprzetId { get; set; }
    public int KlientId { get; set; }
    public string NazwaSprzetu { get; set; } = "";
    public string Klient { get; set; } = "";
    public DateTime OdKiedy { get; set; }
    public DateTime DoKiedy { get; set; }
    public StatusRezerwacji Status { get; set; } = StatusRezerwacji.Oczekujaca;

    public bool CzyKoliduje(DateTime start, DateTime koniec) =>
        Status is StatusRezerwacji.Oczekujaca or StatusRezerwacji.Potwierdzona
        && start.Date <= DoKiedy.Date
        && koniec.Date >= OdKiedy.Date;

    public void Potwierdz()
    {
        if (Status != StatusRezerwacji.Oczekujaca)
            throw new InvalidOperationException("Potwierdzić można tylko oczekującą rezerwację.");
        Status = StatusRezerwacji.Potwierdzona;
    }

    public void Anuluj()
    {
        if (Status == StatusRezerwacji.Zrealizowana)
            throw new InvalidOperationException("Nie można anulować zrealizowanej rezerwacji.");
        Status = StatusRezerwacji.Anulowana;
    }

    public override string ToString() =>
        $"#{Id} [{Status}] {NazwaSprzetu} dla {Klient} ({OdKiedy:yyyy-MM-dd} - {DoKiedy:yyyy-MM-dd})";
}
