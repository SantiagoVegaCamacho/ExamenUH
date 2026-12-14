<%@ Page Title="Usuarios" Language="C#" MasterPageFile="~/Presentacion/Sitio.Master" AutoEventWireup="true" CodeBehind="Usuarios.aspx.cs" Inherits="Banco.Presentacion.Admin.Usuarios" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphContenido" runat="server">
    <section class="tarjeta">
        <h1>Usuarios</h1>

        <asp:Label ID="lblResultado" runat="server" Visible="false"></asp:Label>

        <h2>
            <asp:Label ID="lblTitulo" runat="server" Text="Nuevo usuario"></asp:Label>
        </h2>
        <asp:HiddenField ID="hfIdUsuario" runat="server" Value="0" />
        <div class="campo">
            <asp:Label ID="lblPersona" runat="server" AssociatedControlID="ddlPersona" Text="Persona"></asp:Label>
            <asp:DropDownList ID="ddlPersona" runat="server"></asp:DropDownList>
            <asp:RequiredFieldValidator ID="rfvPersona" runat="server" ControlToValidate="ddlPersona" InitialValue="0" ErrorMessage="Seleccione una persona." CssClass="error" Display="Dynamic"></asp:RequiredFieldValidator>
        </div>
        <div class="campo">
            <asp:Label ID="lblCorreo" runat="server" AssociatedControlID="txtCorreo" Text="Correo"></asp:Label>
            <asp:TextBox ID="txtCorreo" runat="server" TextMode="Email" MaxLength="150"></asp:TextBox>
            <asp:RequiredFieldValidator ID="rfvCorreo" runat="server" ControlToValidate="txtCorreo" ErrorMessage="El correo es obligatorio." CssClass="error" Display="Dynamic"></asp:RequiredFieldValidator>
        </div>
        <div class="campo">
            <asp:Label ID="lblClave" runat="server" AssociatedControlID="txtClave" Text="Contraseña (mínimo 8 caracteres)"></asp:Label>
            <asp:TextBox ID="txtClave" runat="server" TextMode="Password" MaxLength="100" autocomplete="new-password"></asp:TextBox>
        </div>
        <div class="campo">
            <asp:Label ID="lblRol" runat="server" AssociatedControlID="ddlRol" Text="Rol"></asp:Label>
            <asp:DropDownList ID="ddlRol" runat="server"></asp:DropDownList>
            <asp:RequiredFieldValidator ID="rfvRol" runat="server" ControlToValidate="ddlRol" InitialValue="0" ErrorMessage="Seleccione un rol." CssClass="error" Display="Dynamic"></asp:RequiredFieldValidator>
        </div>
        <div class="campo">
            <asp:CheckBox ID="chkActivo" runat="server" Text="Usuario activo" Checked="true" />
        </div>
        <div class="acciones">
            <asp:Button ID="btnGuardar" runat="server" Text="Guardar" CssClass="boton" OnClick="btnGuardar_Click" />
            <asp:Button ID="btnCancelar" runat="server" Text="Cancelar" CssClass="boton boton-secundario" CausesValidation="false" OnClick="btnCancelar_Click" />
        </div>
    </section>

    <section class="tarjeta separado">
        <h2>Listado</h2>
        <div class="tabla-contenedor">
            <asp:GridView ID="gvUsuarios" runat="server" AutoGenerateColumns="false" DataKeyNames="IdUsuario" CssClass="tabla" GridLines="None" EmptyDataText="No hay usuarios registrados." OnRowCommand="gvUsuarios_RowCommand">
                <Columns>
                    <asp:BoundField DataField="Correo" HeaderText="Correo" />
                    <asp:BoundField DataField="NombreCompleto" HeaderText="Persona" />
                    <asp:BoundField DataField="Rol" HeaderText="Rol" />
                    <asp:TemplateField HeaderText="Activo">
                        <ItemTemplate>
                            <%# (bool)Eval("Activo") ? "Sí" : "No" %>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Acciones">
                        <ItemTemplate>
                            <asp:LinkButton runat="server" Text="Editar" CommandName="Editar" CommandArgument='<%# Eval("IdUsuario") %>' CausesValidation="false"></asp:LinkButton>
                            <asp:LinkButton runat="server" Text="Eliminar" CommandName="Eliminar" CommandArgument='<%# Eval("IdUsuario") %>' CausesValidation="false" CssClass="peligro" OnClientClick="return confirm('¿Eliminar este usuario?');"></asp:LinkButton>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
        </div>
    </section>
</asp:Content>
