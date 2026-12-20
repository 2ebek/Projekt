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
                Status INTEGER NOT NULL,
                Wypozyczajacy TEXT
            );
            """;
        cmd.ExecuteNonQuery();
    }

    public void Dodaj(SprzetSportowy sprzęt)
    {
        using var polaczenie = new SqliteConnection(_connectionString);
        polaczenie.Open();

        using var cmd = polaczenie.CreateCommand();
        cmd.CommandText = """
            INSERT INTO Sprzet (Nazwa, Kategoria, Status, Wypozyczajacy)
            VALUES ($nazwa, $kategoria, $status, $wypozyczajacy);
            """;
        cmd.Parameters.AddWithValue("$nazwa", sprzęt.Nazwa);
        cmd.Parameters.AddWithValue("$kategoria", sprzęt.Kategoria);
        cmd.Parameters.AddWithValue("$status", (int)sprzęt.Status);
        cmd.Parameters.AddWithValue("$wypozyczajacy", (object?)sprzęt.Wypozyczajacy ?? DBNull.Value);
        cmd.ExecuteNonQuery();
    }

    public void ZmienStatus(int id, StatusWypozyczenia status, string? wypozyczajacy)
    {
        using var polaczenie = new SqliteConnection(_connectionString);
        polaczenie.Open();

        using var cmd = polaczenie.CreateCommand();
        cmd.CommandText = """
            UPDATE Sprzet
            SET Status = $status, Wypozyczajacy = $wypozyczajacy
            WHERE Id = $id;
            """;
        cmd.Parameters.AddWithValue("$id", id);
        cmd.Parameters.AddWithValue("$status", (int)status);
        cmd.Parameters.AddWithValue("$wypozyczajacy", (object?)wypozyczajacy ?? DBNull.Value);
        cmd.ExecuteNonQuery();
    }

    public List<SprzetSportowy> PobierzWszystko()
    {
        var wynik = new List<SprzetSportowy>();

        using var polaczenie = new SqliteConnection(_connectionString);
        polaczenie.Open();

        using var cmd = polaczenie.CreateCommand();
        cmd.CommandText = "SELECT Id, Nazwa, Kategoria, Status, Wypozyczajacy FROM Sprzet ORDER BY Id;";

        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            wynik.Add(new SprzetSportowy
            {
                Id = reader.GetInt32(0),
                Nazwa = reader.GetString(1),
                Kategoria = reader.GetString(2),
                Status = (StatusWypozyczenia)reader.GetInt32(3),
                Wypozyczajacy = reader.IsDBNull(4) ? null : reader.GetString(4)
            });
        }

        return wynik;
    }
}
