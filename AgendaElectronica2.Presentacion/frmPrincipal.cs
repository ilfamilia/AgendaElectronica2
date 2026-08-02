using AgendaElectronica2.Controladores;
using AgendaElectronica2.Entidades.DTOs;
using AgendaElectronica2.Presentacion.Controles;
using AgendaElectronica2.Presentacion.Estilos;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AgendaElectronica2.Presentacion
{
    public partial class frmPrincipal : Form
    {

        private readonly ContactoControlador
            contactoControlador;

        private readonly CategoriaControlador
            categoriaControlador;

        private bool mostrandoSoloFavoritos;

        public frmPrincipal(
            ContactoControlador contactoControlador,
            CategoriaControlador categoriaControlador)
        {
            InitializeComponent();

            if (contactoControlador == null)
            {
                throw new ArgumentNullException(
                    nameof(contactoControlador));
            }

            if (categoriaControlador == null)
            {
                throw new ArgumentNullException(
                    nameof(categoriaControlador));
            }

            this.contactoControlador =
                contactoControlador;

            this.categoriaControlador =
                categoriaControlador;

            AplicarEstilos();

            MostrarVistaInicio();

            ActualizarIconoMaximizar();
        }

        [DllImport("user32.dll")]
        private static extern bool ReleaseCapture();

        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(
            IntPtr hWnd,
            int msg,
            int wParam,
            int lParam);

        [StructLayout(LayoutKind.Sequential)]
        private struct POINT
        {
            public int X;
            public int Y;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct MINMAXINFO
        {
            public POINT ptReserved;
            public POINT ptMaxSize;
            public POINT ptMaxPosition;
            public POINT ptMinTrackSize;
            public POINT ptMaxTrackSize;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct RECT
        {
            public int Left;
            public int Top;
            public int Right;
            public int Bottom;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct MONITORINFO
        {
            public int cbSize;
            public RECT rcMonitor;
            public RECT rcWork;
            public int dwFlags;
        }

        [DllImport("user32.dll")]
        private static extern IntPtr MonitorFromWindow(
            IntPtr hWnd,
            uint dwFlags);

        [DllImport("user32.dll")]
        private static extern bool GetMonitorInfo(
            IntPtr hMonitor,
            ref MONITORINFO lpmi);

        private void picMinimizar_Click(
            object sender,
            EventArgs e)
        {
            WindowState =
                FormWindowState.Minimized;
        }

        private void picMaximizar_Click(
            object sender,
            EventArgs e)
        {
            if (WindowState ==
                FormWindowState.Maximized)
            {
                WindowState =
                    FormWindowState.Normal;
            }
            else
            {
                WindowState =
                    FormWindowState.Maximized;
            }
        }

        private void picCerrar_Click(
            object sender,
            EventArgs e)
        {
            Close();
        }

        private void frmPrincipal_SizeChanged(
            object sender,
            EventArgs e)
        {
            ActualizarIconoMaximizar();
        }

        private void pnlBotonVentana_MouseEnter(
            object sender,
            EventArgs e)
        {
            Panel panel =
                sender as Panel;

            if (panel != null)
            {
                panel.BackColor =
                    PaletaColores.TurquesaClaro;
            }
        }

        private void pnlBotonVentana_MouseLeave(
            object sender,
            EventArgs e)
        {
            Panel panel =
                sender as Panel;

            if (panel != null)
            {
                panel.BackColor =
                    PaletaColores.TurquesaOscuroPlus;
            }
        }

        private void pnlCerrar_MouseEnter(
            object sender,
            EventArgs e)
        {
            pnlCerrar.BackColor =
                PaletaColores.Terracota;
        }

        private void picMinimizar_MouseEnter(
            object sender,
            EventArgs e)
        {
            pnlMinimizar.BackColor =
                PaletaColores.TurquesaClaro;
        }

        private void picMinimizar_MouseLeave(
            object sender,
            EventArgs e)
        {
            pnlMinimizar.BackColor =
                PaletaColores.TurquesaOscuroPlus;
        }

        private void picMaximizar_MouseEnter(
            object sender,
            EventArgs e)
        {
            pnlMaximizar.BackColor =
                PaletaColores.TurquesaClaro;
        }

        private void picMaximizar_MouseLeave(
            object sender,
            EventArgs e)
        {
            pnlMaximizar.BackColor =
                PaletaColores.TurquesaOscuroPlus;
        }

        private void picCerrar_MouseEnter(
            object sender,
            EventArgs e)
        {
            pnlCerrar.BackColor =
                PaletaColores.Terracota;
        }

        private void picCerrar_MouseLeave(
            object sender,
            EventArgs e)
        {
            pnlCerrar.BackColor =
                PaletaColores.TurquesaOscuroPlus;
        }

        private void pnlBarraSuperior_MouseDown(
            object sender,
            MouseEventArgs e)
        {
            if (e.Button ==
                    MouseButtons.Left &&
                e.Clicks == 1)
            {
                ReleaseCapture();

                SendMessage(
                    Handle,
                    0xA1,
                    0x2,
                    0);
            }
        }

        private void pnlBarraSuperior_MouseDoubleClick(
            object sender,
            MouseEventArgs e)
        {
            if (e.Button !=
                MouseButtons.Left)
            {
                return;
            }

            if (WindowState ==
                FormWindowState.Maximized)
            {
                WindowState =
                    FormWindowState.Normal;
            }
            else
            {
                WindowState =
                    FormWindowState.Maximized;
            }
        }

        private void dgvActividadReciente_SelectionChanged(
            object sender,
            EventArgs e)
        {
            dgvActividadReciente.ClearSelection();
        }

        private void opcionMenu_MouseEnter(
            object sender,
            EventArgs e)
        {
            Control control =
                sender as Control;

            if (control == null)
            {
                return;
            }

            Panel panelOpcion =
                control as Panel ??
                control.Parent as Panel;

            if (panelOpcion != null)
            {
                panelOpcion.BackColor =
                    PaletaColores.TurquesaClaro;
            }
        }

        private void opcionMenu_MouseLeave(
            object sender,
            EventArgs e)
        {
            Control control =
                sender as Control;

            if (control == null)
            {
                return;
            }

            Panel panelOpcion =
                control as Panel ??
                control.Parent as Panel;

            if (panelOpcion != null)
            {
                panelOpcion.BackColor =
                    PaletaColores.TurquesaOscuro;
            }
        }

        private void opcionContactos_Click(
            object sender,
            EventArgs e)
        {
            MostrarVistaContactos();
        }

        private void opcionFavoritos_Click(
            object sender,
            EventArgs e)
        {
            MostrarVistaFavoritos();
        }

        private void opcionAgregarContacto_Click(
            object sender,
            EventArgs e)
        {
            using (frmContacto formulario =
                new frmContacto(
                    contactoControlador,
                    categoriaControlador))
            {
                if (formulario.ShowDialog() ==
                    DialogResult.OK)
                {
                    if (mostrandoSoloFavoritos)
                    {
                        CargarTarjetasFavoritos();
                    }
                    else
                    {
                        CargarTarjetasContactos();
                    }
                }
            }
        }

        private void opcionInicio_Click(
            object sender,
            EventArgs e)
        {
            MostrarVistaInicio();
        }

        private void opcionCategorias_Click(
            object sender,
            EventArgs e)
        {
            MostrarVistaCategorias();
        }

        private void btnNuevoContacto_Click(
    object sender,
    EventArgs e)
        {
            using (frmContacto formulario =
                new frmContacto(
                    contactoControlador,
                    categoriaControlador))
            {
                if (formulario.ShowDialog() ==
                    DialogResult.OK)
                {
                    if (mostrandoSoloFavoritos)
                    {
                        CargarTarjetasFavoritos();
                    }
                    else
                    {
                        CargarTarjetasContactos();
                    }
                }
            }
        }

        private void btnBuscarContacto_Click(
            object sender,
            EventArgs e)
        {
            BuscarContactos();
        }

        private void btnBusquedaRapida_Click(
            object sender,
            EventArgs e)
        {
            EjecutarBusquedaRapida();
        }

        private void txtBusquedaRapida_KeyDown(
            object sender,
            KeyEventArgs e)
        {
            if (e.KeyCode !=
                Keys.Enter)
            {
                return;
            }

            EjecutarBusquedaRapida();

            e.SuppressKeyPress =
                true;
        }

        private void dgvContactos_CellDoubleClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            ModificarContactoSeleccionado();
        }

        private void MostrarVistaContactos()
        {
            pnlVistaInicio.Visible =
                false;

            pnlVistaContactos.Visible =
                true;

            pnlVistaContactos.BringToFront();

            lblTituloSeccion.Text =
                "Contactos";

            lblDescripcionSeccion.Text =
                "Administra los contactos registrados";

            mostrandoSoloFavoritos =
                false;

            txtBuscarContacto.Clear();

            CargarTarjetasContactos();
        }

        private void MostrarVistaFavoritos()
        {
            pnlVistaInicio.Visible =
                false;

            pnlVistaContactos.Visible =
                true;

            pnlVistaContactos.BringToFront();

            lblTituloSeccion.Text =
                "Favoritos";

            lblDescripcionSeccion.Text =
                "Contactos marcados como favoritos";

            mostrandoSoloFavoritos =
                true;

            txtBuscarContacto.Clear();

            CargarTarjetasFavoritos();
        }

        private void MostrarVistaCategorias()
        {
            pnlVistaInicio.Visible =
                false;

            pnlVistaContactos.Visible =
                false;

            pnlVistaCategorias.Visible =
                true;

            pnlVistaCategorias.BringToFront();

            lblTituloSeccion.Text =
                "Categorías";

            lblDescripcionSeccion.Text =
                "Administra las categorías de tus contactos";

            CargarTarjetasCategorias();
        }

        private void txtBuscarContacto_KeyDown(
            object sender,
            KeyEventArgs e)
        {
            if (e.KeyCode ==
                Keys.Enter)
            {
                BuscarContactos();

                e.SuppressKeyPress =
                    true;
            }
        }

        private void txtBuscarContacto_TextChanged(
            object sender,
            EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(
                txtBuscarContacto.Text))
            {
                return;
            }

            if (mostrandoSoloFavoritos)
            {
                CargarTarjetasFavoritos();
            }
            else
            {
                CargarTarjetasContactos();
            }
        }

        private void btnEliminarContacto_Click(
            object sender,
            EventArgs e)
        {
            EliminarContactoSeleccionado();
        }

        private void btnModificarContacto_Click(
            object sender,
            EventArgs e)
        {
            ModificarContactoSeleccionado();
        }

        private void btnNuevaCategoria_Click(
            object sender,
            EventArgs e)
        {
            using (frmCategoria formulario =
                new frmCategoria(
                    categoriaControlador))
            {
                if (formulario.ShowDialog() ==
                    DialogResult.OK)
                {
                    CargarTarjetasCategorias();
                }
            }
        }

        private void MostrarVistaInicio()
        {
            pnlVistaContactos.Visible =
                false;

            pnlVistaInicio.Visible =
                true;

            pnlVistaInicio.BringToFront();

            lblTituloSeccion.Text =
                "Inicio";

            lblDescripcionSeccion.Text =
                "Resumen general de tu agenda electrónica";

            txtBusquedaRapida.Clear();

            CargarContadoresDashboard();

            CargarActividadReciente();
        }

        private void CargarContadoresDashboard()
        {
            try
            {
                ContadoresContactoDto contadores =
                    contactoControlador.ObtenerContadores();

                lblCantidadContactos.Text =
                    contadores.TotalContactos
                        .ToString();

                lblCantidadFavoritos.Text =
                    contadores.TotalFavoritos
                        .ToString();

                lblCantidadCategorias.Text =
                    contadores.TotalCategorias
                        .ToString();

                lblCantidadProximosCumpleanos.Text =
                    contadores.CumpleanosProximos
                        .ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "No se pudieron cargar los contadores",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void CargarActividadReciente()
        {
            try
            {
                List<ActividadRecienteDto> actividades =
                    contactoControlador
                        .ListarActividadReciente();

                dgvActividadReciente.DataSource =
                    null;

                dgvActividadReciente.DataSource =
                    actividades;

                colFechaActividad.DefaultCellStyle
                    .Format = "dd/MM/yyyy";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "No se pudo cargar la actividad reciente",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void AplicarEstilos()
        {
            BackColor =
                PaletaColores.CremaClaro;

            pnlBarraSuperior.BackColor =
                PaletaColores.TurquesaOscuroPlus;

            pnlMenuLateral.BackColor =
                PaletaColores.TurquesaOscuro;

            pnlContenido.BackColor =
                Color.White;

            lblSubtituloMenu.ForeColor =
                PaletaColores.CremaClaro;

            lblTituloSeccion.ForeColor =
                PaletaColores.TurquesaOscuro;

            lblCantidadContactos.ForeColor =
                PaletaColores.TurquesaOscuro;

            lblCantidadFavoritos.ForeColor =
                PaletaColores.AmarilloDorado;

            lblCantidadCategorias.ForeColor =
                PaletaColores.TurquesaClaro;

            lblCantidadProximosCumpleanos.ForeColor =
                PaletaColores.Terracota;

            picMinimizar.Image =
                Iconos.Minimizar;

            picMaximizar.Image =
                Iconos.Maximizar;

            picCerrar.Image =
                Iconos.Cerrar;

            picLogoMenu.Image =
                Iconos.Contacto;

            picInicio.Image =
                Iconos.Inicio;

            picContactos.Image =
                Iconos.Contacto;

            picFavoritos.Image =
                Iconos.Favorito;

            picCategorias.Image =
                Iconos.Categoria;

            picAgregarContacto.Image =
                Iconos.AgregarContacto;

            picConfiguracion.Image =
                Iconos.Configuracion;

            picTarjetaContactos.Image =
                Iconos.ContactoGris;

            picTarjetaFavoritos.Image =
                Iconos.FavoritoGris;

            picTarjetaCategorias.Image =
                Iconos.CategoriaGris;

            picTarjetaProximosCumpleanos.Image =
                Iconos.CumpleAnoPastelGris;

            lblActividadReciente.ForeColor =
                PaletaColores.TurquesaOscuro;

            dgvActividadReciente.BorderStyle =
                BorderStyle.None;

            dgvActividadReciente.EnableHeadersVisualStyles =
                false;

            dgvActividadReciente.ColumnHeadersDefaultCellStyle
                .BackColor =
                    PaletaColores.TurquesaOscuro;

            dgvActividadReciente.ColumnHeadersDefaultCellStyle
                .ForeColor =
                    Color.White;

            dgvActividadReciente.AutoGenerateColumns = false;

            dgvActividadReciente.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode
                    .DisableResizing;

            dgvActividadReciente.ColumnHeadersHeight = 38;

            dgvActividadReciente.DefaultCellStyle
                .SelectionBackColor =
                    PaletaColores.CremaClaro;

            dgvActividadReciente.DefaultCellStyle
                .SelectionForeColor =
                    Color.Black;

            dgvActividadReciente.DefaultCellStyle
                .BackColor =
                    Color.White;

            dgvActividadReciente.DefaultCellStyle
                .ForeColor =
                    Color.DimGray;

            dgvActividadReciente.DefaultCellStyle
                .Font =
                    new Font(
                        "Segoe UI",
                        9.5F,
                        FontStyle.Regular);

            dgvActividadReciente.ColumnHeadersDefaultCellStyle
                .Font =
                    new Font(
                        "Segoe UI",
                        9.5F,
                        FontStyle.Bold);

            dgvActividadReciente.CellBorderStyle =
                DataGridViewCellBorderStyle.SingleHorizontal;

            dgvActividadReciente.GridColor =
                PaletaColores.CremaClaro;

            dgvActividadReciente.ReadOnly =
                true;

            dgvActividadReciente.MultiSelect =
                false;

            dgvActividadReciente.RowHeadersVisible =
                false;

            dgvActividadReciente.AllowUserToAddRows =
                false;

            dgvActividadReciente.AllowUserToDeleteRows =
                false;

            dgvActividadReciente.AllowUserToResizeRows =
                false;

            dgvActividadReciente.AllowUserToResizeColumns =
                false;

            dgvActividadReciente.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            colNombreContacto.FillWeight = 30;

            colTipoActividad.FillWeight = 15;

            colDescripcionActividad.FillWeight = 40;

            colFechaActividad.FillWeight = 15;

            lblBusquedaRapida.ForeColor =
                PaletaColores.TurquesaOscuro;

            btnBusquedaRapida.BackColor =
                PaletaColores.TurquesaOscuro;

            btnBusquedaRapida.ForeColor =
                Color.White;

            btnBusquedaRapida.FlatAppearance.BorderSize =
                0;

            btnBuscarContacto.BackColor =
                PaletaColores.TurquesaOscuro;

            btnBuscarContacto.ForeColor =
                Color.White;

            btnBuscarContacto.FlatAppearance.BorderSize =
                0;

            btnNuevoContacto.BackColor =
                PaletaColores.AmarilloDorado;

            btnNuevoContacto.ForeColor =
                Color.White;

            btnNuevoContacto.FlatAppearance.BorderSize =
                0;

            dgvContactos.AutoGenerateColumns = false;

            dgvContactos.EnableHeadersVisualStyles =
                false;

            dgvContactos.ColumnHeadersDefaultCellStyle.BackColor =
                PaletaColores.TurquesaOscuro;

            dgvContactos.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;

            dgvContactos.ColumnHeadersDefaultCellStyle.Font =
                new Font(
                    "Segoe UI",
                    9.5F,
                    FontStyle.Bold);

            dgvContactos.DefaultCellStyle.Font =
                new Font(
                    "Segoe UI",
                    9.5F,
                    FontStyle.Regular);

            dgvContactos.DefaultCellStyle.ForeColor =
                Color.DimGray;

            dgvContactos.DefaultCellStyle.SelectionBackColor =
                PaletaColores.CremaClaro;

            dgvContactos.DefaultCellStyle.SelectionForeColor =
                Color.Black;

            dgvContactos.ColumnHeadersHeight =
                38;

            dgvContactos.RowTemplate.Height =
                38;

            dgvContactos.CellBorderStyle =
                DataGridViewCellBorderStyle.SingleHorizontal;

            dgvContactos.GridColor =
                PaletaColores.CremaClaro;

            btnEliminarContacto.BackColor =
                PaletaColores.Terracota;

            btnEliminarContacto.ForeColor =
                Color.White;

            btnEliminarContacto.FlatAppearance.BorderSize =
                0;

            btnModificarContacto.BackColor =
                PaletaColores.TurquesaClaro;

            btnModificarContacto.ForeColor =
                Color.White;

            btnModificarContacto.FlatAppearance.BorderSize =
                0;

            flpContactos.BackColor =
                Color.White;

            btnNuevaCategoria.BackColor =
                PaletaColores.AmarilloDorado;

            btnNuevaCategoria.ForeColor =
                Color.White;

            btnNuevaCategoria.FlatAppearance.BorderSize =
                0;
        }

        private void ActualizarIconoMaximizar()
        {
            if (WindowState ==
                FormWindowState.Maximized)
            {
                picMaximizar.Image =
                    Iconos.Restaurar;
            }
            else
            {
                picMaximizar.Image =
                    Iconos.Maximizar;
            }
        }

        private void CargarContactos()
        {
            try
            {
                dgvContactos.DataSource =
                    contactoControlador.Listar();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "No se pudieron cargar los contactos",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void BuscarContactos()
        {
            try
            {
                string textoBusqueda =
                    txtBuscarContacto.Text.Trim();

                if (string.IsNullOrWhiteSpace(
                    textoBusqueda))
                {
                    if (mostrandoSoloFavoritos)
                    {
                        CargarTarjetasFavoritos();
                    }
                    else
                    {
                        CargarTarjetasContactos();
                    }

                    return;
                }

                flpContactos.SuspendLayout();

                flpContactos.Controls.Clear();

                var contactos =
                    contactoControlador.Buscar(
                    textoBusqueda);

                if (mostrandoSoloFavoritos)
                {
                    contactos =
                        contactos
                            .Where(
                                contacto =>
                                    contacto.EsFavorito)
                            .ToList();
                }

                if (contactos.Count == 0)
                {
                    Label lblSinResultados =
                        new Label();

                    lblSinResultados.AutoSize =
                        true;

                    lblSinResultados.Font =
                        new Font(
                            "Segoe UI",
                            11F,
                            FontStyle.Regular);

                    lblSinResultados.ForeColor =
                        Color.DimGray;

                    lblSinResultados.Margin =
                        new Padding(
                            20);

                    lblSinResultados.Text =
                        mostrandoSoloFavoritos
                            ? "No se encontraron contactos favoritos con ese criterio."
                            : "No se encontraron contactos con ese criterio.";

                    flpContactos.Controls.Add(
                        lblSinResultados);

                    return;
                }

                foreach (var contacto in contactos)
                {
                    ucTarjetaContacto tarjeta =
                        new ucTarjetaContacto();

                    tarjeta.IdContacto =
                        contacto.IdContacto;

                    tarjeta.NombreCompleto =
                        contacto.NombreCompleto;

                    tarjeta.Telefono =
                        contacto.TelefonoPrincipal;

                    tarjeta.Correo =
                        contacto.CorreoPrincipal;

                    tarjeta.EmpresaCargo =
                        contacto.Empresa;

                    tarjeta.EsFavorito =
                        contacto.EsFavorito;

                    tarjeta.ModificarClick +=
                        Tarjeta_ModificarClick;

                    tarjeta.EliminarClick +=
                        Tarjeta_EliminarClick;

                    tarjeta.FavoritoClick +=
                        Tarjeta_FavoritoClick;

                    flpContactos.Controls.Add(
                        tarjeta);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "No se pudieron buscar los contactos",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                flpContactos.ResumeLayout();
            }
        }

        private void EjecutarBusquedaRapida()
        {
            string textoBusqueda =
                txtBusquedaRapida.Text.Trim();

            MostrarVistaContactos();

            txtBuscarContacto.Text =
                textoBusqueda;

            if (!string.IsNullOrWhiteSpace(
                textoBusqueda))
            {
                BuscarContactos();
            }
        }

        private void ModificarContactoSeleccionado()
        {
            if (dgvContactos.CurrentRow == null)
            {
                MessageBox.Show(
                    "Selecciona un contacto para modificar.",
                    "Contacto no seleccionado",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return;
            }

            object valorId =
                dgvContactos.CurrentRow.Cells[
                    "colIdContacto"].Value;

            if (valorId == null ||
                valorId == DBNull.Value)
            {
                MessageBox.Show(
                    "No se pudo obtener el contacto seleccionado.",
                    "Dato no disponible",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            int idContacto =
                Convert.ToInt32(
                    valorId);

            using (frmContacto formulario =
                    new frmContacto(
                        contactoControlador,
                        categoriaControlador,
                        idContacto)) 
            { 
                if (formulario.ShowDialog() ==
                    DialogResult.OK)
                {
                    CargarContactos();
                }
            }
        }

        private void EliminarContactoSeleccionado()
        {
            if (dgvContactos.CurrentRow == null)
            {
                MessageBox.Show(
                    "Selecciona un contacto para eliminar.",
                    "Contacto no seleccionado",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return;
            }

            object valorId =
                dgvContactos.CurrentRow.Cells[
                    "colIdContacto"].Value;

            if (valorId == null ||
                valorId == DBNull.Value)
            {
                MessageBox.Show(
                    "No se pudo obtener el contacto seleccionado.",
                    "Dato no disponible",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            int idContacto =
                Convert.ToInt32(
                    valorId);

            DialogResult respuesta =
                MessageBox.Show(
                    "¿Seguro que deseas eliminar el contacto seleccionado?",
                    "Confirmar eliminación",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

            if (respuesta != DialogResult.Yes)
            {
                return;
            }

            try
            {
                contactoControlador.Eliminar(
                    idContacto);

                MessageBox.Show(
                    "El contacto se eliminó correctamente.",
                    "Contacto eliminado",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                CargarContactos();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "No se pudo eliminar el contacto",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void CargarTarjetasContactos()
        {
            try
            {
                flpContactos.SuspendLayout();

                flpContactos.Controls.Clear();

                var contactos =
                    contactoControlador.Listar();

                if (contactos.Count == 0)
                {
                    Label lblSinContactos =
                        new Label();

                    lblSinContactos.AutoSize =
                        true;

                    lblSinContactos.Font =
                        new Font(
                            "Segoe UI",
                            11F,
                            FontStyle.Regular);

                    lblSinContactos.ForeColor =
                        Color.DimGray;

                    lblSinContactos.Margin =
                        new Padding(
                            20);

                    lblSinContactos.Text =
                        "Todavía no tienes contactos registrados.";

                    flpContactos.Controls.Add(
                        lblSinContactos);

                    return;
                }

                foreach (var contacto in contactos)
                {
                    ucTarjetaContacto tarjeta =
                        new ucTarjetaContacto();

                    tarjeta.IdContacto =
                        contacto.IdContacto;

                    tarjeta.NombreCompleto =
                        contacto.NombreCompleto;

                    tarjeta.Telefono =
                        contacto.TelefonoPrincipal;

                    tarjeta.Correo =
                        contacto.CorreoPrincipal;

                    tarjeta.EmpresaCargo =
                        contacto.Empresa;

                    tarjeta.EsFavorito =
                        contacto.EsFavorito;

                    tarjeta.ModificarClick +=
                        Tarjeta_ModificarClick;

                    tarjeta.EliminarClick +=
                        Tarjeta_EliminarClick;

                    tarjeta.FavoritoClick +=
                        Tarjeta_FavoritoClick;

                    flpContactos.Controls.Add(
                        tarjeta);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "No se pudieron cargar los contactos",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                flpContactos.ResumeLayout();
            }
        }

        private void CargarTarjetasCategorias()
        {
            try
            {
                flpCategorias.SuspendLayout();

                flpCategorias.Controls.Clear();

                var categorias =
                    categoriaControlador.Listar();

                if (categorias.Count == 0)
                {
                    Label lblSinCategorias =
                        new Label();

                    lblSinCategorias.AutoSize =
                        true;

                    lblSinCategorias.Font =
                        new Font(
                            "Segoe UI",
                            11F,
                            FontStyle.Regular);

                    lblSinCategorias.ForeColor =
                        Color.DimGray;

                    lblSinCategorias.Margin =
                        new Padding(
                            20);

                    lblSinCategorias.Text =
                        "Todavía no tienes categorías registradas.";

                    flpCategorias.Controls.Add(
                        lblSinCategorias);

                    return;
                }

                foreach (var categoria in categorias)
                {
                    ucTarjetaCategoria tarjeta =
                        new ucTarjetaCategoria();

                    tarjeta.IdCategoria =
                        categoria.IdCategoria;

                    tarjeta.NombreCategoria =
                        categoria.Nombre;

                    tarjeta.DescripcionCategoria =
                        categoria.Descripcion;

                    tarjeta.ColorHexadecimal =
                        categoria.ColorHexadecimal;

                    tarjeta.CantidadContactos =
                        categoria.CantidadContactos;

                    tarjeta.ModificarClick +=
                        TarjetaCategoria_ModificarClick;

                    tarjeta.EliminarClick +=
                        TarjetaCategoria_EliminarClick;

                    flpCategorias.Controls.Add(
                        tarjeta);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "No se pudieron cargar las categorías",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                flpCategorias.ResumeLayout();
            }
        }

        private void TarjetaCategoria_ModificarClick(
            object sender,
            EventArgs e)
        {
            ucTarjetaCategoria tarjeta =
                sender as ucTarjetaCategoria;

            if (tarjeta == null)
            {
                return;
            }

            using (frmCategoria formulario =
                new frmCategoria(
                    categoriaControlador,
                    tarjeta.IdCategoria))
            {
                if (formulario.ShowDialog() ==
                    DialogResult.OK)
                {
                    CargarTarjetasCategorias();
                }
            }
        }

        private void TarjetaCategoria_EliminarClick(
            object sender,
            EventArgs e)
        {
            ucTarjetaCategoria tarjeta =
                sender as ucTarjetaCategoria;

            if (tarjeta == null)
            {
                return;
            }

            DialogResult respuesta =
                MessageBox.Show(
                    "¿Seguro que deseas eliminar esta categoría?",
                    "Confirmar eliminación",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

            if (respuesta !=
                DialogResult.Yes)
            {
                return;
            }

            try
            {
                categoriaControlador.Eliminar(
                    tarjeta.IdCategoria);

                MessageBox.Show(
                    "La categoría se eliminó correctamente.",
                    "Categoría eliminada",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                CargarTarjetasCategorias();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "No se pudo eliminar la categoría",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void CargarTarjetasFavoritos()
        {
            try
            {
                flpContactos.SuspendLayout();

                flpContactos.Controls.Clear();

                var contactos =
                    contactoControlador.Listar()
                        .Where(
                            contacto =>
                                contacto.EsFavorito)
                                    .ToList();

                if (contactos.Count == 0)
                {
                    Label lblSinFavoritos =
                        new Label();

                    lblSinFavoritos.AutoSize =
                        true;

                    lblSinFavoritos.Font =
                        new Font(
                            "Segoe UI",
                            11F,
                            FontStyle.Regular);

                    lblSinFavoritos.ForeColor =
                        Color.DimGray;

                    lblSinFavoritos.Margin =
                        new Padding(
                            20);

                    lblSinFavoritos.Text =
                        "Todavía no tienes contactos marcados como favoritos.";

                    flpContactos.Controls.Add(
                        lblSinFavoritos);

                    return;
                }

                foreach (var contacto in contactos)
                {
                    ucTarjetaContacto tarjeta =
                        new ucTarjetaContacto();

                    tarjeta.IdContacto =
                        contacto.IdContacto;

                    tarjeta.NombreCompleto =
                        contacto.NombreCompleto;

                    tarjeta.Telefono =
                        contacto.TelefonoPrincipal;

                    tarjeta.Correo =
                        contacto.CorreoPrincipal;

                    tarjeta.EmpresaCargo =
                        contacto.Empresa;

                    tarjeta.EsFavorito =
                        contacto.EsFavorito;

                    tarjeta.ModificarClick +=
                        Tarjeta_ModificarClick;

                    tarjeta.EliminarClick +=
                        Tarjeta_EliminarClick;

                    tarjeta.FavoritoClick +=
                        Tarjeta_FavoritoClick;

                    flpContactos.Controls.Add(
                        tarjeta);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "No se pudieron cargar los favoritos",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                flpContactos.ResumeLayout();
            }
        }

        private void Tarjeta_ModificarClick(
            object sender,
            EventArgs e)
        {
            ucTarjetaContacto tarjeta =
                sender as ucTarjetaContacto;

            if (tarjeta == null)
            {
                return;
            }

            using (frmContacto formulario =
                new frmContacto(
                    contactoControlador,
                    categoriaControlador,
                    tarjeta.IdContacto))
            {
                if (formulario.ShowDialog() ==
                    DialogResult.OK)
                {
                    if (mostrandoSoloFavoritos)
                    {
                        CargarTarjetasFavoritos();
                    }
                    else
                    {
                        CargarTarjetasContactos();
                    }
                }
            }
        }

        private void Tarjeta_EliminarClick(
    object sender,
    EventArgs e)
        {
            ucTarjetaContacto tarjeta =
                sender as ucTarjetaContacto;

            if (tarjeta == null)
            {
                return;
            }

            DialogResult respuesta =
                MessageBox.Show(
                    "¿Seguro que deseas eliminar este contacto?",
                    "Confirmar eliminación",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

            if (respuesta !=
                DialogResult.Yes)
            {
                return;
            }

            try
            {
                contactoControlador.Eliminar(
                    tarjeta.IdContacto);

                MessageBox.Show(
                    "El contacto se eliminó correctamente.",
                    "Contacto eliminado",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                if (mostrandoSoloFavoritos)
                {
                    CargarTarjetasFavoritos();
                }
                else
                {
                    CargarTarjetasContactos();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "No se pudo eliminar el contacto",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void Tarjeta_FavoritoClick(
            object sender,
            EventArgs e)
        {
            ucTarjetaContacto tarjeta =
                sender as ucTarjetaContacto;

            if (tarjeta == null)
            {
                return;
            }

            bool nuevoEstadoFavorito =
                !tarjeta.EsFavorito;

            try
            {
                contactoControlador.CambiarFavorito(
                    tarjeta.IdContacto,
                    nuevoEstadoFavorito);

                tarjeta.EsFavorito =
                    nuevoEstadoFavorito;

                if (mostrandoSoloFavoritos)
                {
                    CargarTarjetasFavoritos();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "No se pudo actualizar el favorito",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        protected override void WndProc(
            ref Message mensaje)
        {
            const int WM_GETMINMAXINFO = 0x0024;

            if (mensaje.Msg == WM_GETMINMAXINFO)
            {
                AjustarTamanoMaximo(
                    mensaje.HWnd,
                    mensaje.LParam);
            }

            base.WndProc(
                ref mensaje);
        }

        private void AjustarTamanoMaximo(
            IntPtr identificadorVentana,
            IntPtr lParam)
        {
            const uint MONITOR_DEFAULTTONEAREST = 0x00000002;

            IntPtr monitor =
                MonitorFromWindow(
                    identificadorVentana,
                    MONITOR_DEFAULTTONEAREST);

            if (monitor == IntPtr.Zero)
            {
                return;
            }

            MONITORINFO informacionMonitor =
                new MONITORINFO();

            informacionMonitor.cbSize =
                Marshal.SizeOf(
                    typeof(MONITORINFO));

            GetMonitorInfo(
                monitor,
                ref informacionMonitor);

            RECT areaTrabajo =
                informacionMonitor.rcWork;

            MINMAXINFO informacion =
                (MINMAXINFO)Marshal.PtrToStructure(
                    lParam,
                    typeof(MINMAXINFO));

            informacion.ptMaxPosition.X =
                areaTrabajo.Left;

            informacion.ptMaxPosition.Y =
                areaTrabajo.Top;

            informacion.ptMaxSize.X =
                areaTrabajo.Right -
                areaTrabajo.Left;

            informacion.ptMaxSize.Y =
                areaTrabajo.Bottom -
                areaTrabajo.Top;

            Marshal.StructureToPtr(
                informacion,
                lParam,
                true);
        }
    }
}
