using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dominio
{
    public class FiltroMovimientos
    {
        public DateTime? Desde { get; set; }
        public DateTime? Hasta { get; set; }
        public int? IdProducto { get; set; }
        public int? IdUsuario { get; set; }
        public int? IdMotivo { get; set; }
    }
}
