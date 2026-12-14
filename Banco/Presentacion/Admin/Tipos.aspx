<%@ Page Title="Tipos de persona" Language="C#" MasterPageFile="~/Presentacion/Sitio.Master" AutoEventWireup="true" CodeBehind="Tipos.aspx.cs" Inherits="Banco.Presentacion.Admin.Tipos" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphContenido" runat="server">
    <section class="tarjeta">
        <h1>Tipos de persona</h1>

        <asp:Label ID="lblResultado" runat="server" Visible="false"></asp:Label>

        <h2>
            <asp:Label ID="lblTitulo" runat="server" Text="Nuevo tipo"></asp:Label>
        </h2>
        <asp:HiddenField ID="hfIdTipo" runat="server" Value="0" />
        <div class="campo">
            <asp:Label ID="lblNombre" runat="server" AssociatedControlID="txtNombre" Text="Nombre"></asp:Label>
            <asp:TextBox ID="txtNombre" runat="server" MaxLength="50"></asp:TextBox>
            <asp:RequiredFieldValidator ID="rfvNombre" runat="server" ControlToValidate="txtNombre" ErrorMessage="El nombre es obligatorio." CssClass="error" Display="Dynamic"></asp:RequiredFieldValidator>
        </div>
        <div class="acciones">
            <asp:Button ID="btnGuardar" runat="server" Text="Guardar" CssClass="boton" OnClick="btnGuardar_Click" />
            <asp:Button ID="btnCancelar" runat="server" Text="Cancelar" CssClass="boton boton-secundario" CausesValidation="false" OnClick="btnCancelar_Click" />
        </div>
    </section>

    <section class="tarjeta separado">
        <h2>Listado</h2>
        <div class="tabla-contenedor">
            <asp:GridView ID="gvTipos" runat="server" AutoGenerateColumns="false" DataKeyNames="IdTipo" CssClass="tabla" GridLines="None" EmptyDataText="No hay tipos registrados." OnRowCommand="gvTipos_RowCommand">
                <Columns>
                    <asp:BoundField DataField="IdTipo" HeaderText="Id" />
                    <asp:BoundField DataField="Nombre" HeaderText="Nombre" />
                    <asp:TemplateField HeaderText="Acciones">
                        <ItemTemplate>
                            <asp:LinkButton runat="server" Text="Editar" CommandName="Editar" CommandArgument='<%# Eval("IdTipo") %>' CausesValidation="false"></asp:LinkButton>
                            <asp:LinkButton runat="server" Text="Eliminar" CommandName="Eliminar" CommandArgument='<%# Eval("IdTipo") %>' CausesValidation="false" CssClass="peligro" OnClientClick="return confirm('¿Eliminar este tipo?');"></asp:LinkButton>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
        </div>
    </section>
</asp:Content>
