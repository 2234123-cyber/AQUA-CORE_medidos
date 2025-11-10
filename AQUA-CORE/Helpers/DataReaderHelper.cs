// Archivo: Helpers/DataReaderHelper.cs
using System;
using System.Data;

namespace AQUA_CORE.Helpers
{
    public static class DataReaderHelper
    {
        /// Devuelve el valor convertido a T, o default(T) si es DBNull.
        public static T GetValueOrDefault<T>(this IDataRecord reader, string fieldName)
        {
            var idx = reader.GetOrdinal(fieldName);
            if (reader.IsDBNull(idx))
                return default!;
            return (T)reader.GetValue(idx);
        }

        /// Versión nullable: devuelve T? o null si es DBNull.
        public static T? GetNullable<T>(this IDataRecord reader, string fieldName) where T : struct
        {
            var idx = reader.GetOrdinal(fieldName);
            if (reader.IsDBNull(idx))
                return null;
            return (T)reader.GetValue(idx);
        }

        /// Azúcar sintáctico específico por tipo (útiles para legibilidad)
        public static DateTime? GetNullableDateTime(this IDataRecord reader, string fieldName)
            => reader.GetNullable<DateTime>(fieldName);

        public static int? GetNullableInt(this IDataRecord reader, string fieldName)
            => reader.GetNullable<int>(fieldName);

        public static decimal? GetNullableDecimal(this IDataRecord reader, string fieldName)
            => reader.GetNullable<decimal>(fieldName);

        /// Devuelve string o "" si es DBNull.
        public static string GetStringOrEmpty(this IDataRecord reader, string fieldName)
        {
            var idx = reader.GetOrdinal(fieldName);
            if (reader.IsDBNull(idx))
                return string.Empty;
            return reader.GetString(idx);
        }

        /// Otros helpers con default
        public static bool GetBoolOrFalse(this IDataRecord reader, string fieldName)
            => reader.GetValueOrDefault<bool>(fieldName);

        public static DateTime GetDateTimeOrDefault(this IDataRecord reader, string fieldName)
            => reader.GetValueOrDefault<DateTime>(fieldName);

        public static int GetIntOrDefault(this IDataRecord reader, string fieldName)
            => reader.GetValueOrDefault<int>(fieldName);

        public static decimal GetDecimalOrDefault(this IDataRecord reader, string fieldName)
            => reader.GetValueOrDefault<decimal>(fieldName);
    }
}
