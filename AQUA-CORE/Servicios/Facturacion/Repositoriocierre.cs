using AQUA_CORE.Helpers;
using AQUA_CORE.Models.Facturacion;

using Microsoft.Extensions.Configuration;
using MySqlConnector;



namespace AQUA_CORE.Servicios.Facturacion
{
    public interface IRepositorioCierres
    {
        Task CrearAsync(CierreMes cierre);
        Task<CierreMes> ObtenerPorIdAsync(int id);
        Task<IEnumerable<CierreMes>> ObtenerTodosAsync();
        Task ModificarAsync(CierreMes cierre);
        Task EliminarAsync(int id);
        Task<bool> ExisteCierreAsync(byte mes, int anio);
        Task<CierreMes> ObtenerPorMesAnioAsync(byte mes, int anio);
        Task<(byte Mes, int Anio)> ObtenerSiguienteMesAnioAsync();

        Task<List<string>> ValidarCierreAsync(string mes, int anio);
       
      
       
    }


    public class RepositorioCierres : IRepositorioCierres
        {
            private readonly string _connectionString;

            public RepositorioCierres(IConfiguration configuration)
            {
                _connectionString = configuration.GetConnectionString("ConexionMySql");
            }

        public async Task CrearAsync(CierreMes cierre)
        {
            using var connection = new MySqlConnection(_connectionString);
            await connection.OpenAsync();

                    string query = @"INSERT INTO cierremes
            (Mes, Anio, TotaldeUsuariosenelpadron, Usuariosquepagaron, AguaActual, AguaAnteriores, AlcantaActual, AlcantaAnteriores,
            SaneamientoActual, SaneamientoAnteriores, RecargosActual, RecargosAnteriores, VirtualesActual, VirtualesAnteriores,
            IvaActual, IvaAnteriores, Multas, DerechosDrenaje, GastosEjecucion, NoOrdenes, OrdenesCanceladas, OrdenesEjecutadas,
            OrdenesDestiempo, ContratosElaborados, Factibilidaes, FactibilidaesContratadas, NoCortes, NoDeReconexiones, NoRecibos,
            RecibosCancelados, NoFacturas, FacturasCanceladas, LecturasTomadas, LecturasConsituacion, LecturasDelSistema,
            CarteraVencida, NoPagosEnLinea, PagosEnLinea, CambiosDeNombre, CambiosMedidor, CambiosTarifa, CambiosLectura,
            ConsumoMayoresA100, ConsumoMayoresA1000, TomasDomesticasFijas, TomasNoDomesticasFijas, TomasDomesticasMedidas,
            TomasNoDomesticasNomedidas, ConsumoDomestico050, ConsumoDomestico50100, ConsumoDomestico100,
            ConsumoComercial050, ConsumoComercial50100, ConsumoComercial100, ConsumoIndustrial050, ConsumoIndustrial50100,
            ConsumoIndustrial100, ConsumoPublico050, ConsumoPublico50100, ConsumoPublico100,
            MontoDomestico050, MontoDomestico50100, MontoDomestico100, MontoComercial050, MontoComercial50100, MontoComercial100,
            MontoIndustrial050, MontoIndustrial50100, MontoIndustrial100, MontoPublico050, MontoPublico50100, MontoPublico100,
            UsuarioCierre, Observaciones, FechaCierre)
            VALUES
            (@Mes, @Anio, @TotaldeUsuariosenelpadron, @Usuariosquepagaron, @AguaActual, @AguaAnteriores, @AlcantaActual, @AlcantaAnteriores,
            @SaneamientoActual, @SaneamientoAnteriores, @RecargosActual, @RecargosAnteriores, @VirtualesActual, @VirtualesAnteriores,
            @IvaActual, @IvaAnteriores, @Multas, @DerechosDrenaje, @GastosEjecucion, @NoOrdenes, @OrdenesCanceladas, @OrdenesEjecutadas,
            @OrdenesDestiempo, @ContratosElaborados, @Factibilidaes, @FactibilidaesContratadas, @NoCortes, @NoDeReconexiones, @NoRecibos,
            @RecibosCancelados, @NoFacturas, @FacturasCanceladas, @LecturasTomadas, @LecturasConsituacion, @LecturasDelSistema,
            @CarteraVencida, @NoPagosEnLinea, @PagosEnLinea, @CambiosDeNombre, @CambiosMedidor, @CambiosTarifa, @CambiosLectura,
            @ConsumoMayoresA100, @ConsumoMayoresA1000, @TomasDomesticasFijas, @TomasNoDomesticasFijas, @TomasDomesticasMedidas,
            @TomasNoDomesticasNomedidas, @ConsumoDomestico050, @ConsumoDomestico50100, @ConsumoDomestico100,
            @ConsumoComercial050, @ConsumoComercial50100, @ConsumoComercial100, @ConsumoIndustrial050, @ConsumoIndustrial50100,
            @ConsumoIndustrial100, @ConsumoPublico050, @ConsumoPublico50100, @ConsumoPublico100,
            @MontoDomestico050, @MontoDomestico50100, @MontoDomestico100, @MontoComercial050, @MontoComercial50100, @MontoComercial100,
            @MontoIndustrial050, @MontoIndustrial50100, @MontoIndustrial100, @MontoPublico050, @MontoPublico50100, @MontoPublico100,
            @UsuarioCierre, @Observaciones, NOW());";

            using var command = new MySqlCommand(query, connection);

            // Parámetros obligatorios
            command.Parameters.AddWithValue("@Mes", cierre.Mes);
            command.Parameters.AddWithValue("@Anio", cierre.Anio);

            // Resto de parámetros opcionales
            var props = typeof(CierreMes).GetProperties();
            foreach (var prop in props)
            {
                if (prop.Name == "Id" || prop.Name == "Mes" || prop.Name == "Anio" || prop.Name == "FechaCierre") continue;
                var value = prop.GetValue(cierre) ?? DBNull.Value;
                command.Parameters.AddWithValue("@" + prop.Name, value);
            }

            await command.ExecuteNonQueryAsync();
        }


        public async Task<CierreMes> ObtenerPorIdAsync(int id)
            {
                CierreMes cierre = null;

                using var connection = new MySqlConnection(_connectionString);
                await connection.OpenAsync();

                string query = "SELECT * FROM cierremes WHERE Id = @Id";

                using var command = new MySqlCommand(query, connection);
                command.Parameters.AddWithValue("@Id", id);

                using var reader = await command.ExecuteReaderAsync();
                if (await reader.ReadAsync())
                {
                    return MapearCierreMes(reader);
                }

                return null;
                }

            public async Task<IEnumerable<CierreMes>> ObtenerTodosAsync()
            {
                var lista = new List<CierreMes>();

                using var connection = new MySqlConnection(_connectionString);
                await connection.OpenAsync();

                string query = "SELECT Id, Mes, Anio, TotaldeUsuariosenelpadron, Usuariosquepagaron, FechaCierre FROM cierremes ORDER BY Anio DESC, Mes DESC";

                using var command = new MySqlCommand(query, connection);
                using var reader = await command.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    var cierre = MapearCierreMes(reader);
                    lista.Add(cierre);
                }


            return lista;
            }

            public async Task ModificarAsync(CierreMes cierre)
            {
                using var connection = new MySqlConnection(_connectionString);
                await connection.OpenAsync();

                string query = @"UPDATE cierremes 
                SET TotaldeUsuariosenelpadron = @Total, Usuariosquepagaron = @Pagaron, Observaciones = @Obs 
                WHERE Id = @Id";

                using var command = new MySqlCommand(query, connection);
                command.Parameters.AddWithValue("@Id", cierre.Id);
                command.Parameters.AddWithValue("@Total", cierre.TotaldeUsuariosenelpadron);
                command.Parameters.AddWithValue("@Pagaron", cierre.Usuariosquepagaron);
                command.Parameters.AddWithValue("@Obs", cierre.Observaciones ?? "");

                await command.ExecuteNonQueryAsync();
            }

            public async Task EliminarAsync(int id)
            {
                using var connection = new MySqlConnection(_connectionString);
                await connection.OpenAsync();

                string query = "DELETE FROM cierremes WHERE Id = @Id";

                using var command = new MySqlCommand(query, connection);
                command.Parameters.AddWithValue("@Id", id);
                await command.ExecuteNonQueryAsync();
            }

        public async Task<bool> ExisteCierreAsync(byte mes, int anio)
        {
            using var connection = new MySqlConnection(_connectionString);
            await connection.OpenAsync();

            string query = "SELECT COUNT(*) FROM cierremes WHERE Mes = @Mes AND Anio = @Anio";

            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@Mes", mes);
            command.Parameters.AddWithValue("@Anio", anio);

            var count = Convert.ToInt32(await command.ExecuteScalarAsync());
            return count > 0;
        }

         public async Task<CierreMes> ObtenerPorMesAnioAsync(byte mes, int anio)
            {
                using var connection = new MySqlConnection(_connectionString);
                await connection.OpenAsync();

                string query = "SELECT * FROM cierremes WHERE Mes = @Mes AND Anio = @Anio LIMIT 1";

                using var command = new MySqlCommand(query, connection);
                command.Parameters.AddWithValue("@Mes", mes);
                command.Parameters.AddWithValue("@Anio", anio);

                using var reader = await command.ExecuteReaderAsync();
                if (await reader.ReadAsync())
                {
                    return MapearCierreMes(reader);
                }

                return null; // No se encontró el cierre
            }


        private CierreMes MapearCierreMes(MySqlDataReader reader)
        {
            return new CierreMes
            {
                Id = Convert.ToInt32(reader["Id"]),
                Mes = Convert.ToString(reader["Mes"]),
                Anio = Convert.ToInt32(reader["Anio"]),
                TotaldeUsuariosenelpadron = reader["TotaldeUsuariosenelpadron"] as int?,
                Usuariosquepagaron = reader["Usuariosquepagaron"] as int?,
                AguaActual = reader["AguaActual"] as decimal?,
                AguaAnteriores = reader["AguaAnteriores"] as decimal?,
                AlcantaActual = reader["AlcantaActual"] as decimal?,
                AlcantaAnteriores = reader["AlcantaAnteriores"] as decimal?,
                SaneamientoActual = reader["SaneamientoActual"] as decimal?,
                SaneamientoAnteriores = reader["SaneamientoAnteriores"] as decimal?,
                RecargosActual = reader["RecargosActual"] as decimal?,
                RecargosAnteriores = reader["RecargosAnteriores"] as decimal?,
                VirtualesActual = reader["VirtualesActual"] as decimal?,
                VirtualesAnteriores = reader["VirtualesAnteriores"] as decimal?,
                IvaActual = reader["IvaActual"] as decimal?,
                IvaAnteriores = reader["IvaAnteriores"] as decimal?,
                Multas = reader["Multas"] as decimal?,
                DerechosDrenaje = reader["DerechosDrenaje"] as decimal?,
                GastosEjecucion = reader["GastosEjecucion"] as decimal?,
                NoOrdenes = reader["NoOrdenes"] as int?,
                OrdenesCanceladas = reader["OrdenesCanceladas"] as int?,
                OrdenesEjecutadas = reader["OrdenesEjecutadas"] as int?,
                OrdenesDestiempo = reader["OrdenesDestiempo"] as int?,
                ContratosElaborados = reader["ContratosElaborados"] as int?,
                Factibilidaes = reader["Factibilidaes"] as int?,
                FactibilidaesContratadas = reader["FactibilidaesContratadas"] as int?,
                NoCortes = reader["NoCortes"] as int?,
                NoDeReconexiones = reader["NoDeReconexiones"] as int?,
                NoRecibos = reader["NoRecibos"] as int?,
                RecibosCancelados = reader["RecibosCancelados"] as int?,
                NoFacturas = reader["NoFacturas"] as int?,
                FacturasCanceladas = reader["FacturasCanceladas"] as int?,
                LecturasTomadas = reader["LecturasTomadas"] as int?,
                LecturasConsituacion = reader["LecturasConsituacion"] as int?,
                LecturasDelSistema = reader["LecturasDelSistema"] as int?,
                CarteraVencida = reader["CarteraVencida"] as decimal?,
                NoPagosEnLinea = reader["NoPagosEnLinea"] as int?,
                PagosEnLinea = reader["PagosEnLinea"] as decimal?,
                CambiosDeNombre = reader["CambiosDeNombre"] as int?,
                CambiosMedidor = reader["CambiosMedidor"] as int?,
                CambiosTarifa = reader["CambiosTarifa"] as int?,
                CambiosLectura = reader["CambiosLectura"] as int?,
                ConsumoMayoresA100 = reader["ConsumoMayoresA100"] as int?,
                ConsumoMayoresA1000 = reader["ConsumoMayoresA1000"] as int?,
                TomasDomesticasFijas = reader["TomasDomesticasFijas"] as int?,
                TomasNoDomesticasFijas = reader["TomasNoDomesticasFijas"] as int?,
                TomasDomesticasMedidas = reader["TomasDomesticasMedidas"] as int?,
                TomasNoDomesticasNomedidas = reader["TomasNoDomesticasNomedidas"] as int?,
                ConsumoDomestico050 = reader["ConsumoDomestico050"] as int?,
                ConsumoDomestico50100 = reader["ConsumoDomestico50100"] as int?,
                ConsumoDomestico100 = reader["ConsumoDomestico100"] as int?,
                ConsumoComercial050 = reader["ConsumoComercial050"] as int?,
                ConsumoComercial50100 = reader["ConsumoComercial50100"] as int?,
                ConsumoComercial100 = reader["ConsumoComercial100"] as int?,
                ConsumoIndustrial050 = reader["ConsumoIndustrial050"] as int?,
                ConsumoIndustrial50100 = reader["ConsumoIndustrial50100"] as int?,
                ConsumoIndustrial100 = reader["ConsumoIndustrial100"] as int?,
                ConsumoPublico050 = reader["ConsumoPublico050"] as int?,
                ConsumoPublico50100 = reader["ConsumoPublico50100"] as int?,
                ConsumoPublico100 = reader["ConsumoPublico100"] as int?,
                MontoDomestico050 = reader["MontoDomestico050"] as decimal?,
                MontoDomestico50100 = reader["MontoDomestico50100"] as decimal?,
                MontoDomestico100 = reader["MontoDomestico100"] as decimal?,
                MontoComercial050 = reader["MontoComercial050"] as decimal?,
                MontoComercial50100 = reader["MontoComercial50100"] as decimal?,
                MontoComercial100 = reader["MontoComercial100"] as decimal?,
                MontoIndustrial050 = reader["MontoIndustrial050"] as decimal?,
                MontoIndustrial50100 = reader["MontoIndustrial50100"] as decimal?,
                MontoIndustrial100 = reader["MontoIndustrial100"] as decimal?,
                MontoPublico050 = reader["MontoPublico050"] as decimal?,
                MontoPublico50100 = reader["MontoPublico50100"] as decimal?,
                MontoPublico100 = reader["MontoPublico100"] as decimal?,
                FechaCierre = reader["FechaCierre"] as DateTime?,
                UsuarioCierre = reader["UsuarioCierre"] as string,
                Observaciones = reader["Observaciones"] as string
            };
        }


        public async Task<(byte Mes, int Anio)> ObtenerSiguienteMesAnioAsync()
            {
                using var connection = new MySqlConnection(_connectionString);
                await connection.OpenAsync();

                string query = "SELECT Mes, Anio FROM cierremes ORDER BY Anio DESC, FIELD(Mes, 'ENE','FEB','MAR','ABR','MAY','JUN','JUL','AGO','SEP','OCT','NOV','DIC') DESC LIMIT 1";

                using var command = new MySqlCommand(query, connection);
                using var reader = await command.ExecuteReaderAsync();

                byte siguienteMes = (byte)DateTime.Now.Month;
                int siguienteAnio = DateTime.Now.Year;

                if (await reader.ReadAsync())
                {
                    string ultimoMesTexto = Convert.ToString(reader["Mes"]);
                    int ultimoAnio = Convert.ToInt32(reader["Anio"]);

                    try
                    {
                        byte mesNum = MesHelper.ObtenerNumeroMes(ultimoMesTexto);

                        if (mesNum == 12)
                        {
                            siguienteMes = 1;
                            siguienteAnio = ultimoAnio + 1;
                        }
                        else
                        {
                            siguienteMes = (byte)(mesNum + 1);
                            siguienteAnio = ultimoAnio;
                        }
                    }
                    catch
                    {
                        // Si el mes no es válido, por precaución usamos el mes actual
                        siguienteMes = (byte)DateTime.Now.Month;
                        siguienteAnio = DateTime.Now.Year;
                    }
                }

                return (siguienteMes, siguienteAnio);
            }
        public async Task<List<string>> ValidarCierreAsync(string mes, int anio)
        {
            var errores = new List<string>();

            if (await YaExisteCierreAsync(mes, anio))
                errores.Add($"⚠ Ya existe un cierre registrado para {mes}-{anio}.");

            var cuentasSinTarifa = await ObtenerUsuariosSinTarifaAsync();
            if (cuentasSinTarifa.Any())
            {
                string listado = string.Join(", ", cuentasSinTarifa.Take(10)) + (cuentasSinTarifa.Count > 10 ? "..." : "");
                errores.Add($"❌ Hay {cuentasSinTarifa.Count} usuarios sin tarifa asignada. Ejemplos: {listado}");
            }

            if (!await HayCuotasAsignadasAsync(anio))
                errores.Add($"❌ No hay cuotas fijas asignadas para el año {anio}.");

            var erroresLecturas = await ValidarLecturasCompletasAsync(mes, anio);
            errores.AddRange(erroresLecturas);

            return errores;
        }


        private async Task<bool> YaExisteCierreAsync(string mes, int anio)
        {
            using var connection = new MySqlConnection(_connectionString);
            await connection.OpenAsync();

            string query = "SELECT COUNT(*) FROM cierremes WHERE Mes = @Mes AND Anio = @Anio";
            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@Mes", mes);
            command.Parameters.AddWithValue("@Anio", anio);

            var count = Convert.ToInt32(await command.ExecuteScalarAsync());
            return count > 0;
        }

      
       

        private async Task<bool> HayUsuariosActivosAsync()
        {
            using var connection = new MySqlConnection(_connectionString);
            await connection.OpenAsync();

            string query = "SELECT COUNT(*) FROM usuario WHERE estado = 'ACTIVO'";
            using var command = new MySqlCommand(query, connection);

            var count = Convert.ToInt32(await command.ExecuteScalarAsync());
            return count > 0;
        }

        private async Task<List<string>> ValidarLecturasCompletasAsync(string mes, int anio)
        {
            var errores = new List<string>();

            using var connection = new MySqlConnection(_connectionString);
            await connection.OpenAsync();

            // Total esperado por región y ruta
            var usuariosQuery = @"
        SELECT idregion, idruta, Cuantos 
        FROM vusuariomedidos;
    ";

            var lecturasQuery = @"
        SELECT IDRegion AS idregion, idruta AS idruta, COUNT(*) AS LecturasTomadas
        FROM lecturas
        WHERE Mes = @Mes AND an_per = @Anio
        GROUP BY IDRegion, IDRuta;
    ";

            var usuariosDict = new Dictionary<(int idregion, int idruta), int>();
            var lecturasDict = new Dictionary<(int idregion, int idruta), int>();

            using var cmdUsuarios = new MySqlCommand(usuariosQuery, connection);
            using var readerUsuarios = await cmdUsuarios.ExecuteReaderAsync();
            while (await readerUsuarios.ReadAsync())
            {
                var key = (
                    Convert.ToInt32(readerUsuarios["idregion"]),
                    Convert.ToInt32(readerUsuarios["idruta"])
                );
                usuariosDict[key] = Convert.ToInt32(readerUsuarios["Cuantos"]);
            }

            await readerUsuarios.CloseAsync();

            using var cmdLecturas = new MySqlCommand(lecturasQuery, connection);
            cmdLecturas.Parameters.AddWithValue("@Mes", mes);
            cmdLecturas.Parameters.AddWithValue("@Anio", anio);

            using var readerLecturas = await cmdLecturas.ExecuteReaderAsync();
            while (await readerLecturas.ReadAsync())
            {
                var key = (
                    Convert.ToInt32(readerLecturas["idregion"]),
                    Convert.ToInt32(readerLecturas["idruta"])
                );
                lecturasDict[key] = Convert.ToInt32(readerLecturas["LecturasTomadas"]);
            }

            // Comparar
            foreach (var key in usuariosDict.Keys)
            {
                usuariosDict.TryGetValue(key, out var esperadas);
                lecturasDict.TryGetValue(key, out var tomadas);

                if (esperadas != tomadas)
                {
                    errores.Add($"Ruta {key.idruta} en Región {key.idregion} tiene {tomadas} lecturas, se esperaban {esperadas}.");
                }
            }

            return errores;
        }

        private async Task<bool> HayCuotasAsignadasAsync(int anio)
        {
            using var connection = new MySqlConnection(_connectionString);
            await connection.OpenAsync();

            string query = "SELECT COUNT(*) FROM cuotas_fijas WHERE periodo = @Anio";

            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@Anio", anio);

            var count = Convert.ToInt32(await command.ExecuteScalarAsync());
            return count > 0;
        }

        private async Task<List<int>> ObtenerUsuariosSinTarifaAsync()
        {
            var cuentasSinTarifa = new List<int>();

            using var connection = new MySqlConnection(_connectionString);
            await connection.OpenAsync();

            string query = "SELECT cuenta FROM usuario WHERE IDTarifa IS NULL OR IDTarifa = 0";

            using var command = new MySqlCommand(query, connection);
            using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                cuentasSinTarifa.Add(reader.GetInt32("cuenta"));
            }

            return cuentasSinTarifa;
        }




    }


}
