using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;



namespace AQUA_CORE.Models
{
    public class CTarifa
    {
        [Key]
        public int id_tarifa { get; set; }

        
        [Required(ErrorMessage = "El campo Descripción es requerido")]
        [Display(Name = "Descripción Tarifa")]
        public string descripcion_Tarifa { get; set; }


        [Required(ErrorMessage = "El Consumo Minímo es requerido")]
        [Display(Name = "Consumo Minímo")]
        public short consumo_minimo { get; set; }
      
        
        [Required(ErrorMessage = "El Medido es requerido")]
        [Display(Name = "Medido")]
        public bool medido { get; set; }

       
        [Required(ErrorMessage = "La Memoria es requerido")]
        public int Memoria { get; set; }

     
        [Required(ErrorMessage = "Los Recargos es requerido")]
        [Display(Name = "Recargos")]
        public bool recargos { get; set; }


        [Required(ErrorMessage = "El Porcentaje Recargo es requerido")]
        [Display(Name = "Porcentaje de Recargo")]
        public double Porcentaje_Recargo { get; set; }


        [Required(ErrorMessage = "El Tipo Usuario es requerido")]
        [Display(Name = "Tipo Usuario")]
        public int Tipo_Usuario { get; set; }


        [Required(ErrorMessage = "La Alerta Captura es requerido")]
        [Display(Name = "Alerta Captura")]
        public int Alerta_Captura { get; set; }

        
        [Required(ErrorMessage = "El Alcantarillado es requerido")]
        [Display(Name = "Alcantarillado")]
        public bool alcantarillado { get; set; }


        [Required(ErrorMessage = "El Alcantarillado por Porcentaje es requerido")]
        [Display(Name = "Alcantarillado por Porcentaje")]
        public bool alcantarillado_pporcentaje { get; set; }


        [Required(ErrorMessage = "El Porcentaje Alcantarillado es requerido")]
        [Display(Name = "Porcentaje Alcantarillado")]
        public int Porcentaje_Alcantarillado { get; set; }


        [Required(ErrorMessage = "El Alcantarillado Por Cuota es requerido")]
        [Display(Name = "Alcantarillado Por Cuota")]
        public bool alcantarillado_porcuota { get; set; }


        [Required(ErrorMessage = "El Alcantarillado Cuota  es requerido")]
        [Display(Name = "Alcantarillado Cuota")]
        public double alcantarillado_cuota { get; set; }


        [Required(ErrorMessage = "El saneamiento es requerido")]
        [Display(Name = "Saneamiento")]
        public bool saneamiento { get; set; }


        [Required(ErrorMessage = "El Porcentaje de Saneamiento es requerido")]
        [Display(Name = "Porcentaje de Saneamiento")]
        public bool saneamiento_pporcentaje { get; set; }


        [Required(ErrorMessage = "El Porcentaje Saneamiento  es requerido")]
        [Display(Name = "Porcentaje Saneamiento")]
        public int Porcentaje_Saneamiento { get; set; }


        [Required(ErrorMessage = "El Saneamiento por Cuota es requerido")]
        [Display(Name = "Saneamiento por Cuota")]
        public bool saneamiento_pcuota { get; set; }


        [Required(ErrorMessage = "El Saneamiento Cuota es requerido")]
        [Display(Name = "Saneamiento Cuota")]
        public double saneamiento_cuota { get; set; }


        [Required(ErrorMessage = "Los Recargos Consumo es requerido")]
        [Display(Name = "Recargos Consumo")]
        public bool recargos_consumo { get; set; }


        [Required(ErrorMessage = "LosRecargos Todo es requerido")]
        [Display(Name = "Recargos Todo")]
        public bool recargos_todo { get; set; }


        [Required(ErrorMessage = "El IVA es requerido")]
        public bool IVA { get; set; }


        [Required(ErrorMessage = "El Porcentaje de IVA  es requerido")]
        [Display(Name = "Porcentaje de IVA")]
        public int Porcentaje_Iva { get; set; }


        [Required(ErrorMessage = "El IVA Consumo es requerido")]
        [Display(Name = "IVA Consumo")]
        public bool iva_consumo { get; set; }


        [Required(ErrorMessage = "El IVA Alcantarillado es requerido")]
        [Display(Name = "IVA Alcantarillado")]
        public bool iva_alcantarillado { get; set; }


        [Required(ErrorMessage = "El IVA Saneamiento es requerido")]
        [Display(Name = "IVA Saneamiento")]
        public bool iva_saneamiento { get; set; }


        [Required(ErrorMessage = "El IVA Recargo es requerido")]
        [Display(Name = "IVA Recargo")]
        public bool iva_recargo { get; set; }


        [Required(ErrorMessage = "El Agua es requerido")]
        [Display(Name = "Agua")]
        public double v_uma_agua { get; set; }


        [Required(ErrorMessage = "El Drenajees requerido")]
        [Display(Name = "Drenaje")]
        public double v_uma_drenaje { get; set; }


        [Required(ErrorMessage = "El Saneamiento  es requerido")]
        [Display(Name = "Saneamiento")]
        public double v_uma_saneamiento { get; set; }
    }



    public class VistaTarifa
    {
        public int id_tarifa { get; set; }
        public string descripcion_Tarifa { get; set; }
        public short consumo_minimo { get; set; }
        public bool medido { get; set; }
        public int Memoria { get; set; }
        public bool recargos { get; set; }
        public double Porcentaje_Recargo { get; set; }
        public string Tipo_Usuario { get; set; }
        public int Alerta_Captura { get; set; }
        public bool alcantarillado { get; set; }
        public bool alcantarillado_pporcentaje { get; set; }
        public int Porcentaje_Alcantarillado { get; set; }
        public bool alcantarillado_porcuota { get; set; }
        public double alcantarillado_cuota { get; set; }
        public bool saneamiento { get; set; }
        public bool saneamiento_pporcentaje { get; set; }
        public int Porcentaje_Saneamiento { get; set; }
        public bool saneamiento_pcuota { get; set; }
        public double saneamiento_cuota { get; set; }
        public bool recargos_consumo { get; set; }
        public bool recargos_todo { get; set; }
        public bool IVA { get; set; }
        public int Porcentaje_Iva { get; set; }
        public bool iva_consumo { get; set; }
        public bool iva_alcantarillado { get; set; }
        public bool iva_saneamiento { get; set; }
        public bool iva_recargo { get; set; }
        public double v_uma_agua { get; set; }
        public double v_uma_drenaje { get; set; }
        public double v_uma_saneamiento { get; set; }
    }
}
