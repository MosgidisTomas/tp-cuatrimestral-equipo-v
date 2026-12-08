using System;
using System.Web.UI.WebControls;
using Dominio;
using Negocio;

namespace TPCuatrimestralEquipoV
{
    public partial class AjusteStock : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            lblError.Visible = false;

            if (IsPostBack) return;

            try
            {
                cargarProductos();
                cargarMotivos();
                preseleccionarProducto();
            }
            catch (Exception ex)
            {
                mostrarError(ex.Message);
            }
        }

        private void cargarProductos()
        {
            foreach (Producto p in new ProductoNegocio().listar(true))
            {
                ddlProducto.Items.Add(new ListItem(
                    p.Codigo + " - " + p.Nombre + " (stock: " + p.StockActual + ")",
                    p.Id.ToString()));
            }
        }

        private void cargarMotivos()
        {
            ddlMotivo.DataSource = new MotivoAjusteNegocio().listar(true);
            ddlMotivo.DataValueField = "Id";
            ddlMotivo.DataTextField = "Descripcion";
            ddlMotivo.DataBind();
        }
        private void preseleccionarProducto()
        {
            int idProducto;
            if (!int.TryParse(Request.QueryString["id"], out idProducto))
                return;

            ListItem item = ddlProducto.Items.FindByValue(idProducto.ToString());
            if (item != null)
                ddlProducto.SelectedValue = item.Value;
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                Usuario usuario = Session["usuario"] as Usuario;

                int cantidad;
                if (!int.TryParse(txtCantidad.Text, out cantidad) || cantidad <= 0)
                {
                    mostrarError("La cantidad debe ser un número entero mayor a 0.");
                    return;
                }

                if (ddlProducto.Items.Count == 0 || ddlMotivo.Items.Count == 0)
                {
                    mostrarError("Falta elegir un producto y un motivo.");
                    return;
                }

                new MovimientoStockNegocio().ajustar(
                    usuario,
                    int.Parse(ddlProducto.SelectedValue),
                    (TipoMovimiento)int.Parse(ddlTipo.SelectedValue),
                    cantidad,
                    int.Parse(ddlMotivo.SelectedValue),
                    txtObservacion.Text);

                Response.Redirect("~/Productos", false);
                Context.ApplicationInstance.CompleteRequest();
            }
            catch (Exception ex)
            {
                mostrarError(ex.Message);
            }
        }

        private void mostrarError(string mensaje)
        {
            lblError.Text = mensaje;
            lblError.Visible = true;
        }
    }
}