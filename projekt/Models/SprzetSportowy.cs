using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WypozyczalniaSprzetuSportowego.Models
{
    public abstract class SprzetSportowy
    {
        private decimal _cenaZaDobe;

        public int Id { get; set; }
        public string Nazwa { get; set; } = string.Empty;
        public string Marka { get; set; } = string.Empty;
        public bool CzyDostepny { get; set; } = true;
        public decimal CenaZaDobe
        {
            get => _cenaZaDobe;
            set
            {
                if (value < 0)
                    throw new ArgumentException("Cena za dobę nie może być ujemna.");
                _cenaZaDobe = value;
            }
        }
        public abstract decimal ObliczKosztWypozyczenia(int liczbaDni);
        public virtual string PobierzTypSprzetu() => GetType().Name;
        public override string ToString() => $"{Nazwa} ({Marka}) - {CenaZaDobe:F2} zł/doba";
    }
}
