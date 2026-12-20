using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace projekt.Services;

public class WalidatorDanych
{
    public bool CzyPoprawnaNazwa(string? nazwa, out string blad)
    {
        if (string.IsNullOrWhiteSpace(nazwa))
        {
            blad = "Nazwa nie może być pusta.";
            return false;
        }

        if (nazwa.Trim().Length < 2)
        {
            blad = "Nazwa musi mieć co najmniej 2 znaki.";
            return false;
        }

        blad = "";
        return true;
    }

    public bool CzyPoprawnyTelefon(string? telefon, out string blad)
    {
        var cyfry = new string((telefon ?? "").Where(char.IsDigit).ToArray());
        if (cyfry.Length < 7)
        {
            blad = "Podaj poprawny numer telefonu (min. 7 cyfr).";
            return false;
        }

        blad = "";
        return true;
    }

    public bool CzyPoprawnaKwota(string? tekst, out decimal kwota, out string blad)
    {
        string znormalizowany = (tekst ?? "").Trim().Replace(',', '.');
        if (!decimal.TryParse(znormalizowany, System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture, out kwota) || kwota <= 0m)
        {
            kwota = 0m;
            blad = "Kwota musi być liczbą większą od zera.";
            return false;
        }

        blad = "";
        return true;
    }
}
