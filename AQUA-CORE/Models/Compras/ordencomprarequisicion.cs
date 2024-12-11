using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
namespace AQUA_CORE.Models.Compras
{
    public class ordencomprarequisicion
    {
        public int IDOrdenCompra { get; set; }
        public encordencompra OrdenCompra { get; set; }

        public int IDRequisicion { get; set; }
        public Encrequisicion Requisicion { get; set; }
    }


    public class ordencomprarecepcion
    {
        public int IDOrdenCompra { get; set; }
        public encordencompra OrdenCompra { get; set; }

        public int IDRecepcion { get; set; }
        public encrecepcion Recepcion { get; set; }
    }
}
