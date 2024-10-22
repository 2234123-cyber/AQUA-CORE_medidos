namespace AQUA_CORE.ViewsModels
{
   
        public class Intervalodefecha
        {
            public DateTime Fechainicio { get; set; }

            private DateTime? _fechafinal;
            public DateTime Fechafinal
            {
                get
                {
                    // Si _fechafinal no ha sido establecida, devolver DateTime.Now
                    return _fechafinal ?? DateTime.Now;
                }
                set
                {
                    _fechafinal = value;
                }
            }
        }
    

}
