using Microsoft.Data.Sqlite;
using projekt.Models;

namespace projekt.Database;

public class BazaZadan
{
    private readonly string _connectionString;

    public BazaZadan(string sciezkaDb = "zadania.db")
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
            CREATE TABLE IF NOT EXISTS Zadania (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Tytul TEXT NOT NULL,
                Priorytet INTEGER NOT NULL,
                CzyZrobione INTEGER NOT NULL
            );
            """;
        cmd.ExecuteNonQuery();
    }

    public void Dodaj(Zadanie zadanie)
    {
        using var polaczenie = new SqliteConnection(_connectionString);
        polaczenie.Open();

        using var cmd = polaczenie.CreateCommand();
        cmd.CommandText = """
            INSERT INTO Zadania (Tytul, Priorytet, CzyZrobione)
            VALUES ($tytul, $priorytet, $czyZrobione);
            """;
        cmd.Parameters.AddWithValue("$tytul", zadanie.Tytul);
        cmd.Parameters.AddWithValue("$priorytet", (int)zadanie.Priorytet);
        cmd.Parameters.AddWithValue("$czyZrobione", zadanie.CzyZrobione ? 1 : 0);
        cmd.ExecuteNonQuery();
    }

    public List<Zadanie> PobierzWszystkie()
    {
        var wynik = new List<Zadanie>();

        using var polaczenie = new SqliteConnection(_connectionString);
        polaczenie.Open();

        using var cmd = polaczenie.CreateCommand();
        cmd.CommandText = "SELECT Id, Tytul, Priorytet, CzyZrobione FROM Zadania ORDER BY Id;";

        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            wynik.Add(new Zadanie
            {
                Id = reader.GetInt32(0),
                Tytul = reader.GetString(1),
                Priorytet = (Priorytet)reader.GetInt32(2),
                CzyZrobione = reader.GetInt32(3) == 1
            });
        }

        return wynik;
    }
}
