<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Facturacion.aspx.cs" Inherits="Sistema_de_Facturacion.Facturacion" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title></title>
    <link href="Css/Estilomenu.css" rel="stylesheet" />
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <ul>
               <li><a href="Inicio.aspx">Inicio</a></li>
               <li><a href="Clientes.aspx">Clientes</a></li>
               <li><a class="active" href="Facturacion.aspx">Facturacion</a></li>
            </ul>
        </div>

        <div>
            <h1>MODULO DE FACTURACION</h1>
        </div>

        <div>
            <asp:GridView ID="gvFacturas" runat="server"></asp:GridView>
        </div>

        <div>
            <asp:Label Text="ID Factura (para eliminar):" runat="server" />
            <asp:TextBox ID="txtIdFactura" runat="server"></asp:TextBox>
            <br />
            <asp:Label Text="Cajero:" runat="server" />
            <asp:TextBox ID="txtCajero" runat="server"></asp:TextBox>
            <br />
            <asp:Label Text="ID Cliente:" runat="server" />
            <asp:TextBox ID="txtIdCliente" runat="server"></asp:TextBox>
        </div>

        <div>
            <asp:Button ID="btnAgregarFactura" runat="server" Text="Agregar Factura" OnClick="btnAgregarFactura_Click" />
            <asp:Button ID="btnEliminarFactura" runat="server" Text="Eliminar Factura" OnClick="btnEliminarFactura_Click" />
            <asp:Button ID="btnSalirFact" runat="server" Text="Salir" OnClick="btnSalirFact_Click" />
        </div>
    </form>
</body>
</html>
