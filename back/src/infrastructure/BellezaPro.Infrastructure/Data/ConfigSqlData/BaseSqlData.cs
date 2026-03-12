using Microsoft.Data.SqlClient;
using System.Data.Common;
using System.Data;

namespace BellezaPro.Infrastructure.Data.ConfigSqlData
{
    public abstract class BaseSqlData
    {
        private readonly List<DbParameter> _listParameters;

        public BaseSqlData()
        {
            _listParameters = new List<DbParameter>();
        }

        public static DataBase_old GetDataBase()
        {
            return DataBase_old.GetDataBase();
        }

        public DataBase_old GetConnection()
        {
            DataBase_old database;

            try
            {
                database = GetDataBase();

                return database;
            }
            catch (Exception ex)
            {
                _ = ex.Message;
            }

            return null;
        }

        public void CreateInputParameters(string name, DbType type, object value)
        {
            SqlParameter sqlParameter = new()
            {
                ParameterName = name,
                DbType = type,
                Value = value ?? DBNull.Value,
                Direction = ParameterDirection.Input
            };

            _listParameters.Add(sqlParameter);
        }

        public void CreateReturnParameter(DbType type, string name = "@ReturnValue")
        {
            if (!_listParameters.Any(p =>
            ((SqlParameter)p).Direction
             == ParameterDirection.ReturnValue))
            {
                SqlParameter returnParam = new()
                {
                    ParameterName = name,
                    DbType = type,
                    Direction = ParameterDirection.ReturnValue
                };

                _listParameters.Add(returnParam);
            }
        }

        public void Parameters(ExecutionParameter executionParameter)
        {
            try
            {
                foreach (var item in _listParameters)
                {
                    executionParameter.Add(item.ParameterName, item.Direction, item.DbType, item.Value);
                }

                _listParameters.Clear();
            }
            catch (Exception)
            {
                throw;
            }
        }

        public DbParameter AddParameter(string name, object value)
        {
            return new SqlParameter(name, value);
        }

        public DbParameter AddParameter(string name, DbType type, object value)
        {
            return new SqlParameter(name, type) { Value = value };
        }

        public DbCommand MakeCommand(string name, List<DbParameter> parameters)
        {
            DbCommand cmd = new SqlCommand(name);

            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddRange(parameters.ToArray());

            return cmd;
        }
    }
}
