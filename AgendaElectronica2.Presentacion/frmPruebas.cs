using AgendaElectronica2.AccesoDatos.Repositorios;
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
            Contacto contacto = new Contacto
            {
                IdContacto = 1,
                Nombres = "Israel",
                Apellidos = "Liranzo",
                FechaNacimiento = new DateTime(2000, 5, 15),
                Empresa = "Empresa actualizada",
                Cargo = "Desarrollador",
                Direccion = "Santo Domingo",
                EsFavorito = true,
                RutaFotografia = null
            };

            ContactoRepositorio repositorio =
                new ContactoRepositorio();

            repositorio.Actualizar(contacto);

            MessageBox.Show($"Actualizado");
        }
    }
}
