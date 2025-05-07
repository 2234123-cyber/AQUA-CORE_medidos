using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;

namespace AQUA_CORE.Models;

public partial class Ordenestrabajo
{
    public int id { get; set; }

    public int NoOrden { get; set; }

    public string? Nombree { get; set; }

    public string? Direccion { get; set; }

    public int? Cuenta { get; set; }

    public string? Colonia { get; set; }

    public string? Comunidad { get; set; }

    public string? Municipio { get; set; }

    public int id_brigada { get; set; }

    public string? Tarea { get; set; }

    public int? idProblema { get; set; }

    public int? id_fuente { get; set; }

    public int? id_ubmedidor { get; set; }

    public int? id_materialcalle { get; set; }

    public int? id_materialbanqueta { get; set; }

    public int? id_materialtoma { get; set; }

    public int? id_departamento { get; set; }

    public int? id_marcamedidor { get; set; }

    public int? id_automovil { get; set; }

    public string? ultFechapago { get; set; }

    public decimal? MontodeudaActual { get; set; }

    public string? Resultado { get; set; }

    public string? Observacion { get; set; }

    public DateTime? Fecha { get; set; }

    public DateTime? FechaEjecucion { get; set; }

    public bool? Esfactibilidad { get; set; }  // Cambiado de ulong? a bool?
    public string Status { get; set; }
    public decimal total { get; set; }
     
    public string Atendio { get; set; } 
    public int idempresa { get; set; } 

}
public partial class vordenestrabajo : Ordenestrabajo
{

    // Propiedades relacionadas con otras tablas
    public string? Brigada { get; set; }  // c_brigada.NOMBRE
    public string? Problema { get; set; }  // conceptos_ordenesservicio.Descripcion
   
    public string? Ubicacion_Medidor { get; set; }  // c_ub_medidor.descripcion
    public string? MaterialCalle { get; set; }  // materialcalle.material
    public string? Banqueta { get; set; }  // materialbanqueta.material
    public string? Toma { get; set; }  // materialtoma.material
    public string? Departamento { get; set; }  // c_departamentos.NombreDepartamento
    public string? Clave_Departamento { get; set; }  // c_departamentos.Clave_Departamento
    public string? MarcaMedidor { get; set; }  // c_marcasmedidor.descripcion
    public string? Fuente { get; set; }
    public string? Automovil { get; set; }
    public string? Siglas_Empresa { get; set; } //empresa.Siglas_Empresa


}
public class OrdenesFiltroViewModel
{
    public int? NoOrden { get; set; }
    public int? id_brigada { get; set; }
    public int? idProblema { get; set; }
    public int? id_departamento { get; set; }
    public int? id_automovil { get; set; }

    public string Status { get; set; }
    public DateTime? FechaInicio { get; set; }
    public DateTime? FechaFin { get; set; }

    public IEnumerable<vordenestrabajo> Ordenes { get; set; }

    public IEnumerable<SelectListItem> Brigadas { get; set; }
    public IEnumerable<SelectListItem> Problemas { get; set; }
    public IEnumerable<SelectListItem> Departamentos { get; set; }
    public IEnumerable<SelectListItem> Estatus { get; set; }
    public IEnumerable<SelectListItem> Automoviles { get; set; }

    //Paginación
    public int PaginaActual { get; set; } = 1;
    public int TotalPaginas { get; set; }
    public int RegistrosPorPagina { get; set; } = 50;



}
