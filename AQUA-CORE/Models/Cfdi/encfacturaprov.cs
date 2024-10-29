using AQUA_CORE.Controllers;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AQUA_CORE.Models.Cfdi
{

    public class encfacturaprov
    {

        [Key]
        public int ID { get; set; }

        public int IDProveedor { get; set; }

        public int NoRecepcion { get; set; }

        public DateTime Fecha { get; set; }

        public DateTime FechaRevision { get; set; }
        public DateTime FechaVencimiento { get; set; }


        public string Serie { get; set; }

        public String Numero { get; set; }


        public string Nombre_Proveedor { get; set; }

        public decimal Subtotal { get; set; }

        public decimal IVA { get; set; }

        public decimal Total { get; set; }

        [Required(ErrorMessage = "La factura requiere un UUID")]
        public string UUID { get; set; }

        public string RutaXML { get; set; }

        public string RutaPDF { get; set; }

        public decimal TC { get; set; }

        public int IDMoneda { get; set; }

        //public virtual c_Moneda c_Moneda { get; set; }

        public string Moneda { get; set; }

        public string Metododepago { get; set; }

        public string Estado { get; set; }

        public bool pagada { get; set; }


        public string Formadepago { get; set; }

        public bool ConPagos { get; set; }


    }

    


    [Table("vencfacturaprovsaldo")]
    public class VEncFacturaProvSaldo
    {

        [Key]
        public int ID { get; set; }

        public int IDProveedor { get; set; }



        public int NoRecepcion { get; set; }

        public DateTime Fecha { get; set; }

        public DateTime FechaRevision { get; set; }
        public DateTime FechaVencimiento { get; set; }


        public string Serie { get; set; }

        public String Numero { get; set; }


        public string Nombre_Proveedor { get; set; }

        public decimal Subtotal { get; set; }

        public decimal IVA { get; set; }

        public decimal Total { get; set; }

        [Required(ErrorMessage = "La factura requiere un UUID")]
        public string UUID { get; set; }

        public string RutaXML { get; set; }

        public string RutaPDF { get; set; }

        public decimal TC { get; set; }

        public int IDMoneda { get; set; }

        //public virtual c_Moneda c_Moneda { get; set; }

        public string Moneda { get; set; }

        public string Metododepago { get; set; }

        public string Estado { get; set; }

        public bool pagada { get; set; }


        public string Formadepago { get; set; }

        public bool ConPagos { get; set; }
        private decimal? _importep { get; set; }

        private decimal? _importesi { get; set; }


        public decimal? ImportePagado
        {
            get
            {
                if (_importep == null)
                { return -1; }

                else
                {
                    return _importep;
                }
            }
            set
            {
                if ((value == null))
                {
                    _importep = -1;
                }
                else
                {
                    _importep = value;
                }
            }
        }
        public decimal? ImporteSaldoInsoluto
        {
            get
            {
                if (_importesi == null)
                { return -1; }

                else
                {
                    return _importesi;
                }
            }
            set
            {
                if ((value == null))
                {
                    _importesi = -1;
                }
                else
                {
                    _importesi = value;
                }
            }
        }
        public string Descripcion { get; set; }
        public string NoDocumento { get; set; }
    }



    // Ruta: Models/ClsDatoString.cs (o donde prefieras organizarla)
    public class ClsDatoString
    {
        public string Dato { get; set; }
    }


    public class contratovsfactura
    {
        public int IDFactura { get; set; }
        public int IDContrato { get; set; }
        public int IDProveedor { get; set; }
    }

    public class FacturaLicitacion
    {
        public int IDFactura { get; set; }
        public int IDLicitacion { get; set; }
        public int IDProveedor { get; set; }
    }


   
}