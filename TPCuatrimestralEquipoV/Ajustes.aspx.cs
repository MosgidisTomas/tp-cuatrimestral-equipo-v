using System;
using System.Web.UI.WebControls;
using Dominio;
using Negocio;

namespace TPCuatrimestralEquipoV
{
    public partial class Ajustes : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            lblError.Visible = false;
            if (IsPostBack) return;

            try
            {
                foreach (Producto p in new ProductoNegocio().listar(false))
                    ddlProducto.Items.Add(new ListItem(p.Codigo + " - " + p.Nombre, p.Id.ToString()));

                foreach (Usuario u in new UsuarioNegocio().listar())
                    ddlUsuario.Items.Add(new ListItem(u.NombreCompleto, u.Id.ToString()));

                foreach (MotivoAjuste m in new MotivoAjusteNegocio().listar(false))
                    ddlMotivo.Items.Add(new ListItem(m.Descripcion, m.Id.ToString()));

                cargarGrilla();
            }
            catch (Exception ex)
            {
                mostrarError(ex.Message);
            }
        }

        private void cargarGrilla()
        {
            FiltroMovimientos f = new FiltroMovimientos();

            DateTime fecha;
            if (DateTime.TryParse(txtDesde.Text, out fecha)) f.Desde = fecha;
            if (DateTime.TryParse(txtHasta.Text, out fecha)) f.Hasta = fecha;

            int id;
            if (int.TryParse(ddlProducto.SelectedValue, out id)) f.IdProducto = id;
            if (int.TryParse(ddlUsuario.SelectedValue, out id)) f.IdUsuario = id;
            if (int.TryParse(ddlMotivo.SelectedValue, out id)) f.IdMotivo = id;

            gvAjustes.DataSource = new MovimientoStockNegocio().listarAjustes(f);
            gvAjustes.DataBind();
        }

        protected void btnFiltrar_Click(object sender, EventArgs e)
        {
            try
            {
                cargarGrilla();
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
        protected void gvAjustes_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName != "Revertir") return;

            try
            {
                int idOriginal;
                if (!int.TryParse(e.CommandArgument.ToString(), out idOriginal)) return;

                Usuario usuario = Session["usuario"] as Usuario;
                new MovimientoStockNegocio().revertirAjuste(usuario, idOriginal);
                cargarGrilla();
            }
            catch (Exception ex)
            {
                mostrarError(ex.Message);
            }
        }
    }
}