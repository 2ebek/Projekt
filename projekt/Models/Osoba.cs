namespace projekt.Models;

public class Osoba
{
    public int Id { get; set; }
    public string ImieNazwisko { get; set; } = "";
    public string Telefon { get; set; } = "";

    public override string ToString() => $"{ImieNazwisko} ({Telefon})";
}
