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
                new ContactoServicio(contactoRepositorio);

            Contacto contacto = new Contacto
            {
                IdContacto = 1,
                Nombres = "  Nombre actualizado  ",
                Apellidos = "  Apellido actualizado  ",
                FechaNacimiento = new DateTime(1998, 8, 20),
                Empresa = "Empresa actualizada",
                Cargo = "Analista",
                Direccion = "Santo Domingo",
                EsFavorito = true,
                RutaFotografia = null
            };

            servicio.Actualizar(contacto);

            MessageBox.Show(
                "Contacto actualizado correctamente.\n" +
                "Nombre normalizado: '" +
                contacto.Nombres +
                "'");
        }
    }
}
