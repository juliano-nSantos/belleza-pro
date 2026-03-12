using System.Data;

namespace BellezaPro.Infrastructure.Data.Extensions
{
    public static class DataReaderExtensions
    {
        public static string GetStringSafe(this IDataReader reader, string columnName)
        {
            int columnIndex = reader.GetOrdinal(columnName);

            if (reader.IsDBNull(columnIndex))
                return string.Empty;

            return reader[columnIndex].ToString()!;
        }

        public static string GetStringSafe(this IDataReader reader, string columnName, string defaultValue)
        {
            int columnIndex = reader.GetOrdinal(columnName);

            if (reader.IsDBNull(columnIndex))
                return defaultValue;

            return reader[columnIndex].ToString()!;
        }

        public static T GetValueFromReader<T>(this IDataReader reader, string columnName, T defaultValue = default)
        {
            try
            {
                int columnIndex = reader.GetOrdinal(columnName);

                if (reader.IsDBNull(columnIndex))
                    return defaultValue;

                object value = reader[columnIndex];

                return (T)Convert.ChangeType(value, typeof(T));
            }
            catch (Exception)
            {
                return defaultValue;
            }
        }
    }
}
