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
    public string Kategoria { get; set; } = "Ogólne";
    public string Rozmiar { get; set; } = "M";
    public decimal CenaZaDzien { get; set; }
    public StatusWypozyczenia Status { get; set; } = StatusWypozyczenia.Dostepny;

    public override string ToString() =>
        $"[{Id}] {Nazwa} ({Kategoria}, rozm. {Rozmiar}) - {CenaZaDzien:0.00} zł/doba - {Status}";
}

