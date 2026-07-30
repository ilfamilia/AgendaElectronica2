using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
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

            ActualizarIconoMaximizar();
        }

        private void picCerrar_Click(
            object sender,
            EventArgs e)
        {
            Close();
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

            picMinimizar.Image =
                Iconos.Minimizar;

            picMaximizar.Image =
                Iconos.Maximizar;

            picCerrar.Image =
                Iconos.Cerrar;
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
