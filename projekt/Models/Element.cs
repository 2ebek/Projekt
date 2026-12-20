using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace projekt.Models;

public class Element
{
    public int Id { get; set; }
    public string Tytul { get; set; } = "";
    public Priorytet Priorytet { get; set; } = Priorytet.Normalny;
    public override string ToString() => $"[{Priorytet}] {Tytul}";
}
