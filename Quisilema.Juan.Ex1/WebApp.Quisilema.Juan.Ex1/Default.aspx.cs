using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using EntityLayer.Quisilema.Mateo.Ex1;
using BLL.Quisilema.Mateo.Ex1;

namespace WebApp.Quisilema.Juan.Ex1
{
    public partial class Default : System.Web.UI.Page
    {
        private LibroBLL ObtenerBLL()
        {
            string connStr = ConfigurationManager.ConnectionStrings["BDD_Catalogo"].ConnectionString;
            return new LibroBLL(connStr);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CargarLibros();
            }
        }

        private void CargarLibros()
        {
            try
            {
                LibroBLL bll = ObtenerBLL();
                DataTable dt = bll.Read();
                gvLibros.DataSource = dt;
                gvLibros.DataBind();
            }
            catch (Exception ex)
            {
                lblMensaje.ForeColor = System.Drawing.Color.Red;
                lblMensaje.Text = "Error al cargar los libros: " + ex.Message;
            }
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                Libro libro = new Libro();
                libro.titulo = txtTitulo.Text.Trim();
                libro.autor = txtAutor.Text.Trim();
                libro.formato = txtFormato.Text.Trim();

                decimal tamano;
                if (!decimal.TryParse(txtTamano.Text.Trim(), out tamano))
                {
                    throw new Exception("El tamaño (MB) debe ser un valor numérico válido.");
                }
                libro.tamano_mb = tamano;

                DateTime fecha;
                if (!DateTime.TryParse(txtFecha.Text.Trim(), out fecha))
                {
                    throw new Exception("La fecha de adquisición no tiene un formato válido.");
                }
                libro.fecha_adquisicion = fecha;

                LibroBLL bll = ObtenerBLL();

                if (string.IsNullOrEmpty(hfIdLibro.Value))
                {
                    bll.Create(libro);
                    lblMensaje.ForeColor = System.Drawing.Color.Green;
                    lblMensaje.Text = "Libro registrado correctamente.";
                }
                else
                {
                    libro.id = Convert.ToInt32(hfIdLibro.Value);
                    bll.Update(libro);
                    lblMensaje.ForeColor = System.Drawing.Color.Green;
                    lblMensaje.Text = "Libro actualizado correctamente.";
                }

                LimpiarFormulario();
                CargarLibros();
            }
            catch (Exception ex)
            {
                lblMensaje.ForeColor = System.Drawing.Color.Red;
                lblMensaje.Text = "Error al guardar: " + ex.Message;
            }
        }

        protected void gvLibros_RowEditing(object sender, GridViewEditEventArgs e)
        {
            try
            {
                int index = e.NewEditIndex;
                GridViewRow fila = gvLibros.Rows[index];

                hfIdLibro.Value = gvLibros.DataKeys[index].Value.ToString();
                txtTitulo.Text = HttpUtility.HtmlDecode(fila.Cells[2].Text).Trim();
                txtAutor.Text = HttpUtility.HtmlDecode(fila.Cells[3].Text).Trim();
                txtFormato.Text = HttpUtility.HtmlDecode(fila.Cells[4].Text).Trim();
                txtTamano.Text = HttpUtility.HtmlDecode(fila.Cells[5].Text).Trim();
                txtFecha.Text = HttpUtility.HtmlDecode(fila.Cells[6].Text).Trim();

                btnGuardar.Text = "Actualizar";
                lblMensaje.ForeColor = System.Drawing.Color.Blue;
                lblMensaje.Text = "Editando el libro con ID: " + hfIdLibro.Value;

                e.Cancel = true;
            }
            catch (Exception ex)
            {
                lblMensaje.ForeColor = System.Drawing.Color.Red;
                lblMensaje.Text = "Error al seleccionar el libro: " + ex.Message;
            }
        }

        protected void gvLibros_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            try
            {
                int id = Convert.ToInt32(gvLibros.DataKeys[e.RowIndex].Value);
                LibroBLL bll = ObtenerBLL();
                bll.Delete(id);

                if (hfIdLibro.Value == id.ToString())
                {
                    LimpiarFormulario();
                }

                lblMensaje.ForeColor = System.Drawing.Color.Green;
                lblMensaje.Text = "Libro eliminado correctamente.";
                CargarLibros();
            }
            catch (Exception ex)
            {
                lblMensaje.ForeColor = System.Drawing.Color.Red;
                lblMensaje.Text = "Error al eliminar el libro: " + ex.Message;
            }
        }

        protected void btnCancelar_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
            lblMensaje.Text = string.Empty;
        }

        private void LimpiarFormulario()
        {
            hfIdLibro.Value = string.Empty;
            txtTitulo.Text = string.Empty;
            txtAutor.Text = string.Empty;
            txtFormato.Text = string.Empty;
            txtTamano.Text = string.Empty;
            txtFecha.Text = string.Empty;
            btnGuardar.Text = "Guardar";
        }
    }
}
