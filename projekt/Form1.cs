using System.Drawing;
using System.Globalization;
using System.Text.Json;
using Microsoft.Data.Sqlite;
using projekt.Models;
using projekt.Services;

namespace projekt;

public partial class Form1 : Form
{
    private readonly BazaWypozyczalni _baza = new("wypozyczalnia_v2.db");
    private readonly MenedzerWypozyczen _menedzer = new();
    private readonly EksporterRaportu _eksporter = new();
    private readonly WalidatorDanych _walidator = new();

    private List<SprzetSportowy> _sprzet = new();
    private List<Wypozyczenie> _wypozyczenia = new();
    private List<Klient> _klienci = new();
    private readonly List<Rezerwacja> _rezerwacje = new();
    private readonly List<KartaSerwisowa> _serwisy = new();

    private TextBox txtNazwa = null!;
    private ComboBox cmbKategoria = null!;
    private TextBox txtRozmiar = null!;
    private TextBox txtCena = null!;
    private TextBox txtKlient = null!;
    private TextBox txtTelefon = null!;
    private TextBox txtDni = null!;
    private CheckBox chkStalyKlient = null!;
    private ComboBox cmbFiltr = null!;
    private Label lblPodsumowanie = null!;

    private ListBox lstSprzet = null!;
    private ListBox lstWypozyczenia = null!;
    private ListBox lstHistoria = null!;
    private ListBox lstKlienci = null!;

    public Form1()
    {
        InitializeComponent();
        ZbudujInterfejs();
        Load += Form1_Load;
    }

    private void ZbudujInterfejs()
    {
        Text = "Wypo¿yczalnia sprzêtu sportowego";
        ClientSize = new Size(1160, 560);

        txtNazwa = new TextBox { Left = 16, Top = 16, Width = 150, PlaceholderText = "Nazwa sprzêtu" };

        cmbKategoria = new ComboBox
        {
            Left = 174,
            Top = 16,
            Width = 170,
            DropDownStyle = ComboBoxStyle.DropDown
        };
        cmbKategoria.Items.AddRange(new object[]
        {
            "Rowery",
            "E-bike / MTB",
            "Sprzêt wodny (kajaki, SUP)",
            "Turystyka i biwak",
            "Tenis i sporty rakietowe",
            "Bie¿nie i orbitreki",
            "Wioœlarze",
            "Ciê¿ary i si³ownia",
            "Sprzêt zimowy (narty)",
            "Snowboard",
            "Baga¿ i akcesoria",
            "Ogólne"
        });
        cmbKategoria.SelectedIndex = 0;

        txtRozmiar = new TextBox { Left = 352, Top = 16, Width = 75, PlaceholderText = "Rozmiar" };
        txtCena = new TextBox { Left = 435, Top = 16, Width = 85, PlaceholderText = "Cena/doba" };
        txtDni = new TextBox { Left = 528, Top = 16, Width = 60, Text = "1", PlaceholderText = "Dni" };
        chkStalyKlient = new CheckBox { Left = 596, Top = 18, Width = 105, Text = "Sta³y klient" };

        cmbFiltr = new ComboBox
        {
            Left = 710,
            Top = 16,
            Width = 125,
            DropDownStyle = ComboBoxStyle.DropDownList
        };
        cmbFiltr.Items.AddRange(new object[] { "Wszystko", "Dostepny", "Wypozyczony", "Serwis" });
        cmbFiltr.SelectedIndex = 0;
        cmbFiltr.SelectedIndexChanged += (_, _) => OdswiezWidok();

        txtCena.KeyPress += (_, e) =>
        {
            bool dozwolone = char.IsDigit(e.KeyChar)
                || e.KeyChar is ',' or '.'
                || char.IsControl(e.KeyChar);

            if (!dozwolone)
                e.Handled = true;
        };

        txtDni.KeyPress += (_, e) =>
        {
            bool dozwolone = char.IsDigit(e.KeyChar) || char.IsControl(e.KeyChar);
            if (!dozwolone)
                e.Handled = true;
        };

        txtKlient = new TextBox { Left = 16, Top = 54, Width = 200, PlaceholderText = "Imiê i nazwisko klienta" };
        txtTelefon = new TextBox { Left = 224, Top = 54, Width = 130, PlaceholderText = "Telefon" };

        var btnDodajKlienta = new Button { Left = 362, Top = 52, Width = 115, Height = 30, Text = "Dodaj klienta" };
        var btnDodajSprzet = new Button { Left = 485, Top = 52, Width = 115, Height = 30, Text = "Dodaj sprzêt" };
        var btnWypozycz = new Button { Left = 608, Top = 52, Width = 105, Height = 30, Text = "Wypo¿ycz" };
        var btnZwroc = new Button { Left = 721, Top = 52, Width = 90, Height = 30, Text = "Zwróæ" };
        var btnRaport = new Button { Left = 819, Top = 52, Width = 145, Height = 30, Text = "Eksport TXT + JSON" };

        btnDodajKlienta.Click += BtnDodajKlienta_Click;
        btnDodajSprzet.Click += BtnDodajSprzet_Click;
        btnWypozycz.Click += BtnWypozycz_Click;
        btnZwroc.Click += BtnZwroc_Click;
        btnRaport.Click += BtnRaport_Click;

        var lblSprzet = new Label { Left = 16, Top = 96, Width = 320, Text = "Sprzêt" };
        var lblWypozyczenia = new Label { Left = 346, Top = 96, Width = 270, Text = "Wypo¿yczenia (aktywne)" };
        var lblHistoria = new Label { Left = 626, Top = 96, Width = 300, Text = "Historia (zwrócone)" };
        var lblKlienci = new Label { Left = 936, Top = 96, Width = 208, Text = "Klienci" };

        lstSprzet = new ListBox { Left = 16, Top = 116, Width = 320, Height = 385 };
        lstWypozyczenia = new ListBox { Left = 346, Top = 116, Width = 270, Height = 385 };
        lstHistoria = new ListBox { Left = 626, Top = 116, Width = 300, Height = 385 };
        lstKlienci = new ListBox { Left = 936, Top = 116, Width = 208, Height = 385 };

        lblPodsumowanie = new Label
        {
            Left = 16,
            Top = 514,
            Width = 1128,
            Text = "Bilans: 0,00 z³ | Aktywne wypo¿yczenia: 0"
        };

        Controls.AddRange(new Control[]
        {
            txtNazwa, cmbKategoria, txtRozmiar, txtCena, txtDni, chkStalyKlient, cmbFiltr,
            txtKlient, txtTelefon,
            btnDodajKlienta, btnDodajSprzet, btnWypozycz, btnZwroc, btnRaport,
            lblSprzet, lblWypozyczenia, lblHistoria, lblKlienci,
            lstSprzet, lstWypozyczenia, lstHistoria, lstKlienci,
            lblPodsumowanie
        });
    }

    private void Form1_Load(object? sender, EventArgs e)
    {
        WczytajZBazy();
    }

    private void WczytajZBazy()
    {
        try
        {
            _sprzet = _baza.PobierzSprzet();
            _wypozyczenia = _baza.PobierzWypozyczenia();
            _klienci = _baza.PobierzKlientow();
            OdswiezWidok();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"B³¹d odczytu bazy: {ex.Message}");
        }
    }

    private void OdswiezWidok()
    {
        var filtr = cmbFiltr.SelectedItem?.ToString() ?? "Wszystko";
        var widocznySprzet = filtr == "Wszystko"
            ? _sprzet
            : _sprzet.Where(s => s.Status.ToString() == filtr).ToList();

        var aktywneWypozyczenia = _wypozyczenia.Where(w => w.DataZwrotu is null).ToList();
        var historiaWypozyczen = _wypozyczenia.Where(w => w.DataZwrotu is not null).ToList();

        lstSprzet.DataSource = null;
        lstSprzet.DataSource = widocznySprzet;

        lstWypozyczenia.DataSource = null;
        lstWypozyczenia.DataSource = aktywneWypozyczenia;

        lstHistoria.DataSource = null;
        lstHistoria.DataSource = historiaWypozyczen;

        lstKlienci.DataSource = null;
        lstKlienci.DataSource = _klienci;

        decimal bilans = _menedzer.PodsumujPrzychod(_wypozyczenia, _serwisy);
        lblPodsumowanie.Text =
            $"Bilans: {bilans:0.00} z³ | Aktywne: {aktywneWypozyczenia.Count} | Historia: {historiaWypozyczen.Count} | Klienci: {_klienci.Count}";
    }

    private void BtnDodajKlienta_Click(object? sender, EventArgs e)
    {
        if (!_walidator.CzyPoprawnaNazwa(txtKlient.Text, out var bladNazwy))
        {
            MessageBox.Show(bladNazwy);
            return;
        }

        if (!_walidator.CzyPoprawnyTelefon(txtTelefon.Text, out var bladTel))
        {
            MessageBox.Show(bladTel);
            return;
        }

        try
        {
            var klient = new Klient
            {
                ImieNazwisko = txtKlient.Text.Trim(),
                Telefon = txtTelefon.Text.Trim()
            };

            _baza.DodajKlienta(klient);
            txtKlient.Clear();
            txtTelefon.Clear();
            WczytajZBazy();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"B³¹d zapisu klienta: {ex.Message}");
        }
    }

    private void BtnDodajSprzet_Click(object? sender, EventArgs e)
    {
        if (!_walidator.CzyPoprawnaNazwa(txtNazwa.Text, out var bladNazwy))
        {
            MessageBox.Show(bladNazwy);
            return;
        }

        string cenaTekst = txtCena.Text.Trim().Replace(',', '.');
        if (!decimal.TryParse(cenaTekst, NumberStyles.Any, CultureInfo.InvariantCulture, out var cena) || cena <= 0m)
        {
            MessageBox.Show("Podaj poprawn¹ cenê za dobê (np. 45).");
            return;
        }

        string kategoria = string.IsNullOrWhiteSpace(cmbKategoria.Text)
            ? "Ogólne"
            : cmbKategoria.Text.Trim();

        try
        {
            var sprzet = new SprzetSportowy
            {
                Nazwa = txtNazwa.Text.Trim(),
                Kategoria = kategoria,
                Rozmiar = string.IsNullOrWhiteSpace(txtRozmiar.Text) ? "M" : txtRozmiar.Text.Trim(),
                CenaZaDzien = cena,
                Status = StatusWypozyczenia.Dostepny
            };

            _baza.DodajSprzet(sprzet);
            txtNazwa.Clear();
            txtRozmiar.Clear();
            txtCena.Clear();
            WczytajZBazy();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"B³¹d zapisu: {ex.Message}");
        }
    }

    private void BtnWypozycz_Click(object? sender, EventArgs e)
    {
        if (lstSprzet.SelectedItem is not SprzetSportowy wybranySprzet)
        {
            MessageBox.Show("Wybierz sprzêt z listy.");
            return;
        }

        var klient = lstKlienci.SelectedItem as Klient;
        if (klient is null && !string.IsNullOrWhiteSpace(txtKlient.Text))
        {
            klient = new Klient { Id = 0, ImieNazwisko = txtKlient.Text.Trim() };
        }

        if (klient is null)
        {
            MessageBox.Show("Wybierz klienta z listy po prawej lub wpisz jego imiê i nazwisko.");
            return;
        }

        if (!int.TryParse(txtDni.Text, out int dni) || dni < 1)
            dni = 1;

        try
        {
            var wyp = _menedzer.WydajSprzet(
                wybranySprzet,
                klient,
                dni,
                _wypozyczenia,
                _rezerwacje,
                chkStalyKlient.Checked);

            wyp.PlanowaneDni = dni;
            _baza.Wypozycz(wyp);
            WczytajZBazy();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message);
        }
    }

    private void BtnZwroc_Click(object? sender, EventArgs e)
    {
        if (lstWypozyczenia.SelectedItem is not Wypozyczenie wyp || wyp.DataZwrotu is not null)
        {
            MessageBox.Show("Wybierz aktywne wypo¿yczenie na liœcie Wypo¿yczenia.");
            return;
        }

        try
        {
            _baza.Zwroc(wyp.Id, wyp.SprzetId);
            WczytajZBazy();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"B³¹d zwrotu: {ex.Message}");
        }
    }

    private void BtnRaport_Click(object? sender, EventArgs e)
    {
        try
        {
            _eksporter.ZapiszJson("raport.json", _sprzet, _wypozyczenia);
            _eksporter.ZapiszRaportTxt("raport.txt", _sprzet, _wypozyczenia);
            MessageBox.Show("Zapisano raport.json oraz raport.txt");
        }
        catch (Exception ex)
        {
            MessageBox.Show($"B³¹d eksportu: {ex.Message}");
        }
    }

    private sealed class EksporterRaportu
    {
        public void ZapiszJson(string sciezka, List<SprzetSportowy> sprzet, List<Wypozyczenie> wypozyczenia)
        {
            var dane = new { Sprzet = sprzet, Wypozyczenia = wypozyczenia };
            var json = JsonSerializer.Serialize(dane, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(sciezka, json);
        }

        public void ZapiszRaportTxt(string sciezka, List<SprzetSportowy> sprzet, List<Wypozyczenie> wypozyczenia)
        {
            using var writer = new StreamWriter(sciezka);
            writer.WriteLine("=== RAPORT WYPO¯YCZALNI ===");
            writer.WriteLine($"Data: {DateTime.Now:yyyy-MM-dd HH:mm}");
            writer.WriteLine();
            writer.WriteLine("--- Sprzêt ---");
            foreach (var s in sprzet) writer.WriteLine(s);
            writer.WriteLine();
            writer.WriteLine("--- Historia wypo¿yczeñ ---");
            foreach (var w in wypozyczenia) writer.WriteLine(w);
        }
    }

    private sealed class BazaWypozyczalni
    {
        private readonly string _connectionString;

        public BazaWypozyczalni(string sciezkaDb = "wypozyczalnia.db")
        {
            _connectionString = $"Data Source={sciezkaDb}";
            Inicjalizuj();
        }

        private void Inicjalizuj()
        {
            using var polaczenie = new SqliteConnection(_connectionString);
            polaczenie.Open();
            using var cmd = polaczenie.CreateCommand();
            cmd.CommandText = """
                CREATE TABLE IF NOT EXISTS Sprzet (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Nazwa TEXT NOT NULL,
                    Kategoria TEXT NOT NULL,
                    Rozmiar TEXT NOT NULL DEFAULT 'M',
                    CenaZaDzien REAL NOT NULL DEFAULT 0,
                    Status INTEGER NOT NULL
                );
                CREATE TABLE IF NOT EXISTS Klienci (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    ImieNazwisko TEXT NOT NULL,
                    Telefon TEXT NOT NULL,
                    Email TEXT NOT NULL DEFAULT '',
                    LimitWypozyczen INTEGER NOT NULL DEFAULT 3,
                    CzyZablokowany INTEGER NOT NULL DEFAULT 0
                );
                CREATE TABLE IF NOT EXISTS Wypozyczenia (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    SprzetId INTEGER NOT NULL,
                    NazwaSprzetu TEXT NOT NULL,
                    Klient TEXT NOT NULL,
                    DataOd TEXT NOT NULL,
                    DataZwrotu TEXT,
                    PlanowaneDni INTEGER NOT NULL DEFAULT 1,
                    CenaZaDzien REAL NOT NULL
                );
                """;
            cmd.ExecuteNonQuery();

            DodajKolumneJesliBrak(polaczenie, "Sprzet", "Rozmiar TEXT NOT NULL DEFAULT 'M'");
            DodajKolumneJesliBrak(polaczenie, "Sprzet", "CenaZaDzien REAL NOT NULL DEFAULT 0");
            DodajKolumneJesliBrak(polaczenie, "Wypozyczenia", "PlanowaneDni INTEGER NOT NULL DEFAULT 1");
            DodajKolumneJesliBrak(polaczenie, "Klienci", "Email TEXT NOT NULL DEFAULT ''");
            DodajKolumneJesliBrak(polaczenie, "Klienci", "LimitWypozyczen INTEGER NOT NULL DEFAULT 3");
            DodajKolumneJesliBrak(polaczenie, "Klienci", "CzyZablokowany INTEGER NOT NULL DEFAULT 0");
        }

        private static void DodajKolumneJesliBrak(SqliteConnection polaczenie, string tabela, string definicja)
        {
            try
            {
                using var cmd = polaczenie.CreateCommand();
                cmd.CommandText = $"ALTER TABLE {tabela} ADD COLUMN {definicja};";
                cmd.ExecuteNonQuery();
            }
            catch (SqliteException)
            {
            }
        }

        public void DodajKlienta(Klient k)
        {
            using var polaczenie = new SqliteConnection(_connectionString);
            polaczenie.Open();
            using var cmd = polaczenie.CreateCommand();
            cmd.CommandText = """
                INSERT INTO Klienci (ImieNazwisko, Telefon, Email, LimitWypozyczen, CzyZablokowany)
                VALUES ($nazwa, $tel, $email, $limit, $blokada);
                """;
            cmd.Parameters.AddWithValue("$nazwa", k.ImieNazwisko);
            cmd.Parameters.AddWithValue("$tel", k.Telefon);
            cmd.Parameters.AddWithValue("$email", k.Email);
            cmd.Parameters.AddWithValue("$limit", k.LimitWypozyczen);
            cmd.Parameters.AddWithValue("$blokada", k.CzyZablokowany ? 1 : 0);
            cmd.ExecuteNonQuery();
        }

        public List<Klient> PobierzKlientow()
        {
            var lista = new List<Klient>();
            using var polaczenie = new SqliteConnection(_connectionString);
            polaczenie.Open();
            using var cmd = polaczenie.CreateCommand();
            cmd.CommandText = "SELECT Id, ImieNazwisko, Telefon, Email, LimitWypozyczen, CzyZablokowany FROM Klienci ORDER BY Id;";
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                lista.Add(new Klient
                {
                    Id = r.GetInt32(0),
                    ImieNazwisko = r.GetString(1),
                    Telefon = r.GetString(2),
                    Email = r.IsDBNull(3) ? string.Empty : r.GetString(3),
                    LimitWypozyczen = r.IsDBNull(4) ? 3 : r.GetInt32(4),
                    CzyZablokowany = !r.IsDBNull(5) && r.GetInt32(5) != 0
                });
            }
            return lista;
        }

        public void DodajSprzet(SprzetSportowy s)
        {
            using var polaczenie = new SqliteConnection(_connectionString);
            polaczenie.Open();
            using var cmd = polaczenie.CreateCommand();
            cmd.CommandText = "INSERT INTO Sprzet (Nazwa, Kategoria, Rozmiar, CenaZaDzien, Status) VALUES ($nazwa, $kategoria, $rozmiar, $cena, $status);";
            cmd.Parameters.AddWithValue("$nazwa", s.Nazwa);
            cmd.Parameters.AddWithValue("$kategoria", s.Kategoria);
            cmd.Parameters.AddWithValue("$rozmiar", s.Rozmiar);
            cmd.Parameters.AddWithValue("$cena", (double)s.CenaZaDzien);
            cmd.Parameters.AddWithValue("$status", (int)s.Status);
            cmd.ExecuteNonQuery();
        }

        public void Wypozycz(Wypozyczenie wypozyczenie)
        {
            using var polaczenie = new SqliteConnection(_connectionString);
            polaczenie.Open();
            using var tx = polaczenie.BeginTransaction();

            using var cmdInsert = polaczenie.CreateCommand();
            cmdInsert.Transaction = tx;
            cmdInsert.CommandText = "INSERT INTO Wypozyczenia (SprzetId, NazwaSprzetu, Klient, DataOd, DataZwrotu, PlanowaneDni, CenaZaDzien) VALUES ($sprzetId, $nazwa, $klient, $dataOd, NULL, $dni, $cena);";
            cmdInsert.Parameters.AddWithValue("$sprzetId", wypozyczenie.SprzetId);
            cmdInsert.Parameters.AddWithValue("$nazwa", wypozyczenie.NazwaSprzetu);
            cmdInsert.Parameters.AddWithValue("$klient", wypozyczenie.Klient);
            cmdInsert.Parameters.AddWithValue("$dataOd", wypozyczenie.DataOd.ToString("yyyy-MM-dd"));
            cmdInsert.Parameters.AddWithValue("$dni", Math.Max(1, wypozyczenie.PlanowaneDni));
            cmdInsert.Parameters.AddWithValue("$cena", (double)wypozyczenie.CenaZaDzien);
            cmdInsert.ExecuteNonQuery();

            using var cmdUpdate = polaczenie.CreateCommand();
            cmdUpdate.Transaction = tx;
            cmdUpdate.CommandText = "UPDATE Sprzet SET Status = $status WHERE Id = $id;";
            cmdUpdate.Parameters.AddWithValue("$status", (int)StatusWypozyczenia.Wypozyczony);
            cmdUpdate.Parameters.AddWithValue("$id", wypozyczenie.SprzetId);
            cmdUpdate.ExecuteNonQuery();

            tx.Commit();
        }

        public void Zwroc(int wypozyczenieId, int sprzetId)
        {
            using var polaczenie = new SqliteConnection(_connectionString);
            polaczenie.Open();
            using var tx = polaczenie.BeginTransaction();

            using var cmdWyp = polaczenie.CreateCommand();
            cmdWyp.Transaction = tx;
            cmdWyp.CommandText = "UPDATE Wypozyczenia SET DataZwrotu = $data WHERE Id = $id;";
            cmdWyp.Parameters.AddWithValue("$data", DateTime.Today.ToString("yyyy-MM-dd"));
            cmdWyp.Parameters.AddWithValue("$id", wypozyczenieId);
            cmdWyp.ExecuteNonQuery();

            using var cmdSprzet = polaczenie.CreateCommand();
            cmdSprzet.Transaction = tx;
            cmdSprzet.CommandText = "UPDATE Sprzet SET Status = $status WHERE Id = $id;";
            cmdSprzet.Parameters.AddWithValue("$status", (int)StatusWypozyczenia.Dostepny);
            cmdSprzet.Parameters.AddWithValue("$id", sprzetId);
            cmdSprzet.ExecuteNonQuery();

            tx.Commit();
        }

        public List<SprzetSportowy> PobierzSprzet()
        {
            var lista = new List<SprzetSportowy>();
            using var polaczenie = new SqliteConnection(_connectionString);
            polaczenie.Open();
            using var cmd = polaczenie.CreateCommand();
            cmd.CommandText = "SELECT Id, Nazwa, Kategoria, Rozmiar, CenaZaDzien, Status FROM Sprzet ORDER BY Id;";
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                lista.Add(new SprzetSportowy
                {
                    Id = r.GetInt32(0),
                    Nazwa = r.GetString(1),
                    Kategoria = r.GetString(2),
                    Rozmiar = r.GetString(3),
                    CenaZaDzien = Convert.ToDecimal(r.GetDouble(4)),
                    Status = (StatusWypozyczenia)r.GetInt32(5)
                });
            }
            return lista;
        }

        public List<Wypozyczenie> PobierzWypozyczenia()
        {
            var lista = new List<Wypozyczenie>();
            using var polaczenie = new SqliteConnection(_connectionString);
            polaczenie.Open();
            using var cmd = polaczenie.CreateCommand();
            cmd.CommandText = "SELECT Id, SprzetId, NazwaSprzetu, Klient, DataOd, DataZwrotu, PlanowaneDni, CenaZaDzien FROM Wypozyczenia ORDER BY Id DESC;";
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                lista.Add(new Wypozyczenie
                {
                    Id = r.GetInt32(0),
                    SprzetId = r.GetInt32(1),
                    NazwaSprzetu = r.GetString(2),
                    Klient = r.GetString(3),
                    DataOd = DateTime.Parse(r.GetString(4)),
                    DataZwrotu = r.IsDBNull(5) ? null : DateTime.Parse(r.GetString(5)),
                    PlanowaneDni = r.IsDBNull(6) ? 1 : r.GetInt32(6),
                    CenaZaDzien = Convert.ToDecimal(r.GetDouble(7))
                });
            }
            return lista;
        }
    }
}
