using System;
using System.Data;
using System.Data.SQLite;

namespace ProyectoFinalUD2
{
    public class Db
    {
        private const string cadenaConexion = "Data Source=riftbound.db";

        public static SQLiteConnection Abrir()
        {
            SQLiteConnection con = new SQLiteConnection(cadenaConexion);
            con.Open();
            using (SQLiteCommand cmd = new SQLiteCommand("PRAGMA foreign_keys = ON;", con))
            {
                cmd.ExecuteNonQuery();
            }
            return con;
        }

        public static void Inicializar()
        {
            using (SQLiteConnection con = Abrir())
            {
                string tablaSets = @"
                CREATE TABLE IF NOT EXISTS Sets (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Nombre TEXT NOT NULL,
                    Codigo TEXT NOT NULL,
                    FechaLanzamiento TEXT NOT NULL DEFAULT ''
                );";

                string tablaCartas = @"
                CREATE TABLE IF NOT EXISTS Cartas (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Nombre TEXT NOT NULL,
                    SetId INTEGER NOT NULL REFERENCES Sets(Id) ON DELETE CASCADE,
                    Coste INTEGER NOT NULL,
                    Rareza TEXT NOT NULL,
                    Acabado TEXT NOT NULL,
                    Copias INTEGER NOT NULL,
                    Precio REAL NOT NULL DEFAULT 0
                );";

                new SQLiteCommand(tablaSets, con).ExecuteNonQuery();
                new SQLiteCommand(tablaCartas, con).ExecuteNonQuery();
            }
        }

        public static int Ejecutar(string sql, params SQLiteParameter[] ps)
        {
            using (var con = Abrir())
            using (var cmd = new SQLiteCommand(sql, con))
            {
                cmd.Parameters.AddRange(ps);
                return cmd.ExecuteNonQuery();
            }
        }

        public static DataTable Consultar(string sql, params SQLiteParameter[] ps)
        {
            using (var con = Abrir())
            using (var cmd = new SQLiteCommand(sql, con))
            {
                cmd.Parameters.AddRange(ps);
                var da = new SQLiteDataAdapter(cmd);
                DataTable tabla = new DataTable();
                da.Fill(tabla);
                return tabla;
            }
        }
    }
}