using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



namespace projekt.Models;
public class Zadanie : Element
{
    public bool CzyZrobione { get; set; }
    public override string ToString() => $"{base.ToString()} - {(CzyZrobione ? "OK" : "do zrobienia")}";
}
