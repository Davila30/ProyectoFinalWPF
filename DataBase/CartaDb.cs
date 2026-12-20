using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;

namespace ProyectoFinalUD2
{
    public class CartaDb
    {
        public static void Insertar(Carta carta)
        {
            Db.Ejecutar("INSERT INTO Cartas (Nombre, SetId, Coste, Rareza, Acabado, Copias, Precio) " +
                        "VALUES (@Nombre, @SetId, @Coste, @Rareza, @Acabado, @Copias, @Precio)",
                new SQLiteParameter("@Nombre", carta.Nombre),
                new SQLiteParameter("@SetId", carta.SetId),
                new SQLiteParameter("@Coste", carta.Coste),
                new SQLiteParameter("@Rareza", carta.Rareza),
                new SQLiteParameter("@Acabado", carta.Acabado),
                new SQLiteParameter("@Copias", carta.Copias),
                new SQLiteParameter("@Precio", carta.Precio));
        }

        public static void Actualizar(Carta carta)
        {
            Db.Ejecutar("UPDATE Cartas SET Nombre = @Nombre, Coste = @Coste, Rareza = @Rareza, " +
                        "Acabado = @Acabado, Copias = @Copias, Precio = @Precio WHERE Id = @Id",
                new SQLiteParameter("@Nombre", carta.Nombre),
                new SQLiteParameter("@Coste", carta.Coste),
                new SQLiteParameter("@Rareza", carta.Rareza),
                new SQLiteParameter("@Acabado", carta.Acabado),
                new SQLiteParameter("@Copias", carta.Copias),
                new SQLiteParameter("@Precio", carta.Precio),
                new SQLiteParameter("@Id", carta.Id));
        }

        public static void Eliminar(int idCarta)
        {
            Db.Ejecutar("DELETE FROM Cartas WHERE Id = @Id", new SQLiteParameter("@Id", idCarta));
        }

        // Cartas de un set, filtradas opcionalmente por rareza (rareza null = todas)
        public static List<Carta> ObtenerPorSet(int setId, string? rareza)
        {
            string sql = "SELECT c.Id, c.Nombre, c.SetId, s.Nombre AS SetNombre, c.Coste, " +
                         "c.Rareza, c.Acabado, c.Copias, c.Precio " +
                         "FROM Cartas c JOIN Sets s ON s.Id = c.SetId " +
                         "WHERE c.SetId = @SetId AND (@Rareza IS NULL OR c.Rareza = @Rareza) " +
                         "ORDER BY c.Nombre";

            DataTable tabla = Db.Consultar(sql,
                new SQLiteParameter("@SetId", setId),
                new SQLiteParameter("@Rareza", (object?)rareza ?? DBNull.Value));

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
                SetId = Convert.ToInt32(fila["SetId"]),
                SetNombre = fila["SetNombre"].ToString() ?? string.Empty,
                Nombre = fila["Nombre"].ToString() ?? string.Empty,
                Coste = Convert.ToInt32(fila["Coste"]),
                Rareza = fila["Rareza"].ToString() ?? string.Empty,
                Acabado = fila["Acabado"].ToString() ?? string.Empty,
                Copias = Convert.ToInt32(fila["Copias"]),
                Precio = Convert.ToDouble(fila["Precio"])
            };
        }
    }
}