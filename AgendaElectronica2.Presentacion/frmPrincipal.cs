using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using AgendaElectronica2.Presentacion.Estilos;

namespace AgendaElectronica2.Presentacion
{
    public partial class frmPrincipal : Form
    {
        public frmPrincipal()
        {
            InitializeComponent();

            AplicarEstilos();
            ActualizarIconoMaximizar();
        }

        [DllImport("user32.dll")]
        private static extern bool ReleaseCapture();

        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(
            IntPtr hWnd,
            int msg,
            int wParam,
            int lParam);

        private void picMinimizar_Click(
    object sender,
    EventArgs e)
        {
            WindowState =
                FormWindowState.Minimized;
        }

        private void picMaximizar_Click(
            object sender,
            EventArgs e)
        {
            if (WindowState ==
                FormWindowState.Maximized)
            {
                WindowState =
                    FormWindowState.Normal;
            }
            else
            {
                WindowState =
                    FormWindowState.Maximized;
            }
        }

        private void picCerrar_Click(
            object sender,
            EventArgs e)
        {
            Close();
        }

        private void frmPrincipal_SizeChanged(
            object sender,
            EventArgs e)
        {
            ActualizarIconoMaximizar();
        }

        private void pnlBotonVentana_MouseEnter(
            object sender,
            EventArgs e)
        {
            Panel panel =
                sender as Panel;

            if (panel != null)
            {
                panel.BackColor =
                    PaletaColores.TurquesaClaro;
            }
        }

        private void pnlBotonVentana_MouseLeave(
            object sender,
            EventArgs e)
        {
            Panel panel =
                sender as Panel;

            if (panel != null)
            {
                panel.BackColor =
                    PaletaColores.TurquesaOscuro;
            }
        }

        private void pnlCerrar_MouseEnter(
            object sender,
            EventArgs e)
        {
            pnlCerrar.BackColor =
                PaletaColores.Terracota;
        }

        private void picMinimizar_MouseEnter(
            object sender,
            EventArgs e)
        {
            pnlMinimizar.BackColor =
                PaletaColores.TurquesaClaro;
        }

        private void picMinimizar_MouseLeave(
            object sender,
            EventArgs e)
        {
            pnlMinimizar.BackColor =
                PaletaColores.TurquesaOscuro;
        }

        private void picMaximizar_MouseEnter(
            object sender,
            EventArgs e)
        {
            pnlMaximizar.BackColor =
                PaletaColores.TurquesaClaro;
        }

        private void picMaximizar_MouseLeave(
            object sender,
            EventArgs e)
        {
            pnlMaximizar.BackColor =
                PaletaColores.TurquesaOscuro;
        }

        private void picCerrar_MouseEnter(
            object sender,
            EventArgs e)
        {
            pnlCerrar.BackColor =
                PaletaColores.Terracota;
        }

        private void picCerrar_MouseLeave(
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
                    MouseButtons.Left &&
                e.Clicks == 1)
            {
                ReleaseCapture();

                SendMessage(
                    Handle,
                    0xA1,
                    0x2,
                    0);
            }
        }

        private void pnlBarraSuperior_MouseDoubleClick(
            object sender,
            MouseEventArgs e)
        {
            if (e.Button !=
                MouseButtons.Left)
            {
                return;
            }

            if (WindowState ==
                FormWindowState.Maximized)
            {
                WindowState =
                    FormWindowState.Normal;
            }
            else
            {
                WindowState =
                    FormWindowState.Maximized;
            }
        }

        private void pnlOpcionInicio_MouseEnter(
            object sender,
            EventArgs e)
        {
            pnlOpcionInicio.BackColor =
                PaletaColores.TurquesaClaro;
        }

        private void pnlOpcionInicio_MouseLeave(
            object sender,
            EventArgs e)
        {
            pnlOpcionInicio.BackColor =
                PaletaColores.TurquesaOscuro;
        }

        private void pnlOpcionContactos_MouseEnter(
            object sender,
            EventArgs e)
        {
            pnlOpcionContactos.BackColor =
                PaletaColores.TurquesaClaro;
        }

        private void pnlOpcionContactos_MouseLeave(
            object sender,
            EventArgs e)
        {
            pnlOpcionContactos.BackColor =
                PaletaColores.TurquesaOscuro;
        }

        private void pnlOpcionFavoritos_MouseEnter(
            object sender,
            EventArgs e)
        {
            pnlOpcionFavoritos.BackColor =
                PaletaColores.TurquesaClaro;
        }

        private void pnlOpcionFavoritos_MouseLeave(
            object sender,
            EventArgs e)
        {
            pnlOpcionFavoritos.BackColor =
                PaletaColores.TurquesaOscuro;
        }

        private void pnlOpcionCategorias_MouseEnter(
            object sender,
            EventArgs e)
        {
            pnlOpcionCategorias.BackColor =
                PaletaColores.TurquesaClaro;
        }

        private void pnlOpcionCategorias_MouseLeave(
            object sender,
            EventArgs e)
        {
            pnlOpcionCategorias.BackColor =
                PaletaColores.TurquesaOscuro;
        }

        private void pnlOpcionAgregarContacto_MouseEnter(
            object sender,
            EventArgs e)
        {
            pnlOpcionAgregarContacto.BackColor =
                PaletaColores.TurquesaClaro;
        }

        private void pnlOpcionAgregarContacto_MouseLeave(
            object sender,
            EventArgs e)
        {
            pnlOpcionAgregarContacto.BackColor =
                PaletaColores.TurquesaOscuro;
        }

        private void pnlOpcionConfiguracion_MouseEnter(
            object sender,
            EventArgs e)
        {
            pnlOpcionConfiguracion.BackColor =
                PaletaColores.TurquesaClaro;
        }

        private void pnlOpcionConfiguracion_MouseLeave(
            object sender,
            EventArgs e)
        {
            pnlOpcionConfiguracion.BackColor =
                PaletaColores.TurquesaOscuro;
        }

        private void AplicarEstilos()
        {
            BackColor =
                PaletaColores.CremaClaro;

            pnlBarraSuperior.BackColor =
                PaletaColores.TurquesaOscuro;

            pnlMenuLateral.BackColor =
                PaletaColores.TurquesaOscuro;

            pnlContenido.BackColor =
                Color.White;

            lblSubtituloMenu.ForeColor =
                PaletaColores.CremaClaro;

            picMinimizar.Image =
                Iconos.Minimizar;

            picMaximizar.Image =
                Iconos.Maximizar;

            picCerrar.Image =
                Iconos.Cerrar;

            picLogoMenu.Image =
                Iconos.Contacto;

            picInicio.Image =
                Iconos.Inicio;

            picContactos.Image =
                Iconos.Contacto;

            picFavoritos.Image =
                Iconos.Favorito;

            picCategorias.Image =
                Iconos.Categoria;

            picAgregarContacto.Image =
                Iconos.AgregarContacto;

            picConfiguracion.Image =
                Iconos.Configuracion;
        }

        private void ActualizarIconoMaximizar()
        {
            if (WindowState ==
                FormWindowState.Maximized)
            {
                picMaximizar.Image =
                    Iconos.Restaurar;
            }
            else
            {
                picMaximizar.Image =
                    Iconos.Maximizar;
            }
        }
    }
}
