using Microsoft.Data.Sqlite;
using projekt.Models;

namespace projekt.Database;

public class BazaSprzetu
{
    private readonly string _connectionString;

    public BazaSprzetu(string sciezkaDb = "wypozyczalnia.db")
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

            CREATE TABLE IF NOT EXISTS Wypozyczenia (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                SprzetId INTEGER NOT NULL,
                NazwaSprzetu TEXT NOT NULL,
                Klient TEXT NOT NULL,
                DataOd TEXT NOT NULL,
                DataZwrotu TEXT,
                CenaZaDzien REAL NOT NULL
            );
            """;
        cmd.ExecuteNonQuery();

        DodajKolumneJesliBrak(polaczenie, "Sprzet", "Rozmiar TEXT NOT NULL DEFAULT 'M'");
        DodajKolumneJesliBrak(polaczenie, "Sprzet", "CenaZaDzien REAL NOT NULL DEFAULT 0");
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
            // Kolumna już istnieje
        }
    }

    public void DodajSprzet(SprzetSportowy s)
    {
        using var polaczenie = new SqliteConnection(_connectionString);
        polaczenie.Open();

        using var cmd = polaczenie.CreateCommand();
        cmd.CommandText = """
            INSERT INTO Sprzet (Nazwa, Kategoria, Rozmiar, CenaZaDzien, Status)
            VALUES ($nazwa, $kategoria, $rozmiar, $cena, $status);
            """;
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
        cmdInsert.CommandText = """
            INSERT INTO Wypozyczenia (SprzetId, NazwaSprzetu, Klient, DataOd, DataZwrotu, CenaZaDzien)
            VALUES ($sprzetId, $nazwa, $klient, $dataOd, NULL, $cena);
            """;
        cmdInsert.Parameters.AddWithValue("$sprzetId", wypozyczenie.SprzetId);
        cmdInsert.Parameters.AddWithValue("$nazwa", wypozyczenie.NazwaSprzetu);
        cmdInsert.Parameters.AddWithValue("$klient", wypozyczenie.Klient);
        cmdInsert.Parameters.AddWithValue("$dataOd", wypozyczenie.DataOd.ToString("yyyy-MM-dd"));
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
        cmd.CommandText = "SELECT Id, SprzetId, NazwaSprzetu, Klient, DataOd, DataZwrotu, CenaZaDzien FROM Wypozyczenia ORDER BY Id DESC;";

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
                CenaZaDzien = Convert.ToDecimal(r.GetDouble(6))
            });
        }
        return lista;
    }
}
