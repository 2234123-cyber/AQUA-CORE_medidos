namespace AQUA_CORE.Helpers
{
    public static class MesHelper
    {
        private static readonly string[] Abreviaturas = {
        "ENE", "FEB", "MAR", "ABR", "MAY", "JUN",
        "JUL", "AGO", "SEP", "OCT", "NOV", "DIC"
    };

        public static string ObtenerAbreviaturaMes(byte mes)
        {
            if (mes < 1 || mes > 12)
                throw new ArgumentOutOfRangeException(nameof(mes), "Mes debe estar entre 1 y 12");

            return Abreviaturas[mes - 1];
        }

        public static string ObtenerAbreviaturaMes(int mes)
        {
            if (mes < 1 || mes > 12)
                throw new ArgumentOutOfRangeException(nameof(mes), "Mes debe estar entre 1 y 12");

            return Abreviaturas[mes - 1];
        }

        public static byte ObtenerNumeroMes(string abreviatura)
        {
            if (string.IsNullOrWhiteSpace(abreviatura))
                throw new ArgumentNullException(nameof(abreviatura));

            int index = Array.IndexOf(Abreviaturas, abreviatura.ToUpper());

            if (index == -1)
                throw new ArgumentException("Mes no válido", nameof(abreviatura));

            return (byte)(index + 1);
        }
    }

}
