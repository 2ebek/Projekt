using System.Linq;

namespace projekt.Models;

public class Klient
{
    public int Id { get; set; }
    public string ImieNazwisko { get; set; } = string.Empty;
    public string Telefon { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public int LimitWypozyczen { get; set; } = 3;
    public bool CzyZablokowany { get; set; }

    public string TelefonZnormalizowany()
    {
        var cyfry = new string(Telefon.Where(char.IsDigit).ToArray());
        return string.IsNullOrWhiteSpace(cyfry) ? "brak" : cyfry;
    }

    public bool CzyMozeWypozyczyc(int aktualnieAktywne) =>
        !CzyZablokowany && aktualnieAktywne < LimitWypozyczen;

    public override string ToString()
    {
        var blokada = CzyZablokowany ? " [BLOKADA]" : string.Empty;
        return $"#{Id} {ImieNazwisko} | tel. {TelefonZnormalizowany()}{blokada}";
    }
}
