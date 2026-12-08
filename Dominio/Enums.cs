using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dominio
{
    public enum TipoPerfil
    {
        Administrador = 1,
        Vendedor = 2
    }

    public enum TipoMovimiento
    {
        Compra = 1,
        Venta = 2,
        AjusteIngreso = 3,
        AjusteEgreso = 4
    }
}
