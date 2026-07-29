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
            ContactoRepositorio repositorio =
    new ContactoRepositorio();

            ContactoServicio servicio =
                new ContactoServicio(repositorio);

            Contacto contacto = new Contacto
            {
                Nombres = "  Contacto de prueba  ",
                Apellidos = "  Lógica de negocio  ",
                FechaNacimiento = new DateTime(2000, 5, 15),
                Empresa = "  Empresa de prueba  ",
                Cargo = "Desarrollador",
                Direccion = "Santo Domingo",
                EsFavorito = false,
                RutaFotografia = null
            };

            int idContacto = servicio.Insertar(contacto);

            Console.WriteLine(
                "Contacto insertado con el identificador: " +
                idContacto);

            Console.WriteLine(
                "Nombres normalizados: '" +
                contacto.Nombres +
                "'");
        }
    }
}
