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
    public partial class frmContacto : Form
    {

        [DllImport("user32.dll")]
        private static extern bool ReleaseCapture();

        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(
            IntPtr hWnd,
            int msg,
            int wParam,
            int lParam);

        private readonly ContactoControlador
            contactoControlador;

        private readonly CategoriaControlador
            categoriaControlador;

        private int? idContacto;

        public frmContacto()
        {

            InitializeComponent();

            AplicarEstilos();

            AcceptButton =
                btnGuardar;

            CancelButton =
                btnCancelar;
        }

        public frmContacto(
            ContactoControlador contactoControlador,
            CategoriaControlador categoriaControlador)
            : this()
        {
            if (contactoControlador == null)
            {
                throw new ArgumentNullException(
                    nameof(contactoControlador));
            }

            if (categoriaControlador == null)
            {
                throw new ArgumentNullException(
                    nameof(categoriaControlador));
            }

            this.contactoControlador =
                contactoControlador;

            this.categoriaControlador =
                categoriaControlador;

            CargarCategorias();
        }

        public frmContacto(
            ContactoControlador contactoControlador,
            CategoriaControlador categoriaControlador,
            int idContacto)
            : this(
                contactoControlador,
                categoriaControlador)
        {
            if (idContacto <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(idContacto));
            }

            this.idContacto =
                idContacto;

            lblTitulo.Text =
                "Modificar contacto";

            CargarContacto();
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
                Contacto contacto =
                    ConstruirContacto();

                string mensaje;

                if (idContacto.HasValue)
                {
                    contactoControlador.Actualizar(
                        contacto);

                    mensaje =
                        "El contacto se modificó correctamente.";
                }
                else
                {
                    contactoControlador.Insertar(
                        contacto);

                    mensaje =
                        "El contacto se guardó correctamente.";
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
                    "No se pudo guardar el contacto",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private void AplicarEstilos()
        {
            BackColor =
                Color.White;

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

        private void CargarCategorias()
        {
            try
            {
                clbCategorias.Items.Clear();

                var categorias =
                    categoriaControlador.Listar();

                foreach (var categoria in categorias)
                {
                    clbCategorias.Items.Add(
                        categoria);
                }

                clbCategorias.DisplayMember =
                    "Nombre";

                clbCategorias.ValueMember =
                    "IdCategoria";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "No se pudieron cargar las categorías",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private Contacto ConstruirContacto()
        {
            Contacto contacto =
                new Contacto();

            if (idContacto.HasValue)
            {
                contacto.IdContacto =
                    idContacto.Value;
            }

            contacto.Nombres =
                txtNombres.Text.Trim();

            contacto.Apellidos =
                txtApellidos.Text.Trim();

            contacto.Empresa =
                txtEmpresa.Text.Trim();

            contacto.Cargo =
                txtCargo.Text.Trim();

            contacto.Direccion =
                txtDireccion.Text.Trim();

            contacto.EsFavorito =
                chkEsFavorito.Checked;

            contacto.RutaFotografia =
                null;

            contacto.FechaNacimiento =
                dtpFechaNacimiento.Checked
                    ? (DateTime?)dtpFechaNacimiento.Value.Date
                    : null;

            return contacto;
        }

        private void CargarContacto()
        {
            if (!idContacto.HasValue)
            {
                return;
            }

            try
            {
                ContactoDetalleDto detalle =
                    contactoControlador.ObtenerDetalle(
                        idContacto.Value);

                if (detalle == null ||
                    detalle.Contacto == null)
                {
                    MessageBox.Show(
                        "No se encontró el contacto seleccionado.",
                        "Contacto no encontrado",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    Close();

                    return;
                }

                Contacto contacto =
                    detalle.Contacto;

                txtNombres.Text =
                    contacto.Nombres;

                txtApellidos.Text =
                    contacto.Apellidos;

                txtEmpresa.Text =
                    contacto.Empresa;

                txtCargo.Text =
                    contacto.Cargo;

                txtDireccion.Text =
                    contacto.Direccion;

                chkEsFavorito.Checked =
                    contacto.EsFavorito;

                if (contacto.FechaNacimiento.HasValue)
                {
                    dtpFechaNacimiento.Checked =
                        true;

                    dtpFechaNacimiento.Value =
                        contacto.FechaNacimiento.Value;
                }
                else
                {
                    dtpFechaNacimiento.Checked =
                        false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "No se pudo cargar el contacto",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                Close();
            }
        }
    }
}
