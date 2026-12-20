using projekt.Database;
using projekt.Models;
using projekt.Services;

namespace projekt;

public partial class Form1 : Form
{
    private readonly MagazynZadan _magazyn = new();
    private readonly BazaZadan _baza = new();

    public Form1()
    {
        InitializeComponent();
        _magazyn.Lista = _baza.PobierzWszystkie();
    }

    private void Form1_Load(object sender, EventArgs e)
    {
    }
}

