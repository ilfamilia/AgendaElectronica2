using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using AgendaElectronica2.AccesoDatos.Repositorios;
using AgendaElectronica2.Controladores;
using AgendaElectronica2.LogicaNegocio.Servicios;

namespace AgendaElectronica2.Presentacion
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            ContactoRepositorio contactoRepositorio =
                new ContactoRepositorio();

            ContactoServicio contactoServicio =
                new ContactoServicio(
                    contactoRepositorio);

            ContactoControlador contactoControlador =
                new ContactoControlador(
                    contactoServicio);

            CategoriaRepositorio categoriaRepositorio =
                new CategoriaRepositorio();

            CategoriaServicio categoriaServicio =
                new CategoriaServicio(
                    categoriaRepositorio);

            CategoriaControlador categoriaControlador =
                new CategoriaControlador(
                    categoriaServicio);

            Application.Run(
                new frmPrincipal(
                    contactoControlador,
                    categoriaControlador));
        }
    }
}
