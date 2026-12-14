<%@ Page Title="Historial" Language="C#" MasterPageFile="~/Presentacion/Sitio.Master" AutoEventWireup="true" CodeBehind="Historial.aspx.cs" Inherits="Banco.Presentacion.Historial" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphContenido" runat="server">
    <section class="tarjeta">
        <h1>
            <asp:Label ID="lblTitulo" runat="server" Text="Mis intentos"></asp:Label>
        </h1>

        <asp:Label ID="lblResultado" runat="server" Visible="false"></asp:Label>

        <div class="tabla-contenedor">
            <asp:GridView ID="gvHistorial" runat="server" AutoGenerateColumns="false" CssClass="tabla" GridLines="None" EmptyDataText="Todavía no hay intentos registrados.">
                <Columns>
                    <asp:BoundField DataField="Persona" HeaderText="Persona" />
                    <asp:BoundField DataField="Correo" HeaderText="Correo" />
                    <asp:BoundField DataField="FechaInicio" HeaderText="Fecha" DataFormatString="{0:dd/MM/yyyy HH:mm}" HtmlEncode="false" />
                    <asp:TemplateField HeaderText="Estado">
                        <ItemTemplate>
                            <%# TextoEstado(Container.DataItem) %>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Aciertos">
                        <ItemTemplate>
                            <%# TextoAciertos(Container.DataItem) %>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Nota">
                        <ItemTemplate>
                            <%# TextoNota(Container.DataItem) %>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Acciones">
                        <ItemTemplate>
                            <asp:HyperLink runat="server" Text="Ver resultado" NavigateUrl='<%# "~/Presentacion/Resultado.aspx?id=" + Eval("IdIntento") %>' Visible='<%# EstaFinalizado(Container.DataItem) %>'></asp:HyperLink>
                            <asp:HyperLink runat="server" Text="Continuar" NavigateUrl="~/Presentacion/Examen.aspx" Visible='<%# PuedeContinuar(Container.DataItem) %>'></asp:HyperLink>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
        </div>
    </section>
</asp:Content>
