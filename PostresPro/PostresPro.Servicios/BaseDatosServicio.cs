using System;
using Microsoft.EntityFrameworkCore;
using PostresPro.Datos;

public class BaseDatosServicio
{
    public void CrearBaseDatos()
    {
        using (var db = new AppDbContext())
        {
            db.Database.EnsureCreated();

            var conexion = db.Database.GetDbConnection();
            conexion.Open();

            using (var comando = conexion.CreateCommand())
            {
                comando.CommandText = "PRAGMA table_info('Clientes');";

                bool existeColumna = false;

                using (var lector = comando.ExecuteReader())
                {
                    while (lector.Read())
                    {
                        if (lector.GetString(1) == "Activo")
                        {
                            existeColumna = true;
                            break;
                        }
                    }
                }

                if (!existeColumna)
                {
                    using (var agregar = conexion.CreateCommand())
                    {
                        agregar.CommandText =
                            "ALTER TABLE Clientes ADD COLUMN Activo INTEGER NOT NULL DEFAULT 1;";

                        agregar.ExecuteNonQuery();
                    }
                }

                comando.CommandText = "PRAGMA table_info('Pedidos');";

                bool existeDescripcion = false;

                using (var lector = comando.ExecuteReader())
                {
                    while (lector.Read())
                    {
                        if (lector.GetString(1) == "Descripcion")
                        {
                            existeDescripcion = true;
                            break;
                        }
                    }
                }

                if (!existeDescripcion)
                {
                    using (var agregar = conexion.CreateCommand())
                    {
                        agregar.CommandText =
                            "ALTER TABLE Pedidos ADD COLUMN Descripcion TEXT NOT NULL DEFAULT '';";

                        agregar.ExecuteNonQuery();
                    }
                }
            }
        }
    }
}