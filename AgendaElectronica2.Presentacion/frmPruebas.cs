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
            NotaContactoRepositorio repositorio =
        new NotaContactoRepositorio();

            NotaContacto nota =
                new NotaContacto
                {
                    IdContacto = 1,
                    Titulo = "Prueba integral",
                    Contenido = "Contenido original de la nota."
                };

            // 1. Insertar
            int idNotaContacto =
                repositorio.Insertar(nota);

            // 2. Listar y comprobar inserción
            List<NotaContacto> notas =
                repositorio.ListarPorContacto(
                    nota.IdContacto);

            NotaContacto notaInsertada =
                notas.Find(
                    elemento =>
                        elemento.IdNotaContacto ==
                        idNotaContacto);

            if (notaInsertada == null)
            {
                MessageBox.Show(
                    "La nota no fue encontrada después de insertarla.");

                return;
            }

            // 3. Actualizar
            notaInsertada.Titulo =
                "Prueba integral actualizada";

            notaInsertada.Contenido =
                "Contenido actualizado de la nota.";

            repositorio.Actualizar(
                notaInsertada);

            // 4. Comprobar actualización
            notas =
                repositorio.ListarPorContacto(
                    nota.IdContacto);

            NotaContacto notaActualizada =
                notas.Find(
                    elemento =>
                        elemento.IdNotaContacto ==
                        idNotaContacto);

            if (notaActualizada == null)
            {
                MessageBox.Show(
                    "La nota no fue encontrada después de actualizarla.");

                return;
            }

            bool actualizacionCorrecta =
                notaActualizada.Titulo ==
                    "Prueba integral actualizada"
                &&
                notaActualizada.Contenido ==
                    "Contenido actualizado de la nota.";

            if (!actualizacionCorrecta)
            {
                MessageBox.Show(
                    "La nota fue encontrada, pero los datos no se actualizaron correctamente.");

                return;
            }

            // 5. Eliminar
            repositorio.Eliminar(
                idNotaContacto);

            // 6. Comprobar eliminación
            notas =
                repositorio.ListarPorContacto(
                    nota.IdContacto);

            NotaContacto notaEliminada =
                notas.Find(
                    elemento =>
                        elemento.IdNotaContacto ==
                        idNotaContacto);

            if (notaEliminada != null)
            {
                MessageBox.Show(
                    "La nota todavía existe después de eliminarla.");

                return;
            }

            MessageBox.Show(
                "Prueba completada correctamente.\n\n" +
                "Insertar: correcto\n" +
                "Listar: correcto\n" +
                "Actualizar: correcto\n" +
                "Eliminar: correcto");
        }
    }
}
