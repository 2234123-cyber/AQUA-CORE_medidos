using System.ComponentModel.DataAnnotations;

namespace AQUA_CORE.Models.ordenes
{
    public class conceptos_ordenesservicio
    {
        public int ID { get; set; }
        public string Descripcion { get; set; }
        public int IDDepartamento { get; set; }
        public int IDDireccion { get; set; }
        public int Dias_normal { get; set; }
        public int Dias_urgue { get; set; }
        public bool EN_WEB { get; set; }
        public int IDUsuario { get; set; }

        public string IDUser { get; set; }
    }

   
        public class VConceptoOrdenesServicio
        {
            [Key]
            public int ConceptoID { get; set; }

            [Required]
            [StringLength(255)]
            public string ConceptoDescripcion { get; set; }

            [StringLength(255)]
            public string DepartamentoNombre { get; set; }

            [StringLength(255)]
            public string DepartamentoResponsable { get; set; }

            [StringLength(50)]
            public string DepartamentoClave { get; set; }

            [StringLength(255)]
            public string DireccionNombre { get; set; }

            [StringLength(255)]
            public string DireccionResponsable { get; set; }

            public int DiasNormales { get; set; }

            public int DiasUrgentes { get; set; }

            public bool DisponibleEnWeb { get; set; }
        
    }

}
