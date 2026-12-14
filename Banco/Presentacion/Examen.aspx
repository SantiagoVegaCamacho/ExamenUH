<%@ Page Title="Examen" Language="C#" MasterPageFile="~/Presentacion/Sitio.Master" AutoEventWireup="true" CodeBehind="Examen.aspx.cs" Inherits="Banco.Presentacion.Examen" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphContenido" runat="server">
    <section class="tarjeta">
        <h1>Examen</h1>

        <asp:Label ID="lblResultado" runat="server" Visible="false"></asp:Label>

        <asp:Panel ID="pnlExamen" runat="server">
            <p class="progreso">
                <asp:Label ID="lblProgreso" runat="server"></asp:Label>
            </p>

            <asp:Label ID="lblAviso" runat="server" CssClass="aviso" Visible="false"></asp:Label>

            <h2 class="enunciado">
                <asp:Label ID="lblEnunciado" runat="server"></asp:Label>
            </h2>

            <asp:RadioButtonList ID="rblOpciones" runat="server" RepeatLayout="UnorderedList" CssClass="opciones"></asp:RadioButtonList>

            <div class="acciones separado">
                <asp:Button ID="btnAnterior" runat="server" Text="Anterior" CssClass="boton boton-secundario" CausesValidation="false" OnClick="btnAnterior_Click" />
                <asp:Button ID="btnSiguiente" runat="server" Text="Siguiente" CssClass="boton" CausesValidation="false" OnClick="btnSiguiente_Click" />
                <asp:Button ID="btnFinalizar" runat="server" Text="Finalizar examen" CssClass="boton boton-final" CausesValidation="false" OnClientClick="return confirm('¿Finalizar el examen? Ya no podrá cambiar sus respuestas.');" OnClick="btnFinalizar_Click" />
            </div>
        </asp:Panel>
    </section>
</asp:Content>
