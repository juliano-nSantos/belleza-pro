using CryptoConnectionString;

namespace BellezaPro.Infrastructure.Data.Helpers
{
    public static class DecryptedStringExtensions
    {
        public static string DecryptString(this string value)
        {
            var connectionStringEncryptor = new ConnectionStringEncryptor();

            var decryptedValue = connectionStringEncryptor.Decrypt(value);

            return decryptedValue;
        }
    }
}
