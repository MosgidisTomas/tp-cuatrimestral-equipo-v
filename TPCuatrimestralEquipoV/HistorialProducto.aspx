<%@ Page Title="Historial de movimientos" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="HistorialProducto.aspx.cs" Inherits="TPCuatrimestralEquipoV.HistorialProducto" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

    <div class="encabezado-pagina">
        <div>
            <h1>Historial de movimientos</h1>
            <p>
                <asp:Label ID="lblProducto" runat="server" CssClass="fw-semibold" />
                · Stock actual: <asp:Label ID="lblStock" runat="server" />
            </p>
        </div>
        <a href="<%= ResolveUrl("~/Productos") %>" class="btn btn-outline-secondary">Volver a productos</a>
    </div>

    <asp:Label ID="lblError" runat="server" CssClass="alert alert-danger d-block" Visible="false" />

    <div class="tabla-contenedor">
        <asp:GridView ID="gvHistorial" runat="server" AutoGenerateColumns="false"
            CssClass="table table-hover tabla" GridLines="None"
            ShowHeaderWhenEmpty="true" EmptyDataText="Este producto todavía no tiene movimientos.">
            <Columns>
                <asp:BoundField DataField="Id" HeaderText="#" />
                <asp:BoundField DataField="Fecha" HeaderText="Fecha" DataFormatString="{0:dd/MM/yyyy HH:mm}" />
                <asp:BoundField DataField="TipoTexto" HeaderText="Tipo" />
                <asp:BoundField DataField="Origen" HeaderText="Origen / motivo" />
                <asp:BoundField DataField="Delta" HeaderText="Cantidad" DataFormatString="{0:+#;-#;0}" ItemStyle-CssClass="num" HeaderStyle-CssClass="num" />
                <asp:BoundField DataField="StockAnterior" HeaderText="Stock anterior" ItemStyle-CssClass="num" HeaderStyle-CssClass="num" />
                <asp:BoundField DataField="StockResultante" HeaderText="Stock resultante" ItemStyle-CssClass="num" HeaderStyle-CssClass="num" />
                <asp:BoundField DataField="NombreUsuario" HeaderText="Usuario" />
                <asp:BoundField DataField="Observacion" HeaderText="Observación" />
                <asp:BoundField DataField="Referencia" HeaderText="Referencia" />
            </Columns>
        </asp:GridView>
    </div>

</asp:Content>
