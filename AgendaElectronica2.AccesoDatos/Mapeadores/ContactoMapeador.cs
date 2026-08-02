using System;
using System.Data.SqlClient;
using AgendaElectronica2.Entidades.DTOs;
using AgendaElectronica2.Entidades.Entidades;

namespace AgendaElectronica2.AccesoDatos.Mapeadores
{
    public static class ContactoMapeador
    {
        public static Contacto MapearContacto(SqlDataReader lector)
        {
            return new Contacto
            {
                IdContacto = Convert.ToInt32(lector["IdContacto"]),
                Nombres = Convert.ToString(lector["Nombres"]),
                Apellidos = Convert.ToString(lector["Apellidos"]),

                FechaNacimiento = lector["FechaNacimiento"] == DBNull.Value
                    ? (DateTime?)null
                    : Convert.ToDateTime(lector["FechaNacimiento"]),

                Empresa = lector["Empresa"] == DBNull.Value
                    ? null
                    : Convert.ToString(lector["Empresa"]),

                Cargo = lector["Cargo"] == DBNull.Value
                    ? null
                    : Convert.ToString(lector["Cargo"]),

                Direccion = lector["Direccion"] == DBNull.Value
                    ? null
                    : Convert.ToString(lector["Direccion"]),

                EsFavorito = Convert.ToBoolean(lector["EsFavorito"]),

                RutaFotografia = lector["RutaFotografia"] == DBNull.Value
                    ? null
                    : Convert.ToString(lector["RutaFotografia"]),

                FechaCreacion = Convert.ToDateTime(lector["FechaCreacion"]),
                FechaModificacion = Convert.ToDateTime(lector["FechaModificacion"])
            };
        }

        public static ContactoResumenDto MapearResumen(SqlDataReader lector)
        {
            return new ContactoResumenDto
            {
                IdContacto = Convert.ToInt32(lector["IdContacto"]),
                Nombres = Convert.ToString(lector["Nombres"]),
                Apellidos = Convert.ToString(lector["Apellidos"]),
                NombreCompleto = Convert.ToString(lector["NombreCompleto"]),

                FechaNacimiento = lector["FechaNacimiento"] == DBNull.Value
                    ? (DateTime?)null
                    : Convert.ToDateTime(lector["FechaNacimiento"]),

                Empresa = lector["Empresa"] == DBNull.Value
                    ? null
                    : Convert.ToString(lector["Empresa"]),

                Cargo = lector["Cargo"] == DBNull.Value
                    ? null
                    : Convert.ToString(lector["Cargo"]),

                EsFavorito = Convert.ToBoolean(lector["EsFavorito"]),

                RutaFotografia = lector["RutaFotografia"] == DBNull.Value
                    ? null
                    : Convert.ToString(lector["RutaFotografia"]),

                TelefonoPrincipal = lector["TelefonoPrincipal"] == DBNull.Value
                    ? null
                    : Convert.ToString(lector["TelefonoPrincipal"]),

                CorreoPrincipal = lector["CorreoPrincipal"] == DBNull.Value
                    ? null
                    : Convert.ToString(lector["CorreoPrincipal"]),

                FechaCreacion = Convert.ToDateTime(lector["FechaCreacion"]),
                FechaModificacion = Convert.ToDateTime(lector["FechaModificacion"])
            };
        }

        public static ProximoCumpleanosDto MapearProximoCumpleanos(
            SqlDataReader lector)
        {
            return new ProximoCumpleanosDto
            {
                IdContacto = Convert.ToInt32(lector["IdContacto"]),
                Nombres = Convert.ToString(lector["Nombres"]),
                Apellidos = Convert.ToString(lector["Apellidos"]),
                NombreCompleto = Convert.ToString(lector["NombreCompleto"]),
                FechaNacimiento = Convert.ToDateTime(
                    lector["FechaNacimiento"]),
                FechaProximoCumpleanos = Convert.ToDateTime(
                    lector["FechaProximoCumpleanos"]),
                DiasRestantes = Convert.ToInt32(lector["DiasRestantes"]),

                TelefonoPrincipal = lector["TelefonoPrincipal"] == DBNull.Value
                    ? null
                    : Convert.ToString(lector["TelefonoPrincipal"]),

                CorreoPrincipal = lector["CorreoPrincipal"] == DBNull.Value
                    ? null
                    : Convert.ToString(lector["CorreoPrincipal"]),

                RutaFotografia = lector["RutaFotografia"] == DBNull.Value
                    ? null
                    : Convert.ToString(lector["RutaFotografia"])
            };
        }

        public static ContadoresContactoDto MapearContadores(
            SqlDataReader lector)
        {
            if (lector == null)
            {
                throw new ArgumentNullException(
                    nameof(lector));
            }

            return new ContadoresContactoDto
            {
                TotalContactos = Convert.ToInt64(
                    lector["TotalContactos"]),

                TotalFavoritos = Convert.ToInt64(
                    lector["TotalFavoritos"]),

                TotalCategorias = Convert.ToInt64(
                    lector["TotalCategorias"]),

                CumpleanosProximos = Convert.ToInt64(
                    lector["CumpleanosProximos"]),

                ContactosCreadosMesActual =
                    Convert.ToInt64(
                        lector["ContactosCreadosMesActual"])
            };
        }

        public static ActividadRecienteDto MapearActividadReciente(
            SqlDataReader lector)
        {
            if (lector == null)
            {
                throw new ArgumentNullException(
                    nameof(lector));
            }

            return new ActividadRecienteDto
            {
                IdContacto = Convert.ToInt32(
                    lector["IdContacto"]),

                Contacto = Convert.ToString(
                    lector["Contacto"]),

                Actividad = Convert.ToString(
                    lector["Actividad"]),

                Descripcion = Convert.ToString(
                    lector["Descripcion"]),

                Fecha = Convert.ToDateTime(
                    lector["Fecha"])
            };
        }
    }
}