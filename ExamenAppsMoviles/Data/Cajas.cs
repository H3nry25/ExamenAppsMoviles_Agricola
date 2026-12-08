using Dapper;
using ExamenAppsMoviles.Models;
using Microsoft.Data.Sqlite;

namespace ExamenAppsMoviles.Data
{
    public class Cajas
    {
        private SqliteConnection SqliteConnection;

        public Cajas(string nombreBdd)
        {
            string rutaBdd = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                nombreBdd);

            string cadenaConexion = $"Data Source={rutaBdd}";
            SqliteConnection = new SqliteConnection(cadenaConexion);
            SqliteConnection.Open();

            string sql = @"CREATE TABLE IF NOT EXISTS Caja (
                            Id INTEGER PRIMARY KEY AUTOINCREMENT,
                            Cliente TEXT NOT NULL,
                            TipoCaja TEXT NOT NULL,
                            CodigoEtiqueta TEXT NOT NULL,
                            Estado TEXT NOT NULL,
                            FechaCierre TEXT NULL,
                            MotivoReapertura TEXT NULL
                        );";
            SqliteConnection.Execute(sql);
        }

        public Caja Insertar(Caja caja)
        {
            string sql = @"INSERT INTO Caja (Cliente, TipoCaja, CodigoEtiqueta, Estado, FechaCierre, MotivoReapertura)
                           VALUES (@Cliente, @TipoCaja, @CodigoEtiqueta, @Estado, @FechaCierre, @MotivoReapertura);
                           SELECT last_insert_rowid();";
            caja.Id = SqliteConnection.ExecuteScalar<int>(sql, caja);
            return caja;
        }

        public List<Caja> Leer()
        {
            string sql = "SELECT * FROM Caja ORDER BY Id DESC;";
            return SqliteConnection.Query<Caja>(sql).AsList();
        }

        public Caja? LeerPorId(int id)
        {
            string sql = "SELECT * FROM Caja WHERE Id = @Id;";
            return SqliteConnection.QueryFirstOrDefault<Caja>(sql, new { Id = id });
        }

        public List<Caja> LeerPorTexto(string texto)
        {
            string sql = @"SELECT * FROM Caja
                           WHERE Cliente LIKE @Filtro OR CodigoEtiqueta LIKE @Filtro
                           ORDER BY Id DESC;";
            return SqliteConnection.Query<Caja>(sql, new { Filtro = $"%{texto}%" }).AsList();
        }

        public bool Cerrar(int cajaId)
        {
            string fecha = DateTime.Now.ToString("yyyy-MM-dd HH:mm");
            string sql = "UPDATE Caja SET Estado = 'Cerrada', FechaCierre = @Fecha WHERE Id = @Id;";
            return SqliteConnection.Execute(sql, new { Fecha = fecha, Id = cajaId }) > 0;
        }

        public bool Reabrir(int cajaId, string motivo)
        {
            string sql = "UPDATE Caja SET Estado = 'Armando', FechaCierre = NULL, MotivoReapertura = @Motivo WHERE Id = @Id;";
            return SqliteConnection.Execute(sql, new { Motivo = motivo, Id = cajaId }) > 0;
        }

        public bool Eliminar(int id)
        {
            SqliteConnection.Execute("DELETE FROM Bonche WHERE CajaId = @Id;", new { Id = id });
            return SqliteConnection.Execute("DELETE FROM Caja WHERE Id = @Id;", new { Id = id }) > 0;
        }
    }
}
