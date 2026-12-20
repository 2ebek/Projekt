using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WypozyczalniaSprzetuSportowego.Models
{
   public abstract class Osoba
    {
        public int Id { get; set; }
        public string Imie { get; set; } = string.Empty;
        public string Nazwisko { get; set; } = string.Empty;
        public string Telefon { get; set; } = string.Empty;
        public string PelneImieINazwisko => $"{Imie} {Nazwisko}".Trim();
    }
}
