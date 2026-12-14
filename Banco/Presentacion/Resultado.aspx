<%@ Page Title="Resultado" Language="C#" MasterPageFile="~/Presentacion/Sitio.Master" AutoEventWireup="true" CodeBehind="Resultado.aspx.cs" Inherits="Banco.Presentacion.Resultado" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphContenido" runat="server">
    <section class="tarjeta">
        <h1>Resultado del examen</h1>

        <asp:Label ID="lblResultado" runat="server" Visible="false"></asp:Label>

        <asp:Panel ID="pnlResultado" runat="server" Visible="false">
            <p class="detalle-intento">
                <asp:Label ID="lblInfo" runat="server"></asp:Label>
            </p>

            <div class="nota-caja">
                <span class="nota-valor">
                    <asp:Label ID="lblNota" runat="server"></asp:Label>
                </span>
                <span class="nota-escala">/ 100</span>
            </div>

            <p>
                <asp:Label ID="lblEstado" runat="server" CssClass="estado"></asp:Label>
            </p>
            <p>
                <asp:Label ID="lblAciertos" runat="server"></asp:Label>
            </p>

            <h2>Preguntas que falló</h2>
            <div class="tabla-contenedor">
                <asp:GridView ID="gvFalladas" runat="server" AutoGenerateColumns="false" CssClass="tabla" GridLines="None" EmptyDataText="¡No falló ninguna pregunta!">
                    <Columns>
                        <asp:BoundField DataField="Orden" HeaderText="N.º" />
                        <asp:BoundField DataField="Enunciado" HeaderText="Pregunta" />
                        <asp:BoundField DataField="RespuestaElegida" HeaderText="Su respuesta" NullDisplayText="(sin responder)" />
                        <asp:BoundField DataField="RespuestaCorrecta" HeaderText="Respuesta correcta" />
                    </Columns>
                </asp:GridView>
            </div>

            <div class="acciones separado">
                <asp:HyperLink runat="server" NavigateUrl="~/Presentacion/Inicio.aspx" CssClass="boton boton-secundario" Text="Volver al inicio"></asp:HyperLink>
            </div>
        </asp:Panel>
    </section>
</asp:Content>
