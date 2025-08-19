using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AQUA_CORE.Models.Facturacion
{
    [Table("cierremes")]
    public class CierreMes
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Mes { get; set; }

        [Required]
        public int Anio { get; set; }

        public int? TotaldeUsuariosenelpadron { get; set; } =0;
        public int? Usuariosquepagaron { get; set; } =0;

        public decimal? AguaActual { get; set; } =0;
        public decimal? AguaAnteriores { get; set; } =0;
        public decimal? AlcantaActual { get; set; } =0;
        public decimal? AlcantaAnteriores { get; set; } =0;
        public decimal? SaneamientoActual { get; set; } =0;
        public decimal? SaneamientoAnteriores { get; set; } =0;
        public decimal? RecargosActual { get; set; } =0;
        public decimal? RecargosAnteriores { get; set; } =0;
        public decimal? VirtualesActual { get; set; } =0;
        public decimal? VirtualesAnteriores { get; set; } =0;
        public decimal? IvaActual { get; set; } =0;
        public decimal? IvaAnteriores { get; set; } =0;
        public decimal? Multas { get; set; } =0;
        public decimal? DerechosDrenaje { get; set; } =0;
        public decimal? GastosEjecucion { get; set; } =0;

        public int? NoOrdenes { get; set; } =0;
        public int? OrdenesCanceladas { get; set; } =0;
        public int? OrdenesEjecutadas { get; set; } =0;
        public int? OrdenesDestiempo { get; set; } =0;
        public int? ContratosElaborados { get; set; } =0;
        public int? Factibilidaes { get; set; } =0;
        public int? FactibilidaesContratadas { get; set; } =0;
        public int? NoCortes { get; set; } =0;
        public int? NoDeReconexiones { get; set; } =0;
        public int? NoRecibos { get; set; } =0;
        public int? RecibosCancelados { get; set; } =0;
        public int? NoFacturas { get; set; } =0;
        public int? FacturasCanceladas { get; set; } =0;
        public int? LecturasTomadas { get; set; } =0;
        public int? LecturasConsituacion { get; set; } =0;
        public int? LecturasDelSistema { get; set; } =0;

        public decimal? CarteraVencida { get; set; } =0;
        public int? NoPagosEnLinea { get; set; } =0;
        public decimal? PagosEnLinea { get; set; } =0;

        public int? CambiosDeNombre { get; set; } =0;
        public int? CambiosMedidor { get; set; } =0;
        public int? CambiosTarifa { get; set; } =0;
        public int? CambiosLectura { get; set; } =0;

        public int? ConsumoMayoresA100 { get; set; } =0;
        public int? ConsumoMayoresA1000 { get; set; } =0;

        public int? TomasDomesticasFijas { get; set; } =0;
        public int? TomasNoDomesticasFijas { get; set; } =0;
        public int? TomasDomesticasMedidas { get; set; } =0;
        public int? TomasNoDomesticasNomedidas { get; set; } =0;

        public int? ConsumoDomestico050 { get; set; } =0;
        public int? ConsumoDomestico50100 { get; set; } =0;
        public int? ConsumoDomestico100 { get; set; } =0;
        public int? ConsumoComercial050 { get; set; } =0;
        public int? ConsumoComercial50100 { get; set; } =0;
        public int? ConsumoComercial100 { get; set; } =0;
        public int? ConsumoIndustrial050 { get; set; } =0;
        public int? ConsumoIndustrial50100 { get; set; } =0;
        public int? ConsumoIndustrial100 { get; set; } =0;
        public int? ConsumoPublico050 { get; set; } =0;
        public int? ConsumoPublico50100 { get; set; } =0;
        public int? ConsumoPublico100 { get; set; } =0;

        public decimal? MontoDomestico050 { get; set; } =0;
        public decimal? MontoDomestico50100 { get; set; } =0;
        public decimal? MontoDomestico100 { get; set; } =0;
        public decimal? MontoComercial050 { get; set; } =0;
        public decimal? MontoComercial50100 { get; set; } =0;
        public decimal? MontoComercial100 { get; set; } =0;
        public decimal? MontoIndustrial050 { get; set; } =0;
        public decimal? MontoIndustrial50100 { get; set; } =0;
        public decimal? MontoIndustrial100 { get; set; } =0;
        public decimal? MontoPublico050 { get; set; } =0;
        public decimal? MontoPublico50100 { get; set; } =0;
        public decimal? MontoPublico100 { get; set; } =0;

        public DateTime? FechaCierre { get; set; }

        [StringLength(50)]
        public string UsuarioCierre { get; set; } = "Sistema";

        public string Observaciones { get; set; } = "Cierre inicial automático";


    }


}
