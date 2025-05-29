// Archivo: Helpers/DataReaderHelper.cs
using System;
using System.Data;

namespace AQUA_CORE.Helpers
{
    public static class DataReaderHelper
    {
        /// <summary>
        /// Devuelve el valor convertido a T, o el default(T) si el campo es DBNull.
        /// </summary>
        public static T GetValueOrDefault<T>(this IDataRecord reader, string fieldName)
        {
            var idx = reader.GetOrdinal(fieldName);
            if (reader.IsDBNull(idx))
                return default!;
            return (T)reader.GetValue(idx);
        }

        /// <summary>
        /// Devuelve la cadena, o "" si el campo es DBNull.
        /// </summary>
        public static string GetStringOrEmpty(this IDataRecord reader, string fieldName)
        {
            var idx = reader.GetOrdinal(fieldName);
            if (reader.IsDBNull(idx))
                return string.Empty;
            return reader.GetString(idx);
        }

        /// <summary>
        /// Devuelve un bool, o false si el campo es DBNull.
        /// </summary>
        public static bool GetBoolOrFalse(this IDataRecord reader, string fieldName)
            => reader.GetValueOrDefault<bool>(fieldName);

        /// <summary>
        /// Devuelve un DateTime, o DateTime.MinValue si el campo es DBNull.
        /// </summary>
        public static DateTime GetDateTimeOrDefault(this IDataRecord reader, string fieldName)
            => reader.GetValueOrDefault<DateTime>(fieldName);

        public static int GetIntOrDefault(this IDataRecord reader, string fieldName)
    => reader.GetValueOrDefault<int>(fieldName);

        public static decimal GetDecimalOrDefault(this IDataRecord reader, string fieldName)
            => reader.GetValueOrDefault<decimal>(fieldName);

    }
}
