using System;
using Dominio;
using Negocio;

namespace TPCuatrimestralEquipoV
{
    public partial class HistorialProducto : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            lblError.Visible = false;
            if (IsPostBack) return;

            int id;
            if (!int.TryParse(Request.QueryString["id"], out id) || id <= 0)
            {
                Response.Redirect("~/Productos", false);
                return;
            }

            try
            {
                Producto p = new ProductoNegocio().buscarPorId(id);
                if (p == null)
                {
                    Response.Redirect("~/Productos", false);
                    return;
                }

                lblProducto.Text = p.Codigo + " - " + p.Nombre;
                lblStock.Text = p.StockActual.ToString();

                gvHistorial.DataSource = new MovimientoStockNegocio().listarPorProducto(id);
                gvHistorial.DataBind();
            }
            catch (Exception ex)
            {
                lblError.Text = ex.Message;
                lblError.Visible = true;
            }
        }
    }
}