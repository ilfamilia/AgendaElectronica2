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


namespace AgendaElectronica2.Presentacion.Controles
{
    public partial class ucTarjetaContacto : UserControl
    {
        public event EventHandler ModificarClick;

        public event EventHandler EliminarClick;

        public event EventHandler FavoritoClick;

        public int IdContacto { get; set; }

        private bool esFavorito;

        private bool estaResaltada;

        public bool EsFavorito
        {
            get
            {
                return esFavorito;
            }
            set
            {
                esFavorito =
                    value;

                if (picFavorito != null)
                {
                    ActualizarIconoFavorito();
                }
            }
        }

        public string NombreCompleto
        {
            get
            {
                return lblNombreCompleto.Text;
            }
            set
            {
                lblNombreCompleto.Text =
                    string.IsNullOrWhiteSpace(value)
                        ? "Contacto sin nombre"
                        : value;
            }
        }

        public string EmpresaCargo
        {
            get
            {
                return lblEmpresaCargo.Text;
            }
            set
            {
                lblEmpresaCargo.Text =
                    string.IsNullOrWhiteSpace(value)
                        ? "Sin empresa ni cargo"
                        : value;
            }
        }

        public string Telefono
        {
            get
            {
                return lblTelefono.Text;
            }
            set
            {
                lblTelefono.Text =
                    string.IsNullOrWhiteSpace(value)
                        ? "Teléfono no disponible"
                        : value;
            }
        }

        public string Correo
        {
            get
            {
                return lblCorreo.Text;
            }
            set
            {
                lblCorreo.Text =
                    string.IsNullOrWhiteSpace(value)
                        ? "Correo no disponible"
                        : value;
            }
        }

        public Image Fotografia
        {
            get
            {
                return picFotografia.Image;
            }
            set
            {
                picFotografia.Image =
                    value;
            }
        }

        public ucTarjetaContacto()
        {
            InitializeComponent();

            AplicarEstilos();

            pnlTarjeta.Paint +=
                pnlTarjeta_Paint;

            RegistrarEventosHover(
                pnlTarjeta);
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

        private void picFavorito_Click(
            object sender,
            EventArgs e)
        {
            if (FavoritoClick != null)
            {
                FavoritoClick(
                    this,
                    EventArgs.Empty);
            }
        }

        private void AplicarEstilos()
        {
            BackColor =
                Color.White;

            pnlTarjeta.BackColor =
                Color.White;

            lblNombreCompleto.ForeColor =
                PaletaColores.TurquesaOscuro;

            lblEmpresaCargo.ForeColor =
                Color.DimGray;

            lblTelefono.ForeColor =
                Color.DimGray;

            lblCorreo.ForeColor =
                Color.DimGray;

            picFotografia.Image =
                Iconos.ContactoTurquesa;

            picModificar.Image =
                Iconos.EditarGris;

            picEliminar.Image =
                Iconos.EliminarRojo;

            pnlTarjeta.BorderStyle =
                BorderStyle.None;

            ActualizarIconoFavorito();
        }

        private void RegistrarEventosHover(
            Control control)
        {
            control.MouseEnter +=
                Control_MouseEnter;

            control.MouseLeave +=
                Control_MouseLeave;

            foreach (Control controlHijo
                in control.Controls)
            {
                RegistrarEventosHover(
                    controlHijo);
            }
        }

        private void Control_MouseEnter(
            object sender,
            EventArgs e)
        {
            estaResaltada =
                true;

            pnlTarjeta.BackColor =
                Color.FromArgb(
                    242,
                    250,
                    249);

            pnlTarjeta.Invalidate();
        }

        private void Control_MouseLeave(
            object sender,
            EventArgs e)
        {
            Rectangle areaTarjeta =
                pnlTarjeta.RectangleToScreen(
                    pnlTarjeta.ClientRectangle);

            if (!areaTarjeta.Contains(
                Cursor.Position))
            {
                estaResaltada =
                    false;

                pnlTarjeta.BackColor =
                    Color.White;

                pnlTarjeta.Invalidate();
            }
        }

        private void pnlTarjeta_Paint(
            object sender,
            PaintEventArgs e)
        {
            Color colorBorde =
                estaResaltada
        ? PaletaColores.TurquesaClaro
        : Color.FromArgb(
            220,
            220,
            220);

            using (Pen lapizBorde =
                new Pen(
                    colorBorde))
            {
                Rectangle rectangulo =
                    new Rectangle(
                        0,
                        0,
                        pnlTarjeta.Width - 1,
                        pnlTarjeta.Height - 1);

                e.Graphics.DrawRectangle(
                    lapizBorde,
                    rectangulo);
            }
        }

        private void ActualizarIconoFavorito()
        {
            picFavorito.Image =
                EsFavorito
                    ? Iconos.FavoritoDorado
                    : Iconos.FavoritoGris;
        }
    }
}
