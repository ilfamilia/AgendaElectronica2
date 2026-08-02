using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using AgendaElectronica2.AccesoDatos.Conexion;
using AgendaElectronica2.AccesoDatos.Mapeadores;
using AgendaElectronica2.Entidades.DTOs;
using AgendaElectronica2.Entidades.Entidades;

namespace AgendaElectronica2.AccesoDatos.Repositorios
{
    public class ContactoRepositorio
    {
        private readonly ProveedorConexion proveedorConexion;

        public ContactoRepositorio()
            : this(new ProveedorConexion())
        {
        }

        public ContactoRepositorio(
            ProveedorConexion proveedorConexion)
        {
            if (proveedorConexion == null)
            {
                throw new ArgumentNullException(
                    nameof(proveedorConexion));
            }

            this.proveedorConexion = proveedorConexion;
        }

        public int Insertar(Contacto contacto)
        {
            if (contacto == null)
            {
                throw new ArgumentNullException(
                    nameof(contacto));
            }

            using (SqlConnection conexion =
                proveedorConexion.CrearConexion())
            {
                using (SqlCommand comando = new SqlCommand(
                    "dbo.sp_Contacto_Insertar",
                    conexion))
                {
                    comando.CommandType =
                        CommandType.StoredProcedure;

                    AgregarParametrosContacto(
                        comando,
                        contacto);

                    SqlParameter parametroIdContacto =
                        new SqlParameter(
                            "@IdContacto",
                            SqlDbType.Int);

                    parametroIdContacto.Direction =
                        ParameterDirection.Output;

                    comando.Parameters.Add(
                        parametroIdContacto);

                    conexion.Open();
                    comando.ExecuteNonQuery();

                    return Convert.ToInt32(
                        parametroIdContacto.Value);
                }
            }
        }

        public void Actualizar(Contacto contacto)
        {
            if (contacto == null)
            {
                throw new ArgumentNullException(
                    nameof(contacto));
            }

            using (SqlConnection conexion =
                proveedorConexion.CrearConexion())
            {
                using (SqlCommand comando = new SqlCommand(
                    "dbo.sp_Contacto_Actualizar",
                    conexion))
                {
                    comando.CommandType =
                        CommandType.StoredProcedure;

                    comando.Parameters.Add(
                        "@IdContacto",
                        SqlDbType.Int).Value =
                        contacto.IdContacto;

                    AgregarParametrosContacto(
                        comando,
                        contacto);

                    conexion.Open();
                    comando.ExecuteNonQuery();
                }
            }
        }

        public void Eliminar(int idContacto)
        {
            using (SqlConnection conexion =
                proveedorConexion.CrearConexion())
            {
                using (SqlCommand comando = new SqlCommand(
                    "dbo.sp_Contacto_Eliminar",
                    conexion))
                {
                    comando.CommandType =
                        CommandType.StoredProcedure;

                    comando.Parameters.Add(
                        "@IdContacto",
                        SqlDbType.Int).Value = idContacto;

                    conexion.Open();
                    comando.ExecuteNonQuery();
                }
            }
        }

        public ContactoDetalleDto ObtenerDetalle(int idContacto)
        {
            using (SqlConnection conexion =
                proveedorConexion.CrearConexion())
            {
                using (SqlCommand comando = new SqlCommand(
                    "dbo.sp_Contacto_ObtenerDetalle",
                    conexion))
                {
                    comando.CommandType =
                        CommandType.StoredProcedure;

                    comando.Parameters.Add(
                        "@IdContacto",
                        SqlDbType.Int).Value = idContacto;

                    conexion.Open();

                    using (SqlDataReader lector =
                        comando.ExecuteReader())
                    {
                        ContactoDetalleDto detalle =
                            new ContactoDetalleDto();

                        if (lector.Read())
                        {
                            detalle.Contacto =
                                ContactoMapeador.MapearContacto(
                                    lector);
                        }
                        else
                        {
                            return null;
                        }

                        if (lector.NextResult())
                        {
                            while (lector.Read())
                            {
                                detalle.Telefonos.Add(
                                    TelefonoContactoMapeador.Mapear(
                                        lector));
                            }
                        }

                        if (lector.NextResult())
                        {
                            while (lector.Read())
                            {
                                detalle.Correos.Add(
                                    CorreoContactoMapeador.Mapear(
                                        lector));
                            }
                        }

                        if (lector.NextResult())
                        {
                            while (lector.Read())
                            {
                                detalle.Categorias.Add(
                                    CategoriaAsignadaMapeador.Mapear(
                                        lector));
                            }
                        }

                        if (lector.NextResult())
                        {
                            while (lector.Read())
                            {
                                detalle.Notas.Add(
                                    NotaContactoMapeador.Mapear(
                                        lector));
                            }
                        }

                        return detalle;
                    }
                }
            }
        }

        public List<ContactoResumenDto> Listar(
            int? idCategoria = null,
            bool? soloFavoritos = null,
            string criterioOrden = "NombreAscendente")
        {
            using (SqlConnection conexion =
                proveedorConexion.CrearConexion())
            {
                using (SqlCommand comando = new SqlCommand(
                    "dbo.sp_Contacto_Listar",
                    conexion))
                {
                    comando.CommandType =
                        CommandType.StoredProcedure;

                    AgregarParametrosListado(
                        comando,
                        idCategoria,
                        soloFavoritos,
                        criterioOrden);

                    conexion.Open();

                    using (SqlDataReader lector =
                        comando.ExecuteReader())
                    {
                        List<ContactoResumenDto> contactos =
                            new List<ContactoResumenDto>();

                        while (lector.Read())
                        {
                            contactos.Add(
                                ContactoMapeador.MapearResumen(
                                    lector));
                        }

                        return contactos;
                    }
                }
            }
        }

        public List<ContactoResumenDto> Buscar(
            string textoBusqueda,
            int? idCategoria = null,
            bool? soloFavoritos = null,
            string criterioOrden = "NombreAscendente")
        {
            using (SqlConnection conexion =
                proveedorConexion.CrearConexion())
            {
                using (SqlCommand comando = new SqlCommand(
                    "dbo.sp_Contacto_Buscar",
                    conexion))
                {
                    comando.CommandType =
                        CommandType.StoredProcedure;

                    comando.Parameters.Add(
                        "@TextoBusqueda",
                        SqlDbType.NVarChar,
                        150).Value =
                        textoBusqueda ?? string.Empty;

                    AgregarParametrosListado(
                        comando,
                        idCategoria,
                        soloFavoritos,
                        criterioOrden);

                    conexion.Open();

                    using (SqlDataReader lector =
                        comando.ExecuteReader())
                    {
                        List<ContactoResumenDto> contactos =
                            new List<ContactoResumenDto>();

                        while (lector.Read())
                        {
                            contactos.Add(
                                ContactoMapeador.MapearResumen(
                                    lector));
                        }

                        return contactos;
                    }
                }
            }
        }

        public void CambiarFavorito(
            int idContacto,
            bool esFavorito)
        {
            using (SqlConnection conexion =
                proveedorConexion.CrearConexion())
            {
                using (SqlCommand comando = new SqlCommand(
                    "dbo.sp_Contacto_CambiarFavorito",
                    conexion))
                {
                    comando.CommandType =
                        CommandType.StoredProcedure;

                    comando.Parameters.Add(
                        "@IdContacto",
                        SqlDbType.Int).Value =
                        idContacto;

                    comando.Parameters.Add(
                        "@EsFavorito",
                        SqlDbType.Bit).Value =
                        esFavorito;

                    conexion.Open();

                    comando.ExecuteNonQuery();
                }
            }
        }

        public List<ProximoCumpleanosDto> ListarCumpleanosProximos(
            int cantidadDias = 30)
        {
            using (SqlConnection conexion =
                proveedorConexion.CrearConexion())
            {
                using (SqlCommand comando = new SqlCommand(
                    "dbo.sp_Contacto_ListarCumpleanosProximos",
                    conexion))
                {
                    comando.CommandType =
                        CommandType.StoredProcedure;

                    comando.Parameters.Add(
                        "@CantidadDias",
                        SqlDbType.Int).Value =
                        cantidadDias;

                    conexion.Open();

                    using (SqlDataReader lector =
                        comando.ExecuteReader())
                    {
                        List<ProximoCumpleanosDto> contactos =
                            new List<ProximoCumpleanosDto>();

                        while (lector.Read())
                        {
                            contactos.Add(
                                ContactoMapeador
                                    .MapearProximoCumpleanos(
                                        lector));
                        }

                        return contactos;
                    }
                }
            }
        }

        public ContadoresContactoDto ObtenerContadores()
        {
            using (SqlConnection conexion =
                proveedorConexion.CrearConexion())
            {
                using (SqlCommand comando = new SqlCommand(
                    "dbo.sp_Contacto_ObtenerContadores",
                    conexion))
                {
                    comando.CommandType =
                        CommandType.StoredProcedure;

                    conexion.Open();

                    using (SqlDataReader lector =
                        comando.ExecuteReader())
                    {
                        if (lector.Read())
                        {
                            return ContactoMapeador
                                .MapearContadores(lector);
                        }

                        return new ContadoresContactoDto();
                    }
                }
            }
        }

        public List<ActividadRecienteDto> ListarActividadReciente(
            int cantidadRegistros = 5)
        {
            using (SqlConnection conexion =
                proveedorConexion.CrearConexion())
            {
                using (SqlCommand comando = new SqlCommand(
                    "dbo.sp_Contacto_ListarActividadReciente",
                    conexion))
                {
                    comando.CommandType =
                        CommandType.StoredProcedure;

                    comando.Parameters.Add(
                        "@CantidadRegistros",
                        SqlDbType.Int).Value =
                        cantidadRegistros;

                    conexion.Open();

                    using (SqlDataReader lector =
                        comando.ExecuteReader())
                    {
                        List<ActividadRecienteDto> actividades =
                            new List<ActividadRecienteDto>();

                        while (lector.Read())
                        {
                            actividades.Add(
                                ContactoMapeador
                                    .MapearActividadReciente(
                                        lector));
                        }

                        return actividades;
                    }
                }
            }
        }

        private static void AgregarParametrosListado(
            SqlCommand comando,
            int? idCategoria,
            bool? soloFavoritos,
            string criterioOrden)
        {
            comando.Parameters.Add(
                "@IdCategoria",
                SqlDbType.Int).Value =
                idCategoria.HasValue
                    ? (object)idCategoria.Value
                    : DBNull.Value;

            comando.Parameters.Add(
                "@SoloFavoritos",
                SqlDbType.Bit).Value =
                soloFavoritos.HasValue
                    ? (object)soloFavoritos.Value
                    : DBNull.Value;

            comando.Parameters.Add(
                "@CriterioOrden",
                SqlDbType.NVarChar,
                30).Value =
                ObtenerValorCadena(criterioOrden);
        }

        private static void AgregarParametrosContacto(
            SqlCommand comando,
            Contacto contacto)
        {
            comando.Parameters.Add(
                "@Nombres",
                SqlDbType.NVarChar,
                80).Value =
                ObtenerValorCadena(contacto.Nombres);

            comando.Parameters.Add(
                "@Apellidos",
                SqlDbType.NVarChar,
                80).Value =
                ObtenerValorCadena(contacto.Apellidos);

            comando.Parameters.Add(
                "@FechaNacimiento",
                SqlDbType.Date).Value =
                contacto.FechaNacimiento.HasValue
                    ? (object)contacto
                        .FechaNacimiento.Value.Date
                    : DBNull.Value;

            comando.Parameters.Add(
                "@Empresa",
                SqlDbType.NVarChar,
                100).Value =
                ObtenerValorCadena(contacto.Empresa);

            comando.Parameters.Add(
                "@Cargo",
                SqlDbType.NVarChar,
                100).Value =
                ObtenerValorCadena(contacto.Cargo);

            comando.Parameters.Add(
                "@Direccion",
                SqlDbType.NVarChar,
                250).Value =
                ObtenerValorCadena(contacto.Direccion);

            comando.Parameters.Add(
                "@EsFavorito",
                SqlDbType.Bit).Value =
                contacto.EsFavorito;

            comando.Parameters.Add(
                "@RutaFotografia",
                SqlDbType.NVarChar,
                500).Value =
                ObtenerValorCadena(
                    contacto.RutaFotografia);
        }

        private static object ObtenerValorCadena(
            string valor)
        {
            return string.IsNullOrWhiteSpace(valor)
                ? (object)DBNull.Value
                : valor.Trim();
        }
    }
}