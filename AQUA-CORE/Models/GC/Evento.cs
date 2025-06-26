using System;
using System.ComponentModel.DataAnnotations;

namespace AQUA_CORE.Models.GC
{
    public class Evento
    {
        [Key]
        public int IDEv { get; set; }

        [StringLength(50)]
        public string TipoEvento { get; set; }

        [StringLength(20)]
        public string Estatus { get; set; }

        public bool EsVirtual { get; set; }

        public string? EnlaceVirtual { get; set; }

        public int DuracionMinutos { get; set; }

        [StringLength(100)]
        public string Creadopor { get; set; }

        public DateTime FechaRegistro { get; set; }

        public TimeSpan HoraI { get; set; }

        public TimeSpan HoraF { get; set; }

        public string? Lugar { get; set; }

        public string? UbicacionDetallada { get; set; }

        [StringLength(100)]
        public string Titulo { get; set; }

        [StringLength(100)]
        public string Tema { get; set; }

        public string IDDepartamento { get; set; }

        [StringLength(100)]
        public string Responsable { get; set; }

        public int NoPersonas { get; set; }

        public bool ParticipacionAbierta { get; set; }

        [StringLength(200)]
        public string? PublicoObjetivo { get; set; }

        public string? Observacion1 { get; set; }

        public string? Observacion2 { get; set; }

        public string? Ruta { get; set; }

        public string? Documento { get; set; }
    }
}
