using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;


namespace AQUA_CORE.Models;

public partial class CGiro
{
    [Required(ErrorMessage = "El campo Clave Región es requerido")]
    public int IDCodGir { get; set; }

   

    [Required(ErrorMessage = "El campo Código de Giro es requerido")]
    public string codgir { get; set; } = null!;

    [Required(ErrorMessage = "El campo Descripción es requerido")]
    public string Descripcion { get; set; } = null!;

}
public partial class VCGiro: CGiro
{
    private Int64? n_Usuario;

    public Int64 N_Usuarios
    {
        get
        {
            // Si n_Usuario es nulo o menor que 0, retornar 0
            return n_Usuario.HasValue && n_Usuario >= 0 ? n_Usuario.Value : 0;
        }
        set
        {
            // Asignar el valor proporcionado
            n_Usuario = value;
        }
    }
}

