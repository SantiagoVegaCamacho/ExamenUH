<%@ Page Title="Inicio" Language="C#" MasterPageFile="~/Presentacion/Sitio.Master" AutoEventWireup="true" CodeBehind="Inicio.aspx.cs" Inherits="Banco.Presentacion.Inicio" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphContenido" runat="server">
    <section class="tarjeta">
        <h1>Inicio</h1>
        <asp:Label ID="lblBienvenida" runat="server" CssClass="texto"></asp:Label>
        <div class="acciones separado">
            <asp:HyperLink runat="server" NavigateUrl="~/Presentacion/Examen.aspx" CssClass="boton" Text="Realizar examen"></asp:HyperLink>
        </div>
    </section>
</asp:Content>
