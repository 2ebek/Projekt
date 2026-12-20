namespace projekt.Models;

public class Element
{
    public int Id { get; set; }
    public string Tytul { get; set; } = "";
    public StatusWypozyczenia Status { get; set; } = StatusWypozyczenia.Dostepny;

    public override string ToString() => $"[{Status}] {Tytul}";
}
