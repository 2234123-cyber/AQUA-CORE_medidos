using System;
using System.ComponentModel.DataAnnotations;

namespace AQUA_CORE.Models.Padron
{
    public class VUsuario
    {
        [Display(Name = "Cuenta")]
        public int Cuenta { get; set; }

        [Display(Name = "Nombre")]
        public string Nombre { get; set; }

        [Display(Name = "Catastral")]
        public string Catastral { get; set; }

        [Display(Name = "Comunidad")]
        public string Comunidad { get; set; }

        [Display(Name = "Domicilio")]
        public string Domicilio { get; set; }

        [Display(Name = "Giro")]
        public string Giro { get; set; }

        [Display(Name = "Número Exterior")]
        public string Numext { get; set; }

        [Display(Name = "Número Interior")]
        public string Numint { get; set; }

        [Display(Name = "Estado del Predio")]
        public string Estadopredio { get; set; }

        [Display(Name = "Código Postal")]
        public string Cp { get; set; }

        [Display(Name = "ID Colonia")]
        public string Id_colonia { get; set; }

        [Display(Name = "Colonia")]
        public string Colonia { get; set; }

        [Display(Name = "RFC")]
        public string Rfc { get; set; }

        [Display(Name = "Municipio")]
        public string Municipio { get; set; }

        [Display(Name = "Fecha de Alta")]
        public DateTime Fechaalta { get; set; }

        [Display(Name = "Fecha de Baja")]
        public DateTime Fecha_baja { get; set; }

        [Display(Name = "Fecha de Instalación")]
        public DateTime Fechainst { get; set; }

        [Display(Name = "Estado")]
        public string Estado { get; set; }

        [Display(Name = "Tipo de Usuario")]
        public string TipoUsu { get; set; }

        [Display(Name = "Número de Medidor")]
        public string Nodemedidor { get; set; }

        [Display(Name = "Marca del Medidor")]
        public string Marcamedidor { get; set; }

        [Display(Name = "Diámetro del Medidor")]
        public string Diammedidor { get; set; }

        [Display(Name = "Sector")]
        public string Sector { get; set; }

        public string Ruta { get; set; }

        public string Telefono { get; set; }

        public string Descripcion_cuota { get; set; }

        [Display(Name = "requiere una descripción")]
        public string Descripcion { get; set; }

        public string NumLec { get; set; }

        public string LecturaAct { get; set; }

        [Display(Name = "Lote")]
        public string Lote { get; set; }

        [Display(Name = "Manzana")]
        public string Manzana { get; set; }

        [Display(Name = "Región")]
        public string Region { get; set; }

        [Display(Name = "ID Comunidad")]
        public string Id_comunidad { get; set; }

        [Display(Name = "Convenio")]
        public string Convenio { get; set; }

        [Display(Name = "Mostrar")]
        public string Mostrar { get; set; }

        [Display(Name = "ID Tipo de Usuario")]
        public string Id_tipo_usuario { get; set; }

        [Display(Name = "Tarifa")]
        public string Tarifa { get; set; }

        [Display(Name = "Deuda de Agua")]
        public string Deudaagua { get; set; }

        [Display(Name = "Deuda de Alcantarillado")]
        public string Deudaalcantarillado { get; set; }

        [Display(Name = "Otros")]
        public string Otros { get; set; }

        [Display(Name = "Recargos")]
        public string Recargos { get; set; }

        [Display(Name = "Alcance de Consumo")]
        public string Alcaconsumo { get; set; }

        [Display(Name = "Crédito")]
        public string Credito { get; set; }

        [Display(Name = "Total")]
        public decimal Total { get; set; }

        [Display(Name = "Cambio de Medidor")]
        public string CamMed { get; set; }

        [Display(Name = "Dirección de Ubicación")]
        public string DirUbi { get; set; }

        [Display(Name = "Dirección Física")]
        public string DirFis { get; set; }

        [Display(Name = "Lectura Anterior")]
        public string LecturaAnt { get; set; }

        [Display(Name = "Requerimiento")]
        public string Requeri { get; set; }
    }
}