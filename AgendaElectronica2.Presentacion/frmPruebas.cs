using AgendaElectronica2.AccesoDatos.Repositorios;
using AgendaElectronica2.Entidades.DTOs;
using AgendaElectronica2.Entidades.Entidades;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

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
            ContactoRepositorio repositorio = new ContactoRepositorio();

            ContactoDetalleDto detalle = repositorio.ObtenerDetalle(1);

            if (detalle != null)
            {
                string mensaje =
                    $"Nombre: {detalle.Contacto.Nombres} {detalle.Contacto.Apellidos}\n" +
                    $"Teléfonos: {detalle.Telefonos.Count}\n" +
                    $"Correos: {detalle.Correos.Count}\n" +
                    $"Categorías: {detalle.Categorias.Count}\n" +
                    $"Notas: {detalle.Notas.Count}";

                MessageBox.Show(mensaje);
            }
            else
            {
                MessageBox.Show("No se encontró el contacto.");
            }
        }
    }
}
