using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using AgendaElectronica2.Controladores;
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
            ContactoControlador contactoControlador)
            : this()
        {
            if (contactoControlador == null)
            {
                throw new ArgumentNullException(
                    nameof(contactoControlador));
            }

            this.contactoControlador =
                contactoControlador;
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
    }
}
