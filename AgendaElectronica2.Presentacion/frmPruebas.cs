using AgendaElectronica2.AccesoDatos.Repositorios;
using AgendaElectronica2.Entidades.DTOs;
using AgendaElectronica2.Entidades.Entidades;
using AgendaElectronica2.Entidades.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using AgendaElectronica2.LogicaNegocio.Servicios;

namespace AgendaElectronica2.Presentacion
{
    public partial class frmPruebas : Form
    {
        public frmPruebas()
        {
            InitializeComponent();
        }

        private void btnPrueba_Click(object sender, EventArgs e)
        {
            ContactoRepositorio contactoRepositorio =
       new ContactoRepositorio();

            ContactoServicio servicio =
                new ContactoServicio(
                    contactoRepositorio);

            ContactoDetalleDto detalle =
                servicio.ObtenerDetalle(1);

            if (detalle == null)
            {
                MessageBox.Show(
                    "No se encontró el contacto.");
                return;
            }

            MessageBox.Show(
                "Contacto encontrado correctamente.");
    }
    }
}
