using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AQUA_CORE.Models
{
    public class CDepartamentos
    {
        [Key]
        public int idDepartamento { get; set; }

        [Required(ErrorMessage = "El campo Nombre Departamento es requerido")]
        public string NombreDepartamento { get; set; }

        [Required(ErrorMessage = "El campo Responsable es requerido")]
        public string Responsable { get; set; }

        [Display(Name = "Clave Departamento")]

        [Required(ErrorMessage = "El campo Clave Departamento es requerido")]
        public string Clave_Departamento { get; set; }

        [Required(ErrorMessage = "El campo Activo es requerido")]
        public bool Activo { get; set; }

        [Required(ErrorMessage = "El campo Rol ID es requerido")]
        [Display(Name = "Nombre Rol")]
        public int Rol_ID { get; set; }

    }

    public class vista_departamentos
    {
        public int idDepartamento { get; set; }
        public string Nombre_Departamento { get; set; }
        public string Responsable { get; set; }
        public string Clave_Departamento { get; set; }
        public bool Activo { get; set; }
        public string Nombre_Rol { get; set; }
    }


}
