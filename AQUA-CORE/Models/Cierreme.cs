using System;
using System.Collections.Generic;

namespace AQUA_CORE.Models;

public partial class Cierreme
{
    public int Id { get; set; }

    public string? Mes { get; set; }

    public int? AnPer { get; set; }

    public int? TotaldeUsuariosenelpadron { get; set; }

    public int? Usuariosquepagaron { get; set; }

    public decimal? AguaActual { get; set; }

    public decimal? AguaAnteriores { get; set; }

    public decimal? AlcantaActual { get; set; }

    public decimal? AlcantaAnteriores { get; set; }

    public decimal? SaneamientoActual { get; set; }

    public decimal? SaneamientoAnteriores { get; set; }

    public decimal? RecargosActual { get; set; }

    public decimal? RecargosAnteriores { get; set; }

    public decimal? VirtualesActual { get; set; }

    public decimal? VirtualesAnteriores { get; set; }

    public decimal? IvaActual { get; set; }

    public decimal? IvaAnteriores { get; set; }

    public decimal? Multas { get; set; }

    public decimal? DerechosDrenaje { get; set; }

    public decimal? GastosEjecucion { get; set; }

    public int? NoOrdenes { get; set; }

    public int? OrdenesCanceladas { get; set; }

    public int? OrdenesEjecutadas { get; set; }

    public int? OrdenesDestiempo { get; set; }

    public int? ContratosElaborados { get; set; }

    public int? Factibilidaes { get; set; }

    public int? FactibilidaesContratadas { get; set; }

    public int? NoCortes { get; set; }

    public int? NoDeReconexiones { get; set; }

    public int? NoRecibos { get; set; }

    public int? RecibosCancelados { get; set; }

    public int? NoFacturas { get; set; }

    public int? FacturasCanceladas { get; set; }

    public int? LecturasTomadas { get; set; }

    public int? LecturasConsituacion { get; set; }

    public int? LecturasDelSistema { get; set; }

    public decimal? CarteraVencida { get; set; }

    public int? NoPagosEnLinea { get; set; }

    public decimal? PagosEnLinea { get; set; }

    public int? CambiosDeNombre { get; set; }

    public int? CambiosMedidor { get; set; }

    public int? CambiosTarifa { get; set; }

    public int? CambiosLectura { get; set; }

    public int? ConsumoMayoresA100 { get; set; }

    public int? ConsumoMayoresA1000 { get; set; }

    public int? TomasDomesticasFijas { get; set; }

    public int? TomasNoDomesticasFijas { get; set; }

    public int? TomasDomesticasMedidas { get; set; }

    public int? TomasNoDomesticasNomedidas { get; set; }

    public int? ConsumoDomestico050 { get; set; }

    public int? ConsumoDomestico50100 { get; set; }

    public int? ConsumoDomestico100 { get; set; }

    public int? ConsumoComercial050 { get; set; }

    public int? ConsumoComercial50100 { get; set; }

    public int? ConsumoComercial100 { get; set; }

    public int? ConsumoIndustrial050 { get; set; }

    public int? ConsumoIndustrial50100 { get; set; }

    public int? ConsumoIndustrial100 { get; set; }

    public int? ConsumoPublico050 { get; set; }

    public int? ConsumoPublico50100 { get; set; }

    public int? ConsumoPublico100 { get; set; }

    public decimal? MontoDomestico050 { get; set; }

    public decimal? MontoDomestico50100 { get; set; }

    public decimal? MontoDomestico100 { get; set; }

    public decimal? MontoComercial050 { get; set; }

    public decimal? MontoComercial50100 { get; set; }

    public decimal? MontoComercial100 { get; set; }

    public decimal? MontoIndustrial050 { get; set; }

    public decimal? MontoIndustrial50100 { get; set; }

    public decimal? MontoIndustrial100 { get; set; }

    public decimal? MontoPublico050 { get; set; }

    public decimal? MontoPublico50100 { get; set; }

    public decimal? MontoPublico100 { get; set; }
}
