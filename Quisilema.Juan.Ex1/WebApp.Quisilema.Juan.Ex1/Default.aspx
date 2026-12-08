<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="WebApp.Quisilema.Juan.Ex1.Default" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Gestion de Catalogo de Libros</title>
    <style type="text/css">
        body { font-family: Arial, sans-serif; margin: 20px; }
        .form-container { border: 1px solid #ccc; padding: 15px; width: 420px; margin-bottom: 20px; background-color: #f9f9f9; }
        .form-row { margin-bottom: 10px; }
        .form-row label { display: inline-block; width: 150px; font-weight: bold; }
        .form-row input[type="text"] { width: 230px; padding: 4px; }
        .mensaje { margin-bottom: 15px; font-weight: bold; display: block; }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <h2>Catalogo de Libros Digitales</h2>

            <asp:Label ID="lblMensaje" runat="server" CssClass="mensaje" ForeColor="Red"></asp:Label>

            <div class="form-container">
                <asp:HiddenField ID="hfIdLibro" runat="server" />

                <div class="form-row">
                    <label for="txtTitulo">Titulo:</label>
                    <asp:TextBox ID="txtTitulo" runat="server"></asp:TextBox>
                </div>

                <div class="form-row">
                    <label for="txtAutor">Autor:</label>
                    <asp:TextBox ID="txtAutor" runat="server"></asp:TextBox>
                </div>

                <div class="form-row">
                    <label for="txtFormato">Formato:</label>
                    <asp:TextBox ID="txtFormato" runat="server"></asp:TextBox>
                </div>

                <div class="form-row">
                    <label for="txtTamano">Tamano (MB):</label>
                    <asp:TextBox ID="txtTamano" runat="server"></asp:TextBox>
                </div>

                <div class="form-row">
                    <label for="txtFecha">Fecha (yyyy-MM-dd):</label>
                    <asp:TextBox ID="txtFecha" runat="server"></asp:TextBox>
                </div>

                <div class="form-row">
                    <asp:Button ID="btnGuardar" runat="server" Text="Guardar" OnClick="btnGuardar_Click" />
                    <asp:Button ID="btnCancelar" runat="server" Text="Limpiar / Cancelar" OnClick="btnCancelar_Click" CausesValidation="false" />
                </div>
            </div>

            <asp:GridView ID="gvLibros" runat="server"
                AutoGenerateColumns="False"
                DataKeyNames="id"
                OnRowEditing="gvLibros_RowEditing"
                OnRowDeleting="gvLibros_RowDeleting"
                CellPadding="6"
                GridLines="Both"
                EmptyDataText="No existen libros registrados.">
                <Columns>
                    <asp:CommandField ShowEditButton="True" ShowDeleteButton="True" EditText="Editar" DeleteText="Eliminar" />
                    <asp:BoundField DataField="id" HeaderText="ID" ReadOnly="True" />
                    <asp:BoundField DataField="titulo" HeaderText="Titulo" />
                    <asp:BoundField DataField="autor" HeaderText="Autor" />
                    <asp:BoundField DataField="formato" HeaderText="Formato" />
                    <asp:BoundField DataField="tamano_mb" HeaderText="Tamano (MB)" />
                    <asp:BoundField DataField="fecha_adquisicion" HeaderText="Fecha Adquisicion" DataFormatString="{0:yyyy-MM-dd}" HtmlEncode="False" />
                </Columns>
            </asp:GridView>
        </div>
    </form>
</body>
</html>
