using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace projekt.Models;

public class SprzetSportowy
{
    public int Id { get; set; }
    public string Nazwa { get; set; } = "";
    public string Kategoria { get; set; } = "";
    public StatusWypozyczenia Status { get; set; } = StatusWypozyczenia.Dostepny;
    public string? Wypozyczajacy { get; set; }

    public override string ToString()
    {
        var kto = string.IsNullOrWhiteSpace(Wypozyczajacy) ? "" : $" - {Wypozyczajacy}";
        return $"[{Status}] {Nazwa} ({Kategoria}){kto}";
    }
}
