using AQUA_CORE.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using MySql.Data.MySqlClient;

namespace AQUA_CORE.Servicios.Facturacion
{
    public interface IRepositorioCierreFijo
    {
       Task <bool> CierreFijos(string mes, int  anio);
    

    }

    public class RepositorioCierreFijo : IRepositorioCierreFijo
    {
        private readonly string connectionString;
        private readonly IRepositorioTarifa _repositorioTarifa;

        public RepositorioCierreFijo(IConfiguration configuration, IRepositorioTarifa repositorioTarifa)
        {
            connectionString = configuration.GetConnectionString("ConexionMySql");
            _repositorioTarifa = repositorioTarifa;
        }
        public async Task<bool> CierreFijos(string mes, int anio)
        {
            var listacuotafijas = await _repositorioTarifa.ObtenerListadoSolofijasVAsync();

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();
                using (var transaction = await connection.BeginTransactionAsync())
                {
                    try
                    {
                        
                            string insertQuery = @"
                                INSERT IGNORE  INTO  `aquacore_demo`.`estados`
                                (`Cuenta`,Nombre,`Comunidad`,`Colonia`,`Tarifa`,`An_per`,`Mes`,`Lectura_anterior`,`Lectura_actual`,
                                `Consumom3`,`SituacionPadron`,`SituacionHidrometro`,`SituacionMedicion`,`Monto`,`Id_tipouso`,`Medido`,`Alcantarillado`,
                                `Saneamiento`,`id_lecturista`,`latitud`,`longitud`,IDRegion, IDRuta) SELECT  cuenta,Nombre,Comunidad,NombreAsentamiento, Tarifa,@Anio,@Mes,0,0,0,'','','',
                                valorfijo(@Mes,IDTarifa),IdtipoUsuario,TipoTarifa, valoralcantarilladofijos(@Anio, IDTarifa) , valorsaneamientofijos(@Anio, IDTarifa), 0,
                                latitud,longitud,idregion,idruta from vusuario where TipoTarifa='Fijo'";


                            using (var cmd = new MySqlCommand(insertQuery, connection, (MySqlTransaction)transaction))
                            {
                                cmd.Parameters.AddWithValue("@Mes", mes);
                                cmd.Parameters.AddWithValue("@Anio", anio);
                                // Ajusta según tu modelo

                                await cmd.ExecuteNonQueryAsync();
                            }
                        

                        await transaction.CommitAsync();
                        return true;
                    }
                    catch (Exception ex)
                    {
                        await transaction.RollbackAsync();
                        // Puedes loguear el error si lo necesitas
                        return false;
                    }
                }
            }
        }

    }

}
