using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;

namespace AQUA_CORE.Models
{
    public class GenerarReportePDF
    {
        // Lista de elementos para seleccionar (puede ser algoritmos, rubros, etc.)
        public IEnumerable<SelectListItem> ItemsList { get; set; }

        // Elemento seleccionado
        public int selectedData { get; set; }

    }

    public class GenerarReporteExcel
    {
        // Lista de elementos para seleccionar (puede ser algoritmos, rubros, etc.)
        public IEnumerable<SelectListItem> ItemsList { get; set; }

        // Elemento seleccionado
        public int? selectedData { get; set; }

    }


}
