using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;


namespace AQUA_CORE.Models;

public partial class EstadosToma
{
    [Required(ErrorMessage = "El campo ID Estado es requerido")]
    public int Clave { get; set; }

    [Required(ErrorMessage = "El campo Descripción es requerido")]
    public string Descripcion { get; set; }

    [Required(ErrorMessage = "El campo Descripción es requerido")]
    public string C_Fondo { get; set; }

    [Required(ErrorMessage = "El campo Descripción es requerido")]
    public bool Mostrar { get; set; }

}
