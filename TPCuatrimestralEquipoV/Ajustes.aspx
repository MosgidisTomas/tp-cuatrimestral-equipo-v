<%@ Page Title="Ajustes de stock" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Ajustes.aspx.cs" Inherits="TPCuatrimestralEquipoV.Ajustes" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

    <div class="encabezado-pagina">
        <div>
            <h1>Ajustes de stock</h1>
            <p>Los movimientos no se editan ni se eliminan: un ajuste erróneo se corrige con un ajuste inverso.</p>
        </div>
        <a href="<%= ResolveUrl("~/AjusteStock") %>" class="btn btn-primary">Nuevo ajuste</a>
    </div>

    <asp:Label ID="lblError" runat="server" CssClass="alert alert-danger d-block" Visible="false" />

    <asp:Panel ID="pnlFiltros" runat="server" DefaultButton="btnFiltrar">
        <div class="tarjeta mb-4">
            <div class="row g-3 align-items-end">
                <div class="col-sm-6 col-md-2">
                    <asp:Label runat="server" AssociatedControlID="txtDesde" CssClass="form-label" Text="Desde" />
                    <asp:TextBox ID="txtDesde" runat="server" TextMode="Date" CssClass="form-control" />
                </div>
                <div class="col-sm-6 col-md-2">
                    <asp:Label runat="server" AssociatedControlID="txtHasta" CssClass="form-label" Text="Hasta" />
                    <asp:TextBox ID="txtHasta" runat="server" TextMode="Date" CssClass="form-control" />
                </div>
                <div class="col-md-3">
                    <asp:Label runat="server" AssociatedControlID="ddlProducto" CssClass="form-label" Text="Producto" />
                    <asp:DropDownList ID="ddlProducto" runat="server" CssClass="form-select" AppendDataBoundItems="true">
                        <asp:ListItem Value="" Text="Todos" />
                    </asp:DropDownList>
                </div>
                <div class="col-sm-6 col-md-2">
                    <asp:Label runat="server" AssociatedControlID="ddlUsuario" CssClass="form-label" Text="Usuario" />
                    <asp:DropDownList ID="ddlUsuario" runat="server" CssClass="form-select" AppendDataBoundItems="true">
                        <asp:ListItem Value="" Text="Todos" />
                    </asp:DropDownList>
                </div>
                <div class="col-sm-6 col-md-2">
                    <asp:Label runat="server" AssociatedControlID="ddlMotivo" CssClass="form-label" Text="Motivo" />
                    <asp:DropDownList ID="ddlMotivo" runat="server" CssClass="form-select" AppendDataBoundItems="true">
                        <asp:ListItem Value="" Text="Todos" />
                    </asp:DropDownList>
                </div>
                <div class="col-md-1">
                    <asp:Button ID="btnFiltrar" runat="server" Text="Filtrar" CssClass="btn btn-outline-secondary w-100" OnClick="btnFiltrar_Click" />
                </div>
            </div>
        </div>
    </asp:Panel>

    <div class="tabla-contenedor">
        <asp:GridView ID="gvAjustes" runat="server" AutoGenerateColumns="false" DataKeyNames="Id"
            CssClass="table table-hover tabla" GridLines="None"
            ShowHeaderWhenEmpty="true" EmptyDataText="No hay ajustes para mostrar."
            OnRowCommand="gvAjustes_RowCommand">
            <Columns>
                <asp:BoundField DataField="Id" HeaderText="#" />
                <asp:BoundField DataField="Fecha" HeaderText="Fecha" DataFormatString="{0:dd/MM/yyyy HH:mm}" />
                <asp:TemplateField HeaderText="Producto">
                    <ItemTemplate><%# Eval("Producto.Codigo") %> - <%# Eval("Producto.Nombre") %></ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Tipo">
                    <ItemTemplate><%# (bool)Eval("EsIngreso") ? "Ingreso" : "Egreso" %></ItemTemplate>
                </asp:TemplateField>
                <asp:BoundField DataField="Cantidad" HeaderText="Cantidad" ItemStyle-CssClass="num" HeaderStyle-CssClass="num" />
                <asp:BoundField DataField="StockAnterior" HeaderText="Stock anterior" ItemStyle-CssClass="num" HeaderStyle-CssClass="num" />
                <asp:BoundField DataField="StockResultante" HeaderText="Stock resultante" ItemStyle-CssClass="num" HeaderStyle-CssClass="num" />
                <asp:TemplateField HeaderText="Motivo">
                    <ItemTemplate><%# Eval("Motivo.Descripcion") %></ItemTemplate>
                </asp:TemplateField>
                <asp:BoundField DataField="NombreUsuario" HeaderText="Usuario" />
                <asp:BoundField DataField="Observacion" HeaderText="Observación" />
                <asp:BoundField DataField="Referencia" HeaderText="Referencia" />
                <asp:TemplateField>
                    <ItemTemplate>
                        <asp:LinkButton ID="lnkRevertir" runat="server" Text="Revertir"
                            CssClass="btn btn-sm btn-outline-danger"
                            CommandName="Revertir" CommandArgument='<%# Eval("Id") %>'
                            OnClientClick="return confirm('¿Generar el ajuste inverso? Se registrará un movimiento nuevo y el original no se modifica.');"
                            Visible='<%# (bool)Eval("PuedeRevertirse") %>' />
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </div>

</asp:Content>
