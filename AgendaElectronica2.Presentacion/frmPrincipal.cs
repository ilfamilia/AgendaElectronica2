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
        }
    }
}
