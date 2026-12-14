using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;

namespace ProyectoFinalUD2
{
    public class Carta
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string SetCodigo { get; set; }
        public int Coste { get; set; }
        public string Rareza { get; set; }
        public string Acabado { get; set; }
        public int Copias { get; set; }
    }

    public class CartaDb
    {
        public static void Insertar(Carta carta)
        {
            string sql = "INSERT INTO Cartas (Nombre, SetCodigo, Coste, Rareza, Acabado, Copias) " +
                         "VALUES (@nombre, @setCodigo, @coste, @rareza, @acabado, @copias)";
            Db.Ejecutar(sql,
                new SQLiteParameter("@nombre", carta.Nombre),
                new SQLiteParameter("@setCodigo", carta.SetCodigo),
                new SQLiteParameter("@coste", carta.Coste),
                new SQLiteParameter("@rareza", carta.Rareza),
                new SQLiteParameter("@acabado", carta.Acabado),
                new SQLiteParameter("@copias", carta.Copias));
        }

        public static void Actualizar(Carta carta)
        {
            string sql = "UPDATE Cartas SET Nombre = @Nombre, SetCodigo = @SetCodigo, Coste = @Coste, " +
                         "Rareza = @Rareza, Acabado = @Acabado, Copias = @Copias WHERE Id = @Id";
            Db.Ejecutar(sql,
                new SQLiteParameter("@Nombre", carta.Nombre),
                new SQLiteParameter("@SetCodigo", carta.SetCodigo),
                new SQLiteParameter("@Coste", carta.Coste),
                new SQLiteParameter("@Rareza", carta.Rareza),
                new SQLiteParameter("@Acabado", carta.Acabado),
                new SQLiteParameter("@Copias", carta.Copias),
                new SQLiteParameter("@Id", carta.Id));
        }

        public static void Eliminar(int idCarta)
        {
            string sql = "DELETE FROM Cartas WHERE Id = @Id";
            Db.Ejecutar(sql, new SQLiteParameter("@Id", idCarta));
        }

        public static List<Carta> ObtenerTodos()
        {
            DataTable tabla = Db.Consultar("SELECT * FROM Cartas ORDER BY Nombre");
            List<Carta> lista = new List<Carta>();
            foreach (DataRow fila in tabla.Rows)
                lista.Add(DesdeFila(fila));
            return lista;
        }

        private static Carta DesdeFila(DataRow fila)
        {
            return new Carta
            {
                Id = Convert.ToInt32(fila["Id"]),
                Nombre = fila["Nombre"].ToString(),
                SetCodigo = fila["SetCodigo"].ToString(),
                Coste = Convert.ToInt32(fila["Coste"]),
                Rareza = fila["Rareza"].ToString(),
                Acabado = fila["Acabado"].ToString(),
                Copias = Convert.ToInt32(fila["Copias"])
            };
        }
    }
}