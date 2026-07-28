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

            List<ContactoResumenDto> contactos = repositorio.Listar(
                    idCategoria: 1,
                    soloFavoritos: true,
                    criterioOrden: "MasRecientes"
                );

            if (contactos.Count == 0)
            {
                MessageBox.Show("No hay contactos.");
                return;
            }

            string mensaje = "";

            foreach (ContactoResumenDto contacto in contactos)
            {
                mensaje +=
                    $"ID: {contacto.IdContacto}\n" +
                    $"Nombre: {contacto.NombreCompleto}\n" +
                    $"Empresa: {contacto.Empresa}\n" +
                    $"Favorito: {contacto.EsFavorito}\n\n";
            }

            MessageBox.Show(mensaje);
        }
    }
}
