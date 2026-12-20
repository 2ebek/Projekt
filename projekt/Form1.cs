using System.Drawing;
using projekt.Database;
using projekt.Models;
using projekt.Services;

namespace projekt;

public partial class Form1 : Form
{
    private readonly MagazynSprzetu _magazyn = new();
    private readonly BazaSprzetu _baza = new();
    private readonly string _plikJson = "sprzet.json";

    private TextBox txtNazwa = null!;
    private TextBox txtKategoria = null!;
    private TextBox txtKlient = null!;
    private Button btnDodaj = null!;
    private Button btnWypozycz = null!;
    private Button btnZwroc = null!;
    private Button btnZapiszJson = null!;
    private ListBox lstSprzet = null!;

    public Form1()
    {
        InitializeComponent();
        ZbudujInterfejs();
        Load += Form1_Load;
    }

    private void ZbudujInterfejs()
    {
        Text = "Wypo¿yczalnia sprzêtu sportowego";
        ClientSize = new Size(620, 380);

        txtNazwa = new TextBox { Left = 16, Top = 16, Width = 180, PlaceholderText = "Nazwa (np. Narty)" };
        txtKategoria = new TextBox { Left = 204, Top = 16, Width = 140, PlaceholderText = "Kategoria" };
        txtKlient = new TextBox { Left = 352, Top = 16, Width = 250, PlaceholderText = "Imiê i nazwisko klienta" };

        btnDodaj = new Button { Left = 16, Top = 54, Width = 110, Height = 30, Text = "Dodaj sprzêt" };
        btnWypozycz = new Button { Left = 134, Top = 54, Width = 110, Height = 30, Text = "Wypo¿ycz" };
        btnZwroc = new Button { Left = 252, Top = 54, Width = 110, Height = 30, Text = "Zwróæ" };
        btnZapiszJson = new Button { Left = 370, Top = 54, Width = 120, Height = 30, Text = "Zapisz JSON" };

        lstSprzet = new ListBox { Left = 16, Top = 98, Width = 588, Height = 266 };

        btnDodaj.Click += btnDodaj_Click;
        btnWypozycz.Click += btnWypozycz_Click;
        btnZwroc.Click += btnZwroc_Click;
        btnZapiszJson.Click += btnZapiszJson_Click;

        Controls.AddRange(new Control[]
        {
            txtNazwa, txtKategoria, txtKlient,
            btnDodaj, btnWypozycz, btnZwroc, btnZapiszJson,
            lstSprzet
        });
    }

    private void Form1_Load(object? sender, EventArgs e)
    {
        OdswiezListe();
    }

    private void OdswiezListe()
    {
        try
        {
            _magazyn.Lista = _baza.PobierzWszystko();
            lstSprzet.DataSource = null;
            lstSprzet.DataSource = _magazyn.Lista;
        }
        catch (Exception ex)
        {
            MessageBox.Show($"B³¹d odczytu bazy: {ex.Message}");
        }
    }

    private void btnDodaj_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtNazwa.Text))
        {
            MessageBox.Show("Podaj nazwê sprzêtu.");
            return;
        }

        try
        {
            var sprzêt = new SprzetSportowy
            {
                Nazwa = txtNazwa.Text.Trim(),
                Kategoria = string.IsNullOrWhiteSpace(txtKategoria.Text) ? "Ogólne" : txtKategoria.Text.Trim(),
                Status = StatusWypozyczenia.Dostepny
            };

            _baza.Dodaj(sprzêt);
            txtNazwa.Clear();
            txtKategoria.Clear();
            OdswiezListe();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"B³¹d zapisu: {ex.Message}");
        }
    }

    private void btnWypozycz_Click(object? sender, EventArgs e)
    {
        if (lstSprzet.SelectedItem is not SprzetSportowy wybrany)
            return;

        if (string.IsNullOrWhiteSpace(txtKlient.Text))
        {
            MessageBox.Show("Wpisz klienta w polu po prawej.");
            return;
        }

        _baza.ZmienStatus(wybrany.Id, StatusWypozyczenia.Wypozyczony, txtKlient.Text.Trim());
        txtKlient.Clear();
        OdswiezListe();
    }

    private void btnZwroc_Click(object? sender, EventArgs e)
    {
        if (lstSprzet.SelectedItem is not SprzetSportowy wybrany)
            return;

        _baza.ZmienStatus(wybrany.Id, StatusWypozyczenia.Dostepny, null);
        OdswiezListe();
    }

    private void btnZapiszJson_Click(object? sender, EventArgs e)
    {
        _magazyn.Zapisz(_plikJson);
        MessageBox.Show($"Zapisano do {_plikJson}");
    }
}
