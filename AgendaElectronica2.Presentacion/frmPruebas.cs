using AgendaElectronica2.AccesoDatos.Repositorios;
using AgendaElectronica2.Controladores;
using AgendaElectronica2.Entidades.DTOs;
using AgendaElectronica2.Entidades.Entidades;
using AgendaElectronica2.Entidades.Enums;
using AgendaElectronica2.LogicaNegocio.Servicios;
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
            ContactoRepositorio repositorio =
        new ContactoRepositorio();

            ContactoServicio servicio =
                new ContactoServicio(
                    repositorio);

            ContactoControlador controlador =
                new ContactoControlador(
                    servicio);

            Contacto contacto =
                new Contacto
                {
                    Nombres = "Juan",
                    Apellidos = "Pérez",
                    FechaNacimiento = new DateTime(1998, 5, 10),
                    Empresa = "ITLA",
                    Cargo = "Estudiante",
                    Direccion = "Santo Domingo",
                    EsFavorito = false,
                    RutaFotografia = null
                };

            int idContacto =
                controlador.Insertar(contacto);

            MessageBox.Show(
                $"Contacto insertado correctamente.\n\nId: {idContacto}");
        }
    }
}
