using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;
using projekt.Models;

namespace projekt.Services;

public class MagazynSprzetu
{
    public List<SprzetSportowy> Lista { get; set; } = new();

    public void Zapisz(string sciezka)
    {
        var json = JsonSerializer.Serialize(Lista, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(sciezka, json);
    }

    public void Wczytaj(string sciezka)
    {
        if (!File.Exists(sciezka)) return;
        var json = File.ReadAllText(sciezka);
        Lista = JsonSerializer.Deserialize<List<SprzetSportowy>>(json) ?? new();
    }
}
