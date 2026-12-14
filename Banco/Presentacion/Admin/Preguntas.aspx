<%@ Page Title="Preguntas" Language="C#" MasterPageFile="~/Presentacion/Sitio.Master" AutoEventWireup="true" CodeBehind="Preguntas.aspx.cs" Inherits="Banco.Presentacion.Admin.Preguntas" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphContenido" runat="server">
    <section class="tarjeta">
        <h1>Preguntas y respuestas</h1>

        <asp:Label ID="lblResultado" runat="server" Visible="false"></asp:Label>

        <h2>
            <asp:Label ID="lblTitulo" runat="server" Text="Nueva pregunta"></asp:Label>
        </h2>
        <asp:HiddenField ID="hfIdPregunta" runat="server" Value="0" />
        <div class="campo">
            <asp:Label ID="lblEnunciado" runat="server" AssociatedControlID="txtEnunciado" Text="Enunciado"></asp:Label>
            <asp:TextBox ID="txtEnunciado" runat="server" TextMode="MultiLine" Rows="3"></asp:TextBox>
            <asp:RequiredFieldValidator ID="rfvEnunciado" runat="server" ControlToValidate="txtEnunciado" ValidationGroup="Pregunta" ErrorMessage="El enunciado es obligatorio." CssClass="error" Display="Dynamic"></asp:RequiredFieldValidator>
        </div>
        <div class="campo">
            <asp:CheckBox ID="chkActiva" runat="server" Text="Pregunta activa (se incluye en los exámenes)" Checked="true" />
        </div>
        <div class="acciones">
            <asp:Button ID="btnGuardar" runat="server" Text="Guardar pregunta" CssClass="boton" ValidationGroup="Pregunta" OnClick="btnGuardar_Click" />
            <asp:Button ID="btnNueva" runat="server" Text="Nueva pregunta" CssClass="boton boton-secundario" CausesValidation="false" OnClick="btnNueva_Click" />
        </div>
    </section>

    <asp:Panel ID="pnlRespuestas" runat="server" CssClass="tarjeta separado" Visible="false">
        <h2>Respuestas de esta pregunta</h2>

        <asp:Label ID="lblEstado" runat="server" CssClass="aviso"></asp:Label>
        <asp:Label ID="lblResultadoRespuesta" runat="server" Visible="false"></asp:Label>

        <asp:HiddenField ID="hfIdRespuesta" runat="server" Value="0" />
        <div class="campo">
            <asp:Label ID="lblTexto" runat="server" AssociatedControlID="txtTexto" Text="Texto de la respuesta"></asp:Label>
            <asp:TextBox ID="txtTexto" runat="server" MaxLength="300"></asp:TextBox>
            <asp:RequiredFieldValidator ID="rfvTexto" runat="server" ControlToValidate="txtTexto" ValidationGroup="Respuesta" ErrorMessage="El texto de la respuesta es obligatorio." CssClass="error" Display="Dynamic"></asp:RequiredFieldValidator>
        </div>
        <div class="campo">
            <asp:CheckBox ID="chkCorrecta" runat="server" Text="Es la respuesta correcta" />
        </div>
        <div class="acciones">
            <asp:Button ID="btnGuardarRespuesta" runat="server" Text="Guardar respuesta" CssClass="boton" ValidationGroup="Respuesta" OnClick="btnGuardarRespuesta_Click" />
            <asp:Button ID="btnCancelarRespuesta" runat="server" Text="Cancelar" CssClass="boton boton-secundario" CausesValidation="false" OnClick="btnCancelarRespuesta_Click" />
        </div>

        <div class="tabla-contenedor separado">
            <asp:GridView ID="gvRespuestas" runat="server" AutoGenerateColumns="false" DataKeyNames="IdRespuesta" CssClass="tabla" GridLines="None" EmptyDataText="Esta pregunta aún no tiene respuestas." OnRowCommand="gvRespuestas_RowCommand">
                <Columns>
                    <asp:BoundField DataField="Texto" HeaderText="Respuesta" />
                    <asp:TemplateField HeaderText="Correcta">
                        <ItemTemplate>
                            <%# (bool)Eval("EsCorrecta") ? "Sí" : "No" %>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Acciones">
                        <ItemTemplate>
                            <asp:LinkButton runat="server" Text="Editar" CommandName="Editar" CommandArgument='<%# Eval("IdRespuesta") %>' CausesValidation="false"></asp:LinkButton>
                            <asp:LinkButton runat="server" Text="Eliminar" CommandName="Eliminar" CommandArgument='<%# Eval("IdRespuesta") %>' CausesValidation="false" CssClass="peligro" OnClientClick="return confirm('¿Eliminar esta respuesta?');"></asp:LinkButton>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
        </div>
    </asp:Panel>

    <section class="tarjeta separado">
        <h2>Banco de preguntas</h2>
        <div class="tabla-contenedor">
            <asp:GridView ID="gvPreguntas" runat="server" AutoGenerateColumns="false" DataKeyNames="IdPregunta" CssClass="tabla" GridLines="None" EmptyDataText="No hay preguntas registradas." OnRowCommand="gvPreguntas_RowCommand">
                <Columns>
                    <asp:BoundField DataField="IdPregunta" HeaderText="Id" />
                    <asp:BoundField DataField="Enunciado" HeaderText="Enunciado" />
                    <asp:TemplateField HeaderText="Activa">
                        <ItemTemplate>
                            <%# (bool)Eval("Activa") ? "Sí" : "No" %>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:BoundField DataField="CantRespuestas" HeaderText="Respuestas" />
                    <asp:BoundField DataField="CantCorrectas" HeaderText="Correctas" />
                    <asp:TemplateField HeaderText="Estado">
                        <ItemTemplate>
                            <%# TextoEstado(Container.DataItem) %>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Acciones">
                        <ItemTemplate>
                            <asp:LinkButton runat="server" Text="Editar" CommandName="Editar" CommandArgument='<%# Eval("IdPregunta") %>' CausesValidation="false"></asp:LinkButton>
                            <asp:LinkButton runat="server" Text="Eliminar" CommandName="Eliminar" CommandArgument='<%# Eval("IdPregunta") %>' CausesValidation="false" CssClass="peligro" OnClientClick="return confirm('¿Eliminar esta pregunta y todas sus respuestas?');"></asp:LinkButton>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
        </div>
    </section>
</asp:Content>
