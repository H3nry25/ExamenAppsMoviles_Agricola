using Dapper;
using ExamenAppsMoviles.Models;
using Microsoft.Data.Sqlite;

namespace ExamenAppsMoviles.Data
{
    public class Bonches
    {
        private SqliteConnection SqliteConnection;

        public Bonches(string nombreBdd)
        {
            new Variedades(nombreBdd);

            string rutaBdd = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                nombreBdd);

            string cadenaConexion = $"Data Source={rutaBdd}";
            SqliteConnection = new SqliteConnection(cadenaConexion);
            SqliteConnection.Open();

            string sql = @"CREATE TABLE IF NOT EXISTS Bonche (
                            Id INTEGER PRIMARY KEY AUTOINCREMENT,
                            CajaId INTEGER NOT NULL,
                            VariedadId INTEGER NOT NULL,
                            Bloque TEXT NOT NULL,
                            Cosechador TEXT NOT NULL,
                            Tallos INTEGER NOT NULL,
                            LongitudCm INTEGER NOT NULL,
                            Rechazado INTEGER NOT NULL DEFAULT 0,
                            CausaRechazo TEXT NULL,
                            FOREIGN KEY (CajaId) REFERENCES Caja(Id),
                            FOREIGN KEY (VariedadId) REFERENCES Variedad(Id)
                        );";
            SqliteConnection.Execute(sql);
        }

        public Bonche Insertar(Bonche bonche)
        {
            string sql = @"INSERT INTO Bonche (CajaId, VariedadId, Bloque, Cosechador, Tallos, LongitudCm, Rechazado, CausaRechazo)
                           VALUES (@CajaId, @VariedadId, @Bloque, @Cosechador, @Tallos, @LongitudCm, @Rechazado, @CausaRechazo);
                           SELECT last_insert_rowid();";
            bonche.Id = SqliteConnection.ExecuteScalar<int>(sql, bonche);
            return bonche;
        }

        public List<Bonche> LeerPorCaja(int cajaId)
        {
            string sql = @"SELECT b.*, v.Nombre AS VariedadNombre
                           FROM Bonche b
                           INNER JOIN Variedad v ON b.VariedadId = v.Id
                           WHERE b.CajaId = @CajaId
                           ORDER BY b.Id DESC;";
            return SqliteConnection.Query<Bonche>(sql, new { CajaId = cajaId }).AsList();
        }

        public Bonche? LeerPorId(int id)
        {
            string sql = @"SELECT b.*, v.Nombre AS VariedadNombre
                           FROM Bonche b
                           INNER JOIN Variedad v ON b.VariedadId = v.Id
                           WHERE b.Id = @Id;";
            return SqliteConnection.QueryFirstOrDefault<Bonche>(sql, new { Id = id });
        }

        public int ContarValidosEnCaja(int cajaId, int? excluirBoncheId = null)
        {
            string sql = "SELECT COUNT(*) FROM Bonche WHERE CajaId = @CajaId AND Rechazado = 0";
            if (excluirBoncheId.HasValue)
            {
                sql += " AND Id != @ExcluirId";
            }
            return SqliteConnection.ExecuteScalar<int>(sql, new { CajaId = cajaId, ExcluirId = excluirBoncheId });
        }

        public bool Actualizar(Bonche bonche)
        {
            string sql = @"UPDATE Bonche
                           SET VariedadId = @VariedadId,
                               Bloque = @Bloque,
                               Cosechador = @Cosechador,
                               Tallos = @Tallos,
                               LongitudCm = @LongitudCm,
                               Rechazado = @Rechazado,
                               CausaRechazo = @CausaRechazo
                           WHERE Id = @Id;";
            return SqliteConnection.Execute(sql, bonche) > 0;
        }

        public bool Eliminar(int id)
        {
            return SqliteConnection.Execute("DELETE FROM Bonche WHERE Id = @Id;", new { Id = id }) > 0;
        }

        public List<Bonche> LeerRechazados()
        {
            string sql = @"SELECT b.*, v.Nombre AS VariedadNombre, c.Cliente, c.CodigoEtiqueta
                           FROM Bonche b
                           INNER JOIN Variedad v ON b.VariedadId = v.Id
                           INNER JOIN Caja c ON b.CajaId = c.Id
                           WHERE b.Rechazado = 1
                           ORDER BY b.Id DESC;";
            return SqliteConnection.Query<Bonche>(sql).AsList();
        }
    }
}
