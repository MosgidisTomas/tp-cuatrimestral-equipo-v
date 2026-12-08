using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dominio
{
    public class MovimientoStock
    {
        public int Id { get; set; }
        public Producto Producto { get; set; }
        public DateTime Fecha { get; set; } = DateTime.Now;
        public TipoMovimiento Tipo { get; set; }
        public int Cantidad { get; set; }
        public int? IdCompra { get; set; }
        public int? IdVenta { get; set; }
        public int IdUsuario { get; set; }
        public string NombreUsuario { get; set; }
        public int StockAnterior { get; set; }
        public int StockResultante { get; set; }
        public MotivoAjuste Motivo { get; set; }
        public string Observacion { get; set; }
        public int? IdMovimientoOriginal { get; set; }

        public bool EsAjuste
        {
            get { return Tipo == TipoMovimiento.AjusteIngreso || Tipo == TipoMovimiento.AjusteEgreso; }
        }

        public bool EsIngreso
        {
            get { return Tipo == TipoMovimiento.Compra || Tipo == TipoMovimiento.AjusteIngreso; }
        }
        public bool Revertido { get; set; }      
        public string Origen { get; set; }       

        public int Delta
        {
            get { return EsIngreso ? Cantidad : -Cantidad; }
        }

        public string TipoTexto
        {
            get
            {
                switch (Tipo)
                {
                    case TipoMovimiento.Compra: return "Compra";
                    case TipoMovimiento.Venta: return "Venta";
                    case TipoMovimiento.AjusteIngreso: return "Ajuste (ingreso)";
                    default: return "Ajuste (egreso)";
                }
            }
        }

        public bool PuedeRevertirse
        {
            get { return EsAjuste && !Revertido && !IdMovimientoOriginal.HasValue; }
        }

        public string Referencia
        {
            get
            {
                if (IdMovimientoOriginal.HasValue) return "Inverso del #" + IdMovimientoOriginal.Value;
                if (Revertido) return "Revertido";
                return "";
            }
        }
    }
}
