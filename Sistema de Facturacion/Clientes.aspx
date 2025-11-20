<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Clientes.aspx.cs" Inherits="Sistema_de_Facturacion.Clientes" %>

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
                <li><a class="active" href="Inicio.aspx">Inicio</a></li>
                <li><a href="Clientes.aspx">Clientes</a></li>
                <li><a href="Facturacion.aspx">Facturacion</a></li>
             </ul>
         </div>

        <div>
            <h1>CATALOGO DE CLIENTES</h1>
        </div>

        <div>   
            <asp:GridView ID="GridView1" runat="server"></asp:GridView>
        </div>

        <div>  
            <asp:Label Text="Codigo:" runat="server" />
            <asp:TextBox ID="txtCodigo" runat="server" Placeholder="Codigo"></asp:TextBox>
            <br />
            <asp:Label Text="Nombre:" runat="server" />
            <asp:TextBox ID="txtNombre" runat="server" Placeholder="Nombre"></asp:TextBox>
            <br />
            <asp:Label Text="Direccion:" runat="server" />
            <asp:TextBox ID="txtDireccion" runat="server" Placeholder="Direccion"></asp:TextBox>
            <br />  
            <asp:Label Text="Telefono:" runat="server" />
            <asp:TextBox ID="txtTelefono" runat="server" Placeholder="Telefono"></asp:TextBox>
        </div>

        <div>   
            <asp:Button ID="btnAgregar"   runat="server" Text="Agregar"   OnClick="btnAgregar_Click" />
            <asp:Button ID="btnModificar" runat="server" Text="Modificar" OnClick="btnModificar_Click" />
            <asp:Button ID="BtnBorrar"   runat="server" Text="Eliminar"  OnClick="BtnBorrar_Click" />
            <asp:Button ID="btnSalir"    runat="server" Text="Salir"     OnClick="btnSalir_Click" />
        </div>
    </form>
</body>
</html>
