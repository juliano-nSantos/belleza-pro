using System.Data;
using System.Data.Common;
using System.Runtime.InteropServices;
using CryptoConnectionString;
using Microsoft.Data.SqlClient;

namespace BellezaPro.Infrastructure.Data.ConfigSqlData
{
    public class DataBase
    {
        private readonly string _connectionString;
        private const int _dafaultTimeout = 160;
        private ConnectionStringEncryptor _encryptor = new ConnectionStringEncryptor();

        public DataBase(string connectionString)
        {
            _connectionString = _encryptor.Decrypt(connectionString);
        }

        private SqlConnection CreateConnection()
            => new SqlConnection(_connectionString);


        #region ExecuteNonQueryAsync

        public async Task<int> ExecuteNoQueryAsync(CommandType type, string text, Action<SqlCommand>? parameters = null, int timeout = _dafaultTimeout)
        {
            await using var connection = CreateConnection();
            await connection.OpenAsync();

            await using var command = connection.CreateCommand();
            command.CommandType = type;
            command.CommandText = text;
            command.CommandTimeout = timeout;

            parameters?.Invoke(command);

            return await command.ExecuteNonQueryAsync();
        }

        #endregion

        #region ExecuteScalarAsync

        public async Task<object?> ExecuteScalarAsyunc(CommandType type, string text, Action<SqlCommand>? parameters = null, int timeout = _dafaultTimeout)
        {
            await using var connection = CreateConnection();
            await connection.OpenAsync();

            await using var command = connection.CreateCommand();
            command.CommandType = type;
            command.CommandText = text;
            command.CommandTimeout = timeout;

            parameters?.Invoke(command);

            return await command.ExecuteScalarAsync();
        }

        #endregion

        #region ExecuteReaderAsync

        public async Task<List<T>> ExecuteReaderAsync<T>(CommandType type, string text, Func<SqlDataReader, T> map, Action<SqlCommand>? parameters=null, int timeout = _dafaultTimeout)
        {
            var result = new List<T>();

            await using var connection = CreateConnection();
            await connection.OpenAsync();

            await using var command = connection.CreateCommand();
            command.CommandType = type;
            command.CommandText= text;
            command.CommandTimeout = timeout; 

            parameters?.Invoke(command);

            await using var reader = await command.ExecuteReaderAsync();

            while(await reader.ReadAsync())
            {
                result.Add(map(reader));
            }

            return result;
        }

        public async Task<T?> ExecuteSingleAsync<T>(CommandType type, string text, Func<SqlDataReader, T> map, Action<SqlCommand>? parameters = null, int timeout = _dafaultTimeout)
        {          
            await using var connection = CreateConnection();
            await connection.OpenAsync();

            await using var command = connection.CreateCommand();
            command.CommandType = type;
            command.CommandText = text;
            command.CommandTimeout = timeout;

            parameters?.Invoke(command);

            await using var reader = await command.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                return map(reader);
            }

            return default(T);
        }

        #endregion

        #region Transaction

        public async Task ExecuteTransactionAsync(Func<SqlConnection, DbTransaction, Task> action)
        {
            await using var connection = CreateConnection();
            await connection.OpenAsync();

            await using var transaction = await connection.BeginTransactionAsync();

            try
            {
                await action(connection, transaction);
                await transaction.CommitAsync();
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        #endregion
    }
}
