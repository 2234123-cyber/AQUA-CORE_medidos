using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;


namespace AQUA_CORE.ViewsModels.caja
{


    public class CajaViewModel
    {
        // Datos del Cliente
        public string CuentaCliente { get; set; }
        public string Nombre { get; set; }
        public string RFC { get; set; }
        public string Direccion { get; set; }
        public string UltimoPago { get; set; }
        public string Tarifa { get; set; }
        public string TipoDescuento { get; set; }
        public decimal Credito {  get; set; }

        // Lista de Conceptos a Pagar
        public List<ConceptoViewModel> Conceptos { get; set; }

        // Cobrar Consumo
        public bool CobrarConsumo { get; set; }

        // Información del Pago
        [DataType(DataType.Date)]
        public DateTime FechaPagar { get; set; }

        public string Observaciones { get; set; }

        // Totales
        public decimal Subtotal { get; set; }
        public decimal Descuento { get; set; }
        public decimal IVA { get; set; }
        public decimal Total { get; set; }

        // Métodos de Pago
        public bool EsFactura { get; set; }
        public bool EsRecibo { get; set; }

        public CajaViewModel()
        {
            Conceptos = new List<ConceptoViewModel>();
        }
    }

    public class ConceptoViewModel
    {
        public int Cantidad { get; set; }
        public string Concepto { get; set; }
        public decimal PrecioUnitario { get; set; }

        public decimal Descuento { get; set; }
        public decimal Importe => Cantidad * PrecioUnitario;
    }
}


