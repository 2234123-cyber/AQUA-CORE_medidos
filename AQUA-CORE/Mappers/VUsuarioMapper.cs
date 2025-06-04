using System.Data;
using AQUA_CORE.Helpers;
using AQUA_CORE.Models;
using AQUA_CORE.Models.Padron;

namespace AQUA_CORE.Mappers
{
    public static class VUsuarioMapper
    {
        /// <summary>
        /// Mapea un IDataRecord (por ejemplo, un MySqlDataReader) a un objeto VUsuario,
        /// usando los métodos de extensión de DataReaderHelper para manejar valores nulos.
        /// </summary>
        public static VUsuario MapToVUsuario(this IDataRecord reader)
        {
            VUsuario usuario = new VUsuario();

            // Llaves y relaciones
            usuario.Cuenta = reader.GetIntOrDefault("cuenta");
            usuario.IDTarifa = reader.GetIntOrDefault("IDTarifa");
            usuario.Tarifa = reader.GetStringOrEmpty("Tarifa");
            usuario.TipoTarifa = reader.GetStringOrEmpty("TipoTarifa");

            // Datos de usuario
            usuario.IDUsuario = reader.GetIntOrDefault("IDUsuario");
            usuario.Nombre = reader.GetStringOrEmpty("Nombre");
            usuario.Direccion = reader.GetStringOrEmpty("Direccion");

            // Comunidad
            usuario.IDComunidad = reader.GetIntOrDefault("IDComunidad");
            usuario.Comunidad = reader.GetStringOrEmpty("Comunidad");

            // Estado Predio
            usuario.IDEstadoPredio = reader.GetIntOrDefault("IDEstadoPredio");
            usuario.EstadoPredio = reader.GetStringOrEmpty("EstadoPredio");

            // Tipo Usuario
            usuario.IDTipoUsuario = reader.GetIntOrDefault("IDTipoUsuario");
            usuario.TipoUsuario = reader.GetStringOrEmpty("TipoUsuario");

            // Tipo Contrato
            usuario.IDTipoContrato = reader.GetIntOrDefault("IDTipoContrato");
            usuario.TipoContrato = reader.GetStringOrEmpty("TipoContrato");

            // Referencias y fecha alta
            usuario.Referencias = reader.GetStringOrEmpty("Referencias");
            usuario.Fecha = reader.GetDateTimeOrDefault("Fecha");

            // Calle y dirección desglosada
            usuario.IDCalle = reader.GetIntOrDefault("IDcalle");
            usuario.Calle = reader.GetStringOrEmpty("Calle");
            usuario.NumExt = reader.GetStringOrEmpty("NumExt");
            usuario.NumInt = reader.GetStringOrEmpty("Numint");

            // Colonia
            usuario.IDColonia = reader.GetIntOrDefault("IDColonia");
            usuario.NombreAsentamiento = reader.GetStringOrEmpty("NombreAsentamiento");

            // Municipio
            usuario.IDMunicipio = reader.GetIntOrDefault("IDMunicipio");
            usuario.Municipio = reader.GetStringOrEmpty("Municipio");

            // Código postal y estado/pais
            // CP = reader.GetStringOrEmpty("CP");
            usuario.IDEstado = reader.GetIntOrDefault("IDEstado");
            usuario.Estado = reader.GetStringOrEmpty("Estado");
            usuario.IDPais = reader.GetIntOrDefault("IDPais");
            usuario.Pais = reader.GetStringOrEmpty("Pais");

            // Teléfonos y email/password
            usuario.Telefono = reader.GetStringOrEmpty("Telefono");
            usuario.Telefono2 = reader.GetStringOrEmpty("Telefono2");
            usuario.Email = reader.GetStringOrEmpty("email");
            usuario.Password = reader.GetStringOrEmpty("password");

            // Seguridad (pregunta y respuesta secreta)
            usuario.Pregsect = reader.GetStringOrEmpty("pregsect");
            usuario.Ressect = reader.GetStringOrEmpty("ressect");

            // Usuario del sistema
            //  IdUser = reader.GetIntOrDefault("idUser");
            usuario.Numlec = reader.GetIntOrDefault("numlec");

            // Giro
            usuario.IDGiro = reader.GetIntOrDefault("IDGiro");
            usuario.Giro = reader.GetStringOrEmpty("Giro");

            // Estado de toma
            usuario.IDEstadotoma = reader.GetIntOrDefault("IDEstadotoma");
            usuario.EstadoToma = reader.GetStringOrEmpty("EstadoToma");
            usuario.Colorestado = reader.GetStringOrEmpty("Colorestado");
            usuario.Mostrar = reader.GetBoolOrFalse("Mostrar");

            // Material de toma
            usuario.IDMattoma = reader.GetIntOrDefault("IDMattoma");
            usuario.Toma = reader.GetStringOrEmpty("Toma");

            // Fecha de alta (del usuario en el sistema)
            usuario.FechaAlta = reader.GetDateTimeOrDefault("fechaalta");

            // Coordenadas
            usuario.Latitud = reader.GetDecimalOrDefault("latitud");
            usuario.Longitud = reader.GetDecimalOrDefault("longitud");

            // Material de calle y banqueta
            usuario.IDMatcalle = reader.GetIntOrDefault("IDMatcalle");
            usuario.MatCalle = reader.GetStringOrEmpty("MatCalle");
            usuario.IDMatbanqueta = reader.GetIntOrDefault("IDMatbanqueta");
            usuario.Banqueta = reader.GetStringOrEmpty("Banqueta");

            // Total (campo “Total” de la vista)
            usuario.Total = reader.GetDecimalOrDefault("total");

            // Última lectura mediante la función ULTIMALECTURA()
            usuario.UltimaLectura = (int)reader.GetInt64(reader.GetOrdinal("UltimaLectura"));



            // Región y ruta
            usuario.IDRegion = reader.GetIntOrDefault("IDRegion");
            usuario.Region = reader.GetStringOrEmpty("Region");
            usuario.IDRuta = reader.GetIntOrDefault("IDRuta");
            usuario.Ruta = reader.GetStringOrEmpty("Ruta");

            // Manzana y lote
            usuario.Manzana = reader.GetIntOrDefault("Manzana");
            usuario.Lote = reader.GetIntOrDefault("Lote");

            // Ubicación adicional (si la vista la retorna)
            usuario.Ubicacion = reader.GetStringOrEmpty("Ubicacion");

            return usuario;
        }
    }
}
