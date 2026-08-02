using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using AgendaElectronica2.Controladores;
using AgendaElectronica2.Entidades.DTOs;
using AgendaElectronica2.Entidades.Entidades;
using AgendaElectronica2.Presentacion.Estilos;

namespace AgendaElectronica2.Presentacion
{
    public partial class frmCategoria : Form
    {
        [DllImport("user32.dll")]
        private static extern bool ReleaseCapture();

        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(
            IntPtr hWnd,
            int msg,
            int wParam,
            int lParam);

        protected override CreateParams CreateParams
        {
            get
            {
                const int CS_DROPSHADOW =
                    0x00020000;

                CreateParams parametros =
                    base.CreateParams;

                parametros.ClassStyle |=
                    CS_DROPSHADOW;

                return parametros;
            }
        }

        private readonly CategoriaControlador
            categoriaControlador;

        private int? idCategoria;

        public frmCategoria()
        {
            InitializeComponent();

            AplicarEstilos();

            AcceptButton =
                btnGuardar;

            CancelButton =
                btnCancelar;
        }

        public frmCategoria(
            CategoriaControlador categoriaControlador)
            : this()
        {
            if (categoriaControlador == null)
            {
                throw new ArgumentNullException(
                    nameof(categoriaControlador));
            }

            this.categoriaControlador =
                categoriaControlador;
        }

        public frmCategoria(
            CategoriaControlador categoriaControlador,
            int idCategoria)
            : this(categoriaControlador)
        {
            if (idCategoria <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(idCategoria));
            }

            this.idCategoria =
                idCategoria;

            lblTitulo.Text =
                "Modificar categoría";

            CargarCategoria();
        }

        private void AplicarEstilos()
        {
            BackColor =
                Color.FromArgb(
                    140,
                    140,
                    140);

            Padding =
                new Padding(
                    1);

            pnlBarraSuperior.BackColor =
                PaletaColores.TurquesaOscuro;

            pnlContenido.BackColor =
                Color.White;

            pnlBotones.BackColor =
                Color.White;

            lblTitulo.ForeColor =
                Color.White;

            picCerrar.Image =
                Iconos.Cerrar;

            btnGuardar.BackColor =
                PaletaColores.TurquesaOscuro;

            btnGuardar.ForeColor =
                Color.White;

            btnGuardar.FlatAppearance.BorderSize =
                0;

            btnCancelar.BackColor =
                Color.White;

            btnCancelar.ForeColor =
                PaletaColores.TurquesaOscuro;

            btnCancelar.FlatAppearance.BorderColor =
                PaletaColores.TurquesaOscuro;

            btnCancelar.FlatAppearance.BorderSize =
                1;
        }

        private void picCerrar_Click(
            object sender,
            EventArgs e)
        {
            Close();
        }

        private void pnlCerrar_MouseEnter(
            object sender,
            EventArgs e)
        {
            pnlCerrar.BackColor =
                PaletaColores.Terracota;
        }

        private void pnlCerrar_MouseLeave(
            object sender,
            EventArgs e)
        {
            pnlCerrar.BackColor =
                PaletaColores.TurquesaOscuro;
        }

        private void pnlBarraSuperior_MouseDown(
            object sender,
            MouseEventArgs e)
        {
            if (e.Button ==
                MouseButtons.Left)
            {
                ReleaseCapture();

                SendMessage(
                    Handle,
                    0xA1,
                    0x2,
                    0);
            }
        }

        private void btnCancelar_Click(
            object sender,
            EventArgs e)
        {
            DialogResult =
                DialogResult.Cancel;

            Close();
        }

        private void btnGuardar_Click(
            object sender,
            EventArgs e)
        {
            try
            {
                Categoria categoria =
                    ConstruirCategoria();

                string mensaje;

                if (idCategoria.HasValue)
                {
                    categoriaControlador.Actualizar(
                        categoria);

                    mensaje =
                        "La categoría se modificó correctamente.";
                }
                else
                {
                    categoriaControlador.Insertar(
                        categoria);

                    mensaje =
                        "La categoría se guardó correctamente.";
                }

                MessageBox.Show(
                    mensaje,
                    "Operación completada",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                DialogResult =
                    DialogResult.OK;

                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "No se pudo guardar la categoría",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private Categoria ConstruirCategoria()
        {
            Categoria categoria =
                new Categoria();

            if (idCategoria.HasValue)
            {
                categoria.IdCategoria =
                    idCategoria.Value;
            }

            categoria.Nombre =
                txtNombre.Text.Trim();

            categoria.Descripcion =
                txtDescripcion.Text.Trim();

            categoria.ColorHexadecimal =
                txtColorHexadecimal.Text.Trim();

            return categoria;
        }

        private void CargarCategoria()
        {
            if (!idCategoria.HasValue)
            {
                return;
            }

            try
            {
                CategoriaResumenDto categoriaEncontrada =
                    categoriaControlador
                        .Listar()
                        .Find(
                            categoria =>
                                categoria.IdCategoria ==
                                idCategoria.Value);

                if (categoriaEncontrada == null)
                {
                    MessageBox.Show(
                        "No se encontró la categoría seleccionada.",
                        "Categoría no encontrada",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    Close();

                    return;
                }

                txtNombre.Text =
                    categoriaEncontrada.Nombre;

                txtDescripcion.Text =
                    categoriaEncontrada.Descripcion;

                txtColorHexadecimal.Text =
                    categoriaEncontrada.ColorHexadecimal;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "No se pudo cargar la categoría",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                Close();
            }
        }
    }
}