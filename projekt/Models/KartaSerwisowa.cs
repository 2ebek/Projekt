using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace projekt.Models;

public class KartaSerwisowa
{
    public int Id { get; set; }
    public int SprzetId { get; set; }
    public string OpisUsterki { get; set; } = "";
    public DateTime DataZgloszenia { get; set; } = DateTime.Today;
    public DateTime? DataZakonczenia { get; set; }
    public decimal KosztNaprawy { get; set; }

    public bool CzyWTrakcie => DataZakonczenia is null;

    public void ZakonczNaprawe(decimal koszt, DateTime? data = null)
    {
        if (koszt < 0)
            throw new ArgumentOutOfRangeException(nameof(koszt), "Koszt naprawy nie może być ujemny.");

        KosztNaprawy = koszt;
        DataZakonczenia = (data ?? DateTime.Today).Date;
    }

    public override string ToString() =>
        CzyWTrakcie
            ? $"SERWIS #{Id} (sprzęt #{SprzetId}): {OpisUsterki} [w trakcie]"
            : $"SERWIS #{Id} (sprzęt #{SprzetId}): {OpisUsterki} - {KosztNaprawy:0.00} zł ({DataZakonczenia:yyyy-MM-dd})";
}
