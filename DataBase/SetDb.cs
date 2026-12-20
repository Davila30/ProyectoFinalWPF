using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;

namespace ProyectoFinalUD2
{
    public class SetDb
    {
        public static void Insertar(Set set)
        {
            Db.Ejecutar("INSERT INTO Sets (Nombre, Codigo) VALUES (@Nombre, @Codigo)",
                new SQLiteParameter("@Nombre", set.Nombre),
                new SQLiteParameter("@Codigo", set.Codigo));
        }

        public static void Actualizar(Set set)
        {
            Db.Ejecutar("UPDATE Sets SET Nombre = @Nombre, Codigo = @Codigo WHERE Id = @Id",
                new SQLiteParameter("@Nombre", set.Nombre),
                new SQLiteParameter("@Codigo", set.Codigo),
                new SQLiteParameter("@Id", set.Id));
        }

        // Al borrar un set, sus cartas se eliminan por ON DELETE CASCADE.
        public static void Eliminar(int id)
        {
            Db.Ejecutar("DELETE FROM Sets WHERE Id = @Id", new SQLiteParameter("@Id", id));
        }

        public static List<Set> ObtenerTodos()
        {
            DataTable tabla = Db.Consultar("SELECT * FROM Sets ORDER BY Nombre");
            List<Set> lista = new List<Set>();
            foreach (DataRow fila in tabla.Rows)
            {
                lista.Add(new Set
                {
                    Id = System.Convert.ToInt32(fila["Id"]),
                    Nombre = fila["Nombre"].ToString() ?? string.Empty,
                    Codigo = fila["Codigo"].ToString() ?? string.Empty,
                });
            }
            return lista;
        }
    }
}