<%@ Page Title="Iniciar sesión" Language="C#" MasterPageFile="~/Presentacion/Sitio.Master" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="Banco.Presentacion.Login" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphContenido" runat="server">
    <section class="tarjeta tarjeta-angosta">
        <h1>Iniciar sesión</h1>

        <div class="campo">
            <asp:Label ID="lblCorreo" runat="server" AssociatedControlID="txtCorreo" Text="Correo"></asp:Label>
            <asp:TextBox ID="txtCorreo" runat="server" TextMode="Email" MaxLength="150" autocomplete="username"></asp:TextBox>
            <asp:RequiredFieldValidator ID="rfvCorreo" runat="server" ControlToValidate="txtCorreo" ErrorMessage="Ingrese su correo." CssClass="error" Display="Dynamic"></asp:RequiredFieldValidator>
        </div>

        <div class="campo">
            <asp:Label ID="lblClave" runat="server" AssociatedControlID="txtClave" Text="Contraseña"></asp:Label>
            <asp:TextBox ID="txtClave" runat="server" TextMode="Password" MaxLength="100" autocomplete="current-password"></asp:TextBox>
            <asp:RequiredFieldValidator ID="rfvClave" runat="server" ControlToValidate="txtClave" ErrorMessage="Ingrese su contraseña." CssClass="error" Display="Dynamic"></asp:RequiredFieldValidator>
        </div>

        <asp:Label ID="lblError" runat="server" CssClass="error" Visible="false"></asp:Label>

        <asp:Button ID="btnIngresar" runat="server" Text="Ingresar" CssClass="boton" OnClick="btnIngresar_Click" />
    </section>
</asp:Content>
