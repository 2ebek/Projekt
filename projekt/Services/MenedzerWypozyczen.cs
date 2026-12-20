using System;
using System.Collections.Generic;
using System.Linq;
using projekt.Models;

namespace projekt.Services;

public class MenedzerWypozyczen
{
    public Wypozyczenie WydajSprzet(
        SprzetSportowy sprzet,
        Klient klient,
        int dni,
        IEnumerable<Wypozyczenie> aktywneWypozyczenia,
        IEnumerable<Rezerwacja> rezerwacje,
        bool stalyKlient = false)
    {
        if (sprzet.Status != StatusWypozyczenia.Dostepny)
            throw new InvalidOperationException($"Sprzęt '{sprzet.Nazwa}' ma status: {sprzet.Status}.");

        int aktywneKlienta = aktywneWypozyczenia.Count(w => w.DataZwrotu is null && w.Klient == klient.ImieNazwisko);
        if (!klient.CzyMozeWypozyczyc(aktywneKlienta))
            throw new InvalidOperationException($"Klient {klient.ImieNazwisko} nie może wypożyczyć sprzętu (limit lub blokada).");

        int liczbaDni = Math.Max(1, dni);
        DateTime odKiedy = DateTime.Today;
        DateTime doKiedy = odKiedy.AddDays(liczbaDni - 1);

        bool obcaRezerwacja = rezerwacje.Any(r =>
            r.SprzetId == sprzet.Id &&
            r.KlientId != klient.Id &&
            r.CzyKoliduje(odKiedy, doKiedy));

        if (obcaRezerwacja)
            throw new InvalidOperationException("Sprzęt jest w tym terminie zarezerwowany przez innego klienta.");

        var cennik = new Cennik(sprzet.CenaZaDzien);
        decimal koszt = cennik.ObliczKosztNajmu(liczbaDni, stalyKlient);
        decimal stawkaZaDzien = Math.Round(koszt / liczbaDni, 2, MidpointRounding.AwayFromZero);

        return new Wypozyczenie
        {
            SprzetId = sprzet.Id,
            NazwaSprzetu = sprzet.Nazwa,
            Klient = klient.ImieNazwisko,
            DataOd = odKiedy,
            DataZwrotu = null,
            PlanowaneDni = liczbaDni,
            CenaZaDzien = stawkaZaDzien
        };
    }

    public decimal PodsumujPrzychod(IEnumerable<Wypozyczenie> wypozyczenia, IEnumerable<KartaSerwisowa> serwisy)
    {
        decimal przychod = wypozyczenia.Where(w => w.DataZwrotu is not null).Sum(w => w.KosztCalkowity);
        decimal kosztySerwisu = serwisy.Sum(s => s.KosztNaprawy);
        return Math.Round(przychod - kosztySerwisu, 2, MidpointRounding.AwayFromZero);
    }

    public List<SprzetSportowy> NajpopularniejszySprzet(
        IEnumerable<SprzetSportowy> sprzet,
        IEnumerable<Wypozyczenie> wypozyczenia,
        int top = 3)
    {
        var licznik = wypozyczenia
            .GroupBy(w => w.SprzetId)
            .ToDictionary(g => g.Key, g => g.Count());

        return sprzet
            .OrderByDescending(s => licznik.GetValueOrDefault(s.Id, 0))
            .ThenBy(s => s.Nazwa)
            .Take(Math.Max(1, top))
            .ToList();
    }
}
