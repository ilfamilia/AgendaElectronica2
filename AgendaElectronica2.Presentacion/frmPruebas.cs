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
            TelefonoContactoRepositorio repositorio =
                new TelefonoContactoRepositorio();

            TelefonoContacto telefono =
                new TelefonoContacto
                {
                    IdContacto = 1,
                    Numero = "809-555-1234",
                    TipoTelefono =
                        TipoTelefono.Movil,
                    EsPrincipal = false
                };

            int idTelefono =
                repositorio.Insertar(telefono);
        }
    }
}
