using System;
using System.Collections.Generic;
using Dominio;

namespace Negocio
{
    public class MotivoAjusteNegocio
    {
        public List<MotivoAjuste> listar(bool soloActivos = true)
        {
            List<MotivoAjuste> lista = new List<MotivoAjuste>();
            AccesoDatos datos = new AccesoDatos();
            try
            {
                datos.setearConsulta("SELECT Id, Descripcion, Activo FROM MotivosAjuste"
                    + (soloActivos ? " WHERE Activo = 1" : "") + " ORDER BY Id");
                datos.ejecutarLectura();
                while (datos.Lector.Read())
                {
                    MotivoAjuste m = new MotivoAjuste();
                    m.Id = (int)datos.Lector["Id"];
                    m.Descripcion = (string)datos.Lector["Descripcion"];
                    m.Activo = (bool)datos.Lector["Activo"];
                    lista.Add(m);
                }
                return lista;
            }
            finally { datos.cerrarConexion(); }
        }

        public void agregar(string descripcion)
        {
            ejecutar("INSERT INTO MotivosAjuste (Descripcion) VALUES (@d)", 0, descripcion, true);
        }

        public void modificar(int id, string descripcion)
        {
            ejecutar("UPDATE MotivosAjuste SET Descripcion = @d WHERE Id = @id AND Descripcion <> 'Otro'", id, descripcion, true);
        }

        public void cambiarEstado(int id, bool activo)
        {
            ejecutar("UPDATE MotivosAjuste SET Activo = @a WHERE Id = @id AND Descripcion <> 'Otro'", id, null, activo);
        }

        private void ejecutar(string sql, int id, string descripcion, bool activo)
        {
            AccesoDatos datos = new AccesoDatos();
            try
            {
                datos.setearConsulta(sql);
                datos.setearParametro("@id", id);
                datos.setearParametro("@d", descripcion);
                datos.setearParametro("@a", activo);
                datos.ejecutarAccion();
            }
            finally { datos.cerrarConexion(); }
        }
    }
}

