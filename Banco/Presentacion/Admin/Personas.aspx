<%@ Page Title="Personas" Language="C#" MasterPageFile="~/Presentacion/Sitio.Master" AutoEventWireup="true" CodeBehind="Personas.aspx.cs" Inherits="Banco.Presentacion.Admin.Personas" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphContenido" runat="server">
    <section class="tarjeta">
        <h1>Personas</h1>

        <asp:Label ID="lblResultado" runat="server" Visible="false"></asp:Label>

        <h2>
            <asp:Label ID="lblTitulo" runat="server" Text="Nueva persona"></asp:Label>
        </h2>
        <asp:HiddenField ID="hfIdPersona" runat="server" Value="0" />
        <div class="campo">
            <asp:Label ID="lblNombre" runat="server" AssociatedControlID="txtNombre" Text="Nombre"></asp:Label>
            <asp:TextBox ID="txtNombre" runat="server" MaxLength="80"></asp:TextBox>
            <asp:RequiredFieldValidator ID="rfvNombre" runat="server" ControlToValidate="txtNombre" ErrorMessage="El nombre es obligatorio." CssClass="error" Display="Dynamic"></asp:RequiredFieldValidator>
        </div>
        <div class="campo">
            <asp:Label ID="lblApellidos" runat="server" AssociatedControlID="txtApellidos" Text="Apellidos"></asp:Label>
            <asp:TextBox ID="txtApellidos" runat="server" MaxLength="120"></asp:TextBox>
            <asp:RequiredFieldValidator ID="rfvApellidos" runat="server" ControlToValidate="txtApellidos" ErrorMessage="Los apellidos son obligatorios." CssClass="error" Display="Dynamic"></asp:RequiredFieldValidator>
        </div>
        <div class="campo">
            <asp:Label ID="lblTipo" runat="server" AssociatedControlID="ddlTipo" Text="Tipo"></asp:Label>
            <asp:DropDownList ID="ddlTipo" runat="server"></asp:DropDownList>
            <asp:RequiredFieldValidator ID="rfvTipo" runat="server" ControlToValidate="ddlTipo" InitialValue="0" ErrorMessage="Seleccione un tipo." CssClass="error" Display="Dynamic"></asp:RequiredFieldValidator>
        </div>
        <div class="acciones">
            <asp:Button ID="btnGuardar" runat="server" Text="Guardar" CssClass="boton" OnClick="btnGuardar_Click" />
            <asp:Button ID="btnCancelar" runat="server" Text="Cancelar" CssClass="boton boton-secundario" CausesValidation="false" OnClick="btnCancelar_Click" />
        </div>
    </section>

    <section class="tarjeta separado">
        <h2>Listado</h2>
        <div class="tabla-contenedor">
            <asp:GridView ID="gvPersonas" runat="server" AutoGenerateColumns="false" DataKeyNames="IdPersona" CssClass="tabla" GridLines="None" EmptyDataText="No hay personas registradas." OnRowCommand="gvPersonas_RowCommand">
                <Columns>
                    <asp:BoundField DataField="IdPersona" HeaderText="Id" />
                    <asp:BoundField DataField="Nombre" HeaderText="Nombre" />
                    <asp:BoundField DataField="Apellidos" HeaderText="Apellidos" />
                    <asp:BoundField DataField="Tipo" HeaderText="Tipo" />
                    <asp:TemplateField HeaderText="Acciones">
                        <ItemTemplate>
                            <asp:LinkButton runat="server" Text="Editar" CommandName="Editar" CommandArgument='<%# Eval("IdPersona") %>' CausesValidation="false"></asp:LinkButton>
                            <asp:LinkButton runat="server" Text="Eliminar" CommandName="Eliminar" CommandArgument='<%# Eval("IdPersona") %>' CausesValidation="false" CssClass="peligro" OnClientClick="return confirm('¿Eliminar esta persona?');"></asp:LinkButton>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
        </div>
    </section>
</asp:Content>
