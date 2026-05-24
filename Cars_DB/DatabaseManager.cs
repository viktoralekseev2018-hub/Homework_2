using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.IO;

/// <summary>
/// Управление базой данных SQLite.
/// </summary>
class DatabaseManager
{
    private string _connectionString;
    public DatabaseManager(string dbPath)
    {
        _connectionString = $"Data Source={dbPath}";
    }
    public void InitializeDatabase(string brandCsvPath, string carCsvPath)
    {
        CreateTables();
        if (GetAllBrands().Count == 0 && File.Exists(brandCsvPath))
        {
            ImportBrandsFromCsv(brandCsvPath);
            Console.WriteLine($"[OK] Загружены марки из {brandCsvPath}");
        }
        if (GetAllCars().Count == 0 && File.Exists(carCsvPath))
        {
            ImportCarsFromCsv(carCsvPath);
            Console.WriteLine($"[OK] Загружены автомобили из {carCsvPath}");
        }
    }

    private void CreateTables()
    {
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();
        var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            CREATE TABLE IF NOT EXISTS brand (
                brand_id INTEGER PRIMARY KEY AUTOINCREMENT,
                brand_name TEXT NOT NULL
            );
            CREATE TABLE IF NOT EXISTS car (
                car_id INTEGER PRIMARY KEY AUTOINCREMENT,
                brand_id INTEGER NOT NULL,
                car_name TEXT NOT NULL,
                car_horsepower INTEGER NOT NULL,
                FOREIGN KEY (brand_id) REFERENCES brand(brand_id)
            );";
        cmd.ExecuteNonQuery();
    }

    private void ImportBrandsFromCsv(string path)
    {
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();
        string[] lines = File.ReadAllLines(path);
        for (int i = 1; i < lines.Length; i++)
        {
            string[] parts = lines[i].Split(';');
            if (parts.Length < 2) continue;
            var cmd = conn.CreateCommand();
            cmd.CommandText = "INSERT INTO brand (brand_id, brand_name) VALUES (@id, @name)";
            cmd.Parameters.AddWithValue("@id", int.Parse(parts[0]));
            cmd.Parameters.AddWithValue("@name", parts[1]);
            cmd.ExecuteNonQuery();
        }
    }

    private void ImportCarsFromCsv(string path)
    {
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();
        string[] lines = File.ReadAllLines(path);
        for (int i = 1; i < lines.Length; i++)
        {
            string[] parts = lines[i].Split(';');
            if (parts.Length < 4) continue;
            var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                INSERT INTO car (car_id, brand_id, car_name, car_horsepower)
                VALUES (@id, @brandId, @name, @horsepower)";
            cmd.Parameters.AddWithValue("@id", int.Parse(parts[0]));
            cmd.Parameters.AddWithValue("@brandId", int.Parse(parts[1]));
            cmd.Parameters.AddWithValue("@name", parts[2]);
            cmd.Parameters.AddWithValue("@horsepower", int.Parse(parts[3]));
            cmd.ExecuteNonQuery();
        }
    }

    public List<Brand> GetAllBrands()
    {
        var result = new List<Brand>();
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();
        var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT brand_id, brand_name FROM brand ORDER BY brand_id";
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            result.Add(new Brand(reader.GetInt32(0), reader.GetString(1)));
        }
        return result;
    }

    public List<Car> GetAllCars()
    {
        var result = new List<Car>();
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();
        var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT car_id, brand_id, car_name, car_horsepower FROM car ORDER BY car_id";
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            result.Add(new Car(reader.GetInt32(0), reader.GetInt32(1), reader.GetString(2), reader.GetInt32(3)));
        }
        return result;
    }

    public Car GetCarById(int id)
    {
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();
        var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT car_id, brand_id, car_name, car_horsepower FROM car WHERE car_id = @id";
        cmd.Parameters.AddWithValue("@id", id);
        using var reader = cmd.ExecuteReader();
        if (reader.Read())
        {
            return new Car(reader.GetInt32(0), reader.GetInt32(1), reader.GetString(2), reader.GetInt32(3));
        }
        return null;
    }

    public void AddCar(Car car)
    {
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();
        var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            INSERT INTO car (brand_id, car_name, car_horsepower)
            VALUES (@brandId, @name, @horsepower)";
        cmd.Parameters.AddWithValue("@brandId", car.BrandId);
        cmd.Parameters.AddWithValue("@name", car.Name);
        cmd.Parameters.AddWithValue("@horsepower", car.Horsepower);
        cmd.ExecuteNonQuery();
    }

    public void UpdateCar(Car car)
    {
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();
        var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            UPDATE car
            SET brand_id = @brandId, car_name = @name, car_horsepower = @horsepower
            WHERE car_id = @id";
        cmd.Parameters.AddWithValue("@id", car.Id);
        cmd.Parameters.AddWithValue("@brandId", car.BrandId);
        cmd.Parameters.AddWithValue("@name", car.Name);
        cmd.Parameters.AddWithValue("@horsepower", car.Horsepower);
        cmd.ExecuteNonQuery();
    }

    public void DeleteCar(int id)
    {
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();
        var cmd = conn.CreateCommand();
        cmd.CommandText = "DELETE FROM car WHERE car_id = @id";
        cmd.Parameters.AddWithValue("@id", id);
        cmd.ExecuteNonQuery();
    }

    public (string[] columns, List<string[]> rows) ExecuteQuery(string sql)
    {
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();
        var cmd = conn.CreateCommand();
        cmd.CommandText = sql;
        using var reader = cmd.ExecuteReader();

        string[] columns = new string[reader.FieldCount];
        for (int i = 0; i < reader.FieldCount; i++)
            columns[i] = reader.GetName(i);

        var rows = new List<string[]>();
        while (reader.Read())
        {
            string[] row = new string[reader.FieldCount];
            for (int i = 0; i < reader.FieldCount; i++)
                row[i] = reader.GetValue(i)?.ToString() ?? "";
            rows.Add(row);
        }
        return (columns, rows);
    }

    public List<Car> GetCarsByBrand(int brandId)
    {
        var result = new List<Car>();
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();
        var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            SELECT car_id, brand_id, car_name, car_horsepower 
            FROM car WHERE brand_id = @brandId ORDER BY car_name";
        cmd.Parameters.AddWithValue("@brandId", brandId);
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            result.Add(new Car(reader.GetInt32(0), reader.GetInt32(1), reader.GetString(2), reader.GetInt32(3)));
        }
        return result;
    }
}