using Dapper;
using ExamenAppsMoviles.Models;
using Microsoft.Data.Sqlite;

namespace ExamenAppsMoviles.Data
{
    public class Variedades
    {
        private SqliteConnection SqliteConnection;

        public Variedades(string nombreBdd)
        {
            string rutaBdd = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                nombreBdd);

            string cadenaConexion = $"Data Source={rutaBdd}";
            SqliteConnection = new SqliteConnection(cadenaConexion);
            SqliteConnection.Open();

            string sql = @"CREATE TABLE IF NOT EXISTS Variedad (
                            Id INTEGER PRIMARY KEY AUTOINCREMENT,
                            Nombre TEXT NOT NULL,
                            Color TEXT NOT NULL,
                            LongitudMinCm INTEGER NOT NULL,
                            LongitudMaxCm INTEGER NOT NULL
                        );";
            SqliteConnection.Execute(sql);

            SembrarIniciales();
        }

        private void SembrarIniciales()
        {
            int count = SqliteConnection.ExecuteScalar<int>("SELECT COUNT(*) FROM Variedad;");
            if (count > 0) return;

            var iniciales = new List<Variedad>
            {
                new() { Nombre = "Freedom", Color = "Rojo", LongitudMinCm = 50, LongitudMaxCm = 90 },
                new() { Nombre = "Explorer", Color = "Rojo Oscuro", LongitudMinCm = 60, LongitudMaxCm = 90 },
                new() { Nombre = "Vendela", Color = "Crema", LongitudMinCm = 40, LongitudMaxCm = 80 },
                new() { Nombre = "Mondial", Color = "Blanco", LongitudMinCm = 50, LongitudMaxCm = 80 },
                new() { Nombre = "Pink Floyd", Color = "Rosado", LongitudMinCm = 50, LongitudMaxCm = 90 },
                new() { Nombre = "Brighton", Color = "Amarillo", LongitudMinCm = 40, LongitudMaxCm = 70 }
            };

            foreach (var v in iniciales)
            {
                Insertar(v);
            }
        }

        public Variedad Insertar(Variedad variedad)
        {
            string sql = @"INSERT INTO Variedad (Nombre, Color, LongitudMinCm, LongitudMaxCm)
                           VALUES (@Nombre, @Color, @LongitudMinCm, @LongitudMaxCm);
                           SELECT last_insert_rowid();";
            variedad.Id = SqliteConnection.ExecuteScalar<int>(sql, variedad);
            return variedad;
        }

        public List<Variedad> Leer()
        {
            string sql = "SELECT * FROM Variedad ORDER BY Nombre;";
            return SqliteConnection.Query<Variedad>(sql).AsList();
        }

        public Variedad? LeerPorId(int id)
        {
            string sql = "SELECT * FROM Variedad WHERE Id = @Id;";
            return SqliteConnection.QueryFirstOrDefault<Variedad>(sql, new { Id = id });
        }

        public List<Variedad> LeerPorNombre(string nombre)
        {
            string sql = "SELECT * FROM Variedad WHERE Nombre LIKE @Nombre ORDER BY Nombre;";
            return SqliteConnection.Query<Variedad>(sql, new { Nombre = $"%{nombre}%" }).AsList();
        }

        public bool Actualizar(Variedad variedad)
        {
            string sql = @"UPDATE Variedad
                           SET Nombre = @Nombre,
                               Color = @Color,
                               LongitudMinCm = @LongitudMinCm,
                               LongitudMaxCm = @LongitudMaxCm
                           WHERE Id = @Id;";
            return SqliteConnection.Execute(sql, variedad) > 0;
        }

        public bool Eliminar(int id)
        {
            string sql = "DELETE FROM Variedad WHERE Id = @Id;";
            return SqliteConnection.Execute(sql, new { Id = id }) > 0;
        }
    }
}
