using AgendaElectronica2.Presentacion.Estilos;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AgendaElectronica2.Presentacion.Controles
{
    public partial class ucTarjetaCategoria : UserControl
    {

        public event EventHandler ModificarClick;

        public event EventHandler EliminarClick;

        public int IdCategoria { get; set; }

        public string NombreCategoria
        {
            get
            {
                return lblNombreCategoria.Text;
            }
            set
            {
                lblNombreCategoria.Text =
                    string.IsNullOrWhiteSpace(value)
                        ? "Categoría sin nombre"
                        : value;
            }
        }

        public string DescripcionCategoria
        {
            get
            {
                return lblDescripcionCategoria.Text;
            }
            set
            {
                lblDescripcionCategoria.Text =
                    string.IsNullOrWhiteSpace(value)
                        ? "Sin descripción"
                        : value;
            }
        }

        public long CantidadContactos
        {
            get
            {
                string texto =
                    lblCantidadContactos.Text;

                long cantidad;

                return long.TryParse(
                    texto.Split(' ')[0],
                    out cantidad)
                        ? cantidad
                        : 0;
            }
            set
            {
                lblCantidadContactos.Text =
                    value == 1
                        ? "1 contacto"
                        : value + " contactos";
            }
        }

        public string ColorHexadecimal
        {
            get
            {
                return ColorTranslator.ToHtml(
                    pnlIndicadorColor.BackColor);
            }
            set
            {
                try
                {
                    pnlIndicadorColor.BackColor =
                        string.IsNullOrWhiteSpace(value)
                            ? PaletaColores.TurquesaClaro
                            : ColorTranslator.FromHtml(
                                value);
                }
                catch
                {
                    pnlIndicadorColor.BackColor =
                        PaletaColores.TurquesaClaro;
                }
            }
        }

        public ucTarjetaCategoria()
        {
            InitializeComponent();

            AplicarEstilos();
        }

        private void AplicarEstilos()
        {
            BackColor =
                Color.White;

            pnlTarjeta.BackColor =
                Color.White;

            lblNombreCategoria.ForeColor =
                PaletaColores.TurquesaOscuro;

            lblDescripcionCategoria.ForeColor =
                Color.DimGray;

            lblCantidadContactos.ForeColor =
                Color.DimGray;

            picModificar.Image =
                Iconos.EditarGris;

            picEliminar.Image =
                Iconos.EliminarRojo;

            pnlTarjeta.BorderStyle =
                BorderStyle.FixedSingle;
        }

        private void picModificar_Click(
            object sender,
            EventArgs e)
        {
            if (ModificarClick != null)
            {
                ModificarClick(
                    this,
                    EventArgs.Empty);
            }
        }

        private void picEliminar_Click(
            object sender,
            EventArgs e)
        {
            if (EliminarClick != null)
            {
                EliminarClick(
                    this,
                    EventArgs.Empty);
            }
        }
    }
}
