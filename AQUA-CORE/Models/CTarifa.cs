using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;



namespace AQUA_CORE.Models
{
    public class CTarifa
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(255)]
        public string Descripcion { get; set; }

        [Required]
        [ForeignKey(nameof(TipoTarifa))]
        public int TipoTarifaId { get; set; } // Relación con c_tipotarifa

        public TipoTarifa TipoTarifa { get; set; } // Navegación

        [Required]
        [ForeignKey(nameof(TipoUsuario))]
        public int TipoUsuarioId { get; set; } // Relación con c_tipo_usuario

        public TipoUsuario TipoUsuario { get; set; } // Navegación

        public bool Alcantarillado { get; set; }

        [ForeignKey(nameof(ModoCobroAlcantarillado))]
        public int? ModoCobroAlcantarilladoId { get; set; } // Relación con c_modoalcantarillado

        public ModoCobroAlcantarillado ModoCobroAlcantarillado { get; set; } // Navegación

        public bool Saneamiento { get; set; }

        [ForeignKey(nameof(ModoCobroSaneamiento))]
        public int? ModoCobroSaneamientoId { get; set; } // Relación con c_modosaneamiento

        public ModoCobroSaneamiento ModoCobroSaneamiento { get; set; } // Navegación

        public bool Recargo { get; set; }

        [Range(0, int.MaxValue)]
        public int AlertaDeCaptura { get; set; }

        public bool IvaAlConsumo { get; set; }

        public bool IvaAlcantarillado { get; set; }

        public bool IvaSaneamiento { get; set; }

        [DisplayName("Metodo de cobro")]
        public int ConMemoria { get; set; }
    }

    public class TipoTarifa
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string Tipo { get; set; }

        public ICollection<CTarifa> CTarifas { get; set; } // Navegación inversa
    }

    public class TipoUsuario
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(255)]
        public string Descripcion { get; set; }

        public ICollection<CTarifa> CTarifas { get; set; } // Navegación inversa
    }

    public class ModoCobroAlcantarillado
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string Tipo { get; set; }

        public ICollection<CTarifa> CTarifas { get; set; } // Navegación inversa
    }

    public class ModoCobroSaneamiento
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string Tipo { get; set; }

        public ICollection<CTarifa> CTarifas { get; set; } // Navegación inversa
    }

    public class VTarifa
    {
        public int TarifaId { get; set; } // ID de la tarifa
    public string DescripcionTarifa { get; set; } // Descripción de la tarifa
    public string TipoTarifa { get; set; } // Tipo de tarifa (Fijo o Medido)
    public string TipoUsuario { get; set; } // Tipo de usuario
    public bool CobroAlcantarillado { get; set; } // Indica si se cobra alcantarillado
    public string ModoCobroAlcantarillado { get; set; } // Método de cobro para alcantarillado
    public bool CobroSaneamiento { get; set; } // Indica si se cobra saneamiento
    public string ModoCobroSaneamiento { get; set; } // Método de cobro para saneamiento
    public bool CobroRecargo { get; set; } // Indica si se cobra recargo
    public int AlertaDeCaptura { get; set; } // Alerta configurada para tarifas medidas
    public bool IVAAlConsumo { get; set; } // Indica si aplica IVA al consumo
    public bool IVAAlcantarillado { get; set; } // Indica si aplica IVA al alcantarillado
    public bool IVAASaneamiento { get; set; } // Indica si aplica IVA al saneamiento
        public int ConMemoria { get; set; }
}
}
