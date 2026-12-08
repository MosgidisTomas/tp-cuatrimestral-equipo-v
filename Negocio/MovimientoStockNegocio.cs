using Dominio;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace Negocio
{
    public class MovimientoStockNegocio
    {
        public int registrar(AccesoDatos datos, MovimientoStock mov)
        {
            validar(datos, mov);

            int delta = mov.EsIngreso ? mov.Cantidad : -mov.Cantidad;

            datos.setearConsulta(@"UPDATE Productos
                                   SET StockActual = StockActual + @delta
                                   OUTPUT deleted.StockActual AS Anterior, inserted.StockActual AS Resultante
                                   WHERE Id = @idProducto AND StockActual + @delta >= 0");
            datos.setearParametro("@delta", delta);
            datos.setearParametro("@idProducto", mov.Producto.Id);
            datos.ejecutarLectura();

            if (!datos.Lector.Read())
            {
                datos.cerrarLector();
                throw new InvalidOperationException(
                    "No se pudo registrar el movimiento: el producto no existe o el stock resultante sería negativo.");
            }
            mov.StockAnterior = (int)datos.Lector["Anterior"];
            mov.StockResultante = (int)datos.Lector["Resultante"];
            datos.cerrarLector();

            datos.setearConsulta(@"INSERT INTO MovimientosStock
                                (IdProducto, Fecha, Tipo, Cantidad, IdCompra, IdVenta, IdUsuario,
                                 StockAnterior, StockResultante, IdMotivoAjuste, Observacion, IdMovimientoOriginal)
                                OUTPUT INSERTED.Id
                                VALUES
                                (@idProducto, @fecha, @tipo, @cantidad, @idCompra, @idVenta, @idUsuario,
                                 @anterior, @resultante, @idMotivo, @observacion, @idOriginal)");
            datos.setearParametro("@idProducto", mov.Producto.Id);
            datos.setearParametro("@fecha", mov.Fecha == default(DateTime) ? DateTime.Now : mov.Fecha);
            datos.setearParametro("@tipo", (int)mov.Tipo);
            datos.setearParametro("@cantidad", mov.Cantidad);
            datos.setearParametro("@idCompra", mov.IdCompra);
            datos.setearParametro("@idVenta", mov.IdVenta);
            datos.setearParametro("@idUsuario", mov.IdUsuario);
            datos.setearParametro("@anterior", mov.StockAnterior);
            datos.setearParametro("@resultante", mov.StockResultante);
            datos.setearParametro("@idMotivo", mov.Motivo != null ? (int?)mov.Motivo.Id : null);
            datos.setearParametro("@observacion", string.IsNullOrWhiteSpace(mov.Observacion) ? null : mov.Observacion.Trim());
            datos.setearParametro("@idOriginal", mov.IdMovimientoOriginal);

            mov.Id = Convert.ToInt32(datos.ejecutarAccionEscalar());
            return mov.Id;
        }
        public int ajustar(Usuario usuario, int idProducto, TipoMovimiento tipo,
                           int cantidad, int idMotivo, string observacion)
        {
            if (usuario == null || !usuario.EsAdministrador)
                throw new UnauthorizedAccessException("Solo el Administrador puede realizar ajustes de stock.");
            if (tipo != TipoMovimiento.AjusteIngreso && tipo != TipoMovimiento.AjusteEgreso)
                throw new ArgumentException("El tipo de ajuste no es válido.");

            AccesoDatos datos = new AccesoDatos();
            try
            {
                datos.iniciarTransaccion();

                datos.setearConsulta("SELECT Activo FROM Productos WHERE Id = @id");
                datos.setearParametro("@id", idProducto);
                object activo = datos.ejecutarAccionEscalar();
                if (activo == null)
                    throw new ArgumentException("El producto no existe.");
                if (!(bool)activo)
                    throw new InvalidOperationException("El producto está dado de baja: reactivalo para ajustar su stock.");

                MovimientoStock mov = new MovimientoStock();
                mov.Producto = new Producto { Id = idProducto };
                mov.Tipo = tipo;
                mov.Cantidad = cantidad;
                mov.IdUsuario = usuario.Id;
                mov.Motivo = new MotivoAjuste { Id = idMotivo };
                mov.Observacion = observacion;

                int id;
                try
                {
                    id = registrar(datos, mov);
                }
                catch (InvalidOperationException)
                {
                    throw new InvalidOperationException("No se puede registrar el egreso: el stock resultante quedaría negativo.");
                }

                datos.confirmarTransaccion();
                return id;
            }
            catch (Exception)
            {
                datos.cancelarTransaccion();
                throw;
            }
            finally
            {
                datos.cerrarConexion();
            }
        }
        public int revertirAjuste(Usuario usuario, int idOriginal, string comentario = null)
        {
            if (usuario == null || !usuario.EsAdministrador)
                throw new UnauthorizedAccessException("Solo el Administrador puede realizar ajustes de stock.");

            AccesoDatos datos = new AccesoDatos();
            try
            {
                datos.iniciarTransaccion();

                datos.setearConsulta(@"SELECT M.IdProducto, M.Tipo, M.Cantidad, M.IdMotivoAjuste,
                                              M.IdMovimientoOriginal, P.Activo
                                       FROM MovimientosStock M
                                       INNER JOIN Productos P ON P.Id = M.IdProducto
                                       WHERE M.Id = @id");
                datos.setearParametro("@id", idOriginal);
                datos.ejecutarLectura();
                if (!datos.Lector.Read())
                {
                    datos.cerrarLector();
                    throw new ArgumentException("El movimiento no existe.");
                }

                int idProducto = (int)datos.Lector["IdProducto"];
                TipoMovimiento tipo = (TipoMovimiento)(int)datos.Lector["Tipo"];
                int cantidad = (int)datos.Lector["Cantidad"];
                bool esInverso = !(datos.Lector["IdMovimientoOriginal"] is DBNull);
                bool productoActivo = (bool)datos.Lector["Activo"];
                int idMotivo = datos.Lector["IdMotivoAjuste"] is DBNull ? 0 : (int)datos.Lector["IdMotivoAjuste"];
                datos.cerrarLector();

                if (tipo != TipoMovimiento.AjusteIngreso && tipo != TipoMovimiento.AjusteEgreso)
                    throw new InvalidOperationException("Solo se pueden revertir ajustes, no compras ni ventas.");
                if (esInverso)
                    throw new InvalidOperationException("Un ajuste inverso no se revierte: si fue un error, registrá un ajuste nuevo.");
                if (!productoActivo)
                    throw new InvalidOperationException("El producto está dado de baja: reactivalo para ajustar su stock.");

                datos.setearConsulta("SELECT COUNT(*) FROM MovimientosStock WHERE IdMovimientoOriginal = @id");
                datos.setearParametro("@id", idOriginal);
                if (Convert.ToInt32(datos.ejecutarAccionEscalar()) > 0)
                    throw new InvalidOperationException("Este ajuste ya fue revertido.");

                MovimientoStock inverso = new MovimientoStock();
                inverso.Producto = new Producto { Id = idProducto };
                inverso.Tipo = tipo == TipoMovimiento.AjusteIngreso ? TipoMovimiento.AjusteEgreso : TipoMovimiento.AjusteIngreso;
                inverso.Cantidad = cantidad;
                inverso.IdUsuario = usuario.Id;
                inverso.Motivo = new MotivoAjuste { Id = idMotivo };
                inverso.IdMovimientoOriginal = idOriginal;
                inverso.Observacion = "Corrección del ajuste #" + idOriginal
                    + (string.IsNullOrWhiteSpace(comentario) ? "" : ": " + comentario.Trim());

                int id;
                try
                {
                    id = registrar(datos, inverso);
                }
                catch (InvalidOperationException)
                {
                    throw new InvalidOperationException(
                        "No se puede revertir: el stock actual no alcanza para deshacer ese ingreso.");
                }

                datos.confirmarTransaccion();
                return id;
            }
            catch (SqlException ex)
            {
                datos.cancelarTransaccion();
            
                if (ex.Number == 2627 || ex.Number == 2601)
                    throw new InvalidOperationException("Este ajuste ya fue revertido.");
                throw;
            }
            catch (Exception)
            {
                datos.cancelarTransaccion();
                throw;
            }
            finally
            {
                datos.cerrarConexion();
            }
        }
        private const string ConsultaMovimientos = @"
            SELECT M.Id, M.Fecha, M.Tipo, M.Cantidad, M.StockAnterior, M.StockResultante,
                   M.Observacion, M.IdMovimientoOriginal, M.IdCompra, M.IdVenta,
                   P.Id AS IdProducto, P.Codigo, P.Nombre AS NombreProducto,
                   U.Id AS IdUsuario, U.Nombre, U.Apellido,
                   MA.Id AS IdMotivo, MA.Descripcion AS Motivo,
                   C.NumeroFactura AS FacturaCompra,
                   V.NumeroFactura AS FacturaVenta,
                   CASE WHEN EXISTS (SELECT 1 FROM MovimientosStock R WHERE R.IdMovimientoOriginal = M.Id)
                        THEN 1 ELSE 0 END AS Revertido
            FROM MovimientosStock M
            INNER JOIN Productos P ON P.Id = M.IdProducto
            INNER JOIN Usuarios U ON U.Id = M.IdUsuario
            LEFT JOIN MotivosAjuste MA ON MA.Id = M.IdMotivoAjuste
            LEFT JOIN Compras C ON C.Id = M.IdCompra
            LEFT JOIN Ventas V ON V.Id = M.IdVenta";

        private MovimientoStock mapearMovimiento(SqlDataReader r)
        {
            MovimientoStock m = new MovimientoStock();
            m.Id = (int)r["Id"];
            m.Fecha = (DateTime)r["Fecha"];
            m.Tipo = (TipoMovimiento)(int)r["Tipo"];
            m.Cantidad = (int)r["Cantidad"];
            m.StockAnterior = (int)r["StockAnterior"];
            m.StockResultante = (int)r["StockResultante"];
            m.Revertido = Convert.ToInt32(r["Revertido"]) == 1;

            if (!(r["Observacion"] is DBNull)) m.Observacion = (string)r["Observacion"];
            if (!(r["IdMovimientoOriginal"] is DBNull)) m.IdMovimientoOriginal = (int)r["IdMovimientoOriginal"];
            if (!(r["IdCompra"] is DBNull)) m.IdCompra = (int)r["IdCompra"];
            if (!(r["IdVenta"] is DBNull)) m.IdVenta = (int)r["IdVenta"];

            m.Producto = new Producto
            {
                Id = (int)r["IdProducto"],
                Codigo = (string)r["Codigo"],
                Nombre = (string)r["NombreProducto"]
            };
            m.IdUsuario = (int)r["IdUsuario"];
            m.NombreUsuario = (string)r["Nombre"] + " " + (string)r["Apellido"];

            if (!(r["IdMotivo"] is DBNull))
                m.Motivo = new MotivoAjuste { Id = (int)r["IdMotivo"], Descripcion = (string)r["Motivo"] };

            if (m.IdCompra.HasValue) m.Origen = "Compra " + Convert.ToString(r["FacturaCompra"]);
            else if (m.IdVenta.HasValue) m.Origen = "Venta #" + Convert.ToString(r["FacturaVenta"]);
            else m.Origen = m.Motivo != null ? m.Motivo.Descripcion : "";

            return m;
        }

        public List<MovimientoStock> listarAjustes(FiltroMovimientos f)
        {
            List<MovimientoStock> lista = new List<MovimientoStock>();
            AccesoDatos datos = new AccesoDatos();
            try
            {
                string sql = ConsultaMovimientos + " WHERE M.Tipo IN (3, 4)";
                if (f.Desde.HasValue) sql += " AND M.Fecha >= @desde";
                if (f.Hasta.HasValue) sql += " AND M.Fecha < @hasta";
                if (f.IdProducto.HasValue) sql += " AND M.IdProducto = @idProducto";
                if (f.IdUsuario.HasValue) sql += " AND M.IdUsuario = @idUsuario";
                if (f.IdMotivo.HasValue) sql += " AND M.IdMotivoAjuste = @idMotivo";
                sql += " ORDER BY M.Id DESC";

                datos.setearConsulta(sql); 
                if (f.Desde.HasValue) datos.setearParametro("@desde", f.Desde.Value.Date);
                if (f.Hasta.HasValue) datos.setearParametro("@hasta", f.Hasta.Value.Date.AddDays(1));
                if (f.IdProducto.HasValue) datos.setearParametro("@idProducto", f.IdProducto.Value);
                if (f.IdUsuario.HasValue) datos.setearParametro("@idUsuario", f.IdUsuario.Value);
                if (f.IdMotivo.HasValue) datos.setearParametro("@idMotivo", f.IdMotivo.Value);
                datos.ejecutarLectura();

                while (datos.Lector.Read())
                    lista.Add(mapearMovimiento(datos.Lector));
                return lista;
            }
            finally
            {
                datos.cerrarConexion();
            }
        }
        public List<MovimientoStock> listarPorProducto(int idProducto)
        {
            List<MovimientoStock> lista = new List<MovimientoStock>();
            AccesoDatos datos = new AccesoDatos();
            try
            {
                datos.setearConsulta(ConsultaMovimientos + " WHERE M.IdProducto = @idProducto ORDER BY M.Id");
                datos.setearParametro("@idProducto", idProducto);
                datos.ejecutarLectura();

                while (datos.Lector.Read())
                    lista.Add(mapearMovimiento(datos.Lector));
                return lista;
            }
            finally
            {
                datos.cerrarConexion();
            }
        }
        private void validar(AccesoDatos datos, MovimientoStock mov)
        {
            if (mov == null || mov.Producto == null)
                throw new ArgumentException("Falta el producto del movimiento.");
            if (mov.Cantidad <= 0)
                throw new ArgumentException("La cantidad debe ser mayor a 0.");
            if (mov.IdUsuario <= 0)
                throw new ArgumentException("Falta el usuario que genera el movimiento.");

            if (mov.EsAjuste)
            {
                if (mov.Motivo == null || mov.Motivo.Id <= 0)
                    throw new ArgumentException("El motivo es obligatorio en un ajuste.");

                datos.setearConsulta("SELECT Descripcion FROM MotivosAjuste WHERE Id = @id AND Activo = 1");
                datos.setearParametro("@id", mov.Motivo.Id);
                object desc = datos.ejecutarAccionEscalar();
                if (desc == null)
                    throw new ArgumentException("El motivo elegido no existe o está inactivo.");
                if (string.Equals((string)desc, "Otro", StringComparison.OrdinalIgnoreCase)
                    && string.IsNullOrWhiteSpace(mov.Observacion))
                    throw new ArgumentException("La observación es obligatoria cuando el motivo es \"Otro\".");
            }
            else
            {
                mov.Motivo = null;
                mov.Observacion = null;
                mov.IdMovimientoOriginal = null;
            }
        }
    }
}
