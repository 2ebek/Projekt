using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace projekt.Models;

public class Cennik
{
    public decimal StawkaZaDzien { get; set; }
    public decimal Kaucja { get; set; }
    public decimal KaraZaDzienSpoznienia { get; set; }

    public Cennik(decimal stawkaZaDzien, decimal kaucja = 0m, decimal karaZaDzienSpoznienia = 0m)
    {
        StawkaZaDzien = Math.Max(0m, stawkaZaDzien);
        Kaucja = Math.Max(0m, kaucja);
        KaraZaDzienSpoznienia = Math.Max(0m, karaZaDzienSpoznienia);
    }

    public decimal ObliczKosztNajmu(int dni, bool stalyKlient = false)
    {
        dni = Math.Max(1, dni);
        decimal rabat = dni >= 7 ? 0.15m : dni >= 3 ? 0.05m : 0m;
        if (stalyKlient) rabat += 0.05m;
        rabat = Math.Min(rabat, 0.30m);

        decimal suma = dni * StawkaZaDzien;
        return Math.Round(suma * (1m - rabat), 2);
    }

    public decimal ObliczKareZaOpoznienie(DateTime planowanyZwrot, DateTime faktycznyZwrot)
    {
        int dniSpoznienia = (faktycznyZwrot.Date - planowanyZwrot.Date).Days;
        if (dniSpoznienia <= 0) return 0m;
        return Math.Round(dniSpoznienia * KaraZaDzienSpoznienia, 2);
    }
}
