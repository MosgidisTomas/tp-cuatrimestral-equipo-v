<%@ Page Title="Ajuste de stock" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="AjusteStock.aspx.cs" Inherits="TPCuatrimestralEquipoV.AjusteStock" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

    <div class="encabezado-pagina">
        <div>
            <h1>Ajuste de stock</h1>
            <p>El stock no se edita directamente: cada ajuste genera un movimiento que queda en el historial.</p>
        </div>
    </div>

    <asp:Label ID="lblError" runat="server" CssClass="alert alert-danger d-block" Visible="false" />

    <asp:Panel ID="pnlFormulario" runat="server" DefaultButton="btnGuardar">
        <div class="tarjeta">
            <div class="row g-3">

                <div class="col-12">
                    <asp:Label runat="server" AssociatedControlID="ddlProducto" CssClass="form-label" Text="Producto *" />
                    <asp:DropDownList ID="ddlProducto" runat="server" CssClass="form-select" />
                </div>

                <div class="col-md-4">
                    <asp:Label runat="server" AssociatedControlID="ddlTipo" CssClass="form-label" Text="Tipo *" />
                    <asp:DropDownList ID="ddlTipo" runat="server" CssClass="form-select">
                        <asp:ListItem Value="3" Text="Ingreso" />
                        <asp:ListItem Value="4" Text="Egreso" />
                    </asp:DropDownList>
                </div>

                <div class="col-md-4">
                    <asp:Label runat="server" AssociatedControlID="txtCantidad" CssClass="form-label" Text="Cantidad *" />
                    <asp:TextBox ID="txtCantidad" runat="server" TextMode="Number" CssClass="form-control" />
                </div>

                <div class="col-md-4">
                    <asp:Label runat="server" AssociatedControlID="ddlMotivo" CssClass="form-label" Text="Motivo *" />
                    <asp:DropDownList ID="ddlMotivo" runat="server" CssClass="form-select" />
                </div>

                <div class="col-12">
                    <asp:Label runat="server" AssociatedControlID="txtObservacion" CssClass="form-label" Text="Observación (obligatoria si el motivo es Otro)" />
                    <asp:TextBox ID="txtObservacion" runat="server" TextMode="MultiLine" Rows="3" MaxLength="500" CssClass="form-control" />
                </div>

            </div>

            <div class="mt-4">
                <asp:Button ID="btnGuardar" runat="server" Text="Registrar ajuste" CssClass="btn btn-primary" OnClick="btnGuardar_Click" />
                <a href="<%= ResolveUrl("~/Productos") %>" class="btn btn-outline-secondary">Cancelar</a>
            </div>
        </div>
    </asp:Panel>

</asp:Content>