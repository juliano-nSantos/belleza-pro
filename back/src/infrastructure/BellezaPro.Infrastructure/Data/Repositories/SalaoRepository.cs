using System.Data;
using BellezaPro.Application.Interfaces.Repositories;
using BellezaPro.Domain.Entities;
using BellezaPro.Infrastructure.Data.ConfigSqlData;
using BellezaPro.Infrastructure.Data.Extensions;

namespace BellezaPro.Infrastructure.Data.Repositories
{
    public class SalaoRepository : BaseSqlData, ISalaoRepository
    {
        private readonly DataBase _database;

        public SalaoRepository(DataBase database)
        {
            _database = database;
        }

        public async Task<bool> AddAsync(Salao salao)
        {
            var result = await _database.ExecuteNoQueryAsync(
                CommandType.StoredProcedure,
                "PRC_SALVAR_SALAO",
                command =>
                {
                    command.Parameters.Add("@NOME", SqlDbType.VarChar).Value = salao.Nome;
                    command.Parameters.Add("@NOME_FANTASIA", SqlDbType.VarChar).Value = salao.NomeFantasia;
                    command.Parameters.Add("CNPJ", SqlDbType.VarChar).Value = salao.Cnpj;
                    command.Parameters.Add("EMAIL", SqlDbType.VarChar).Value = salao.Email;
                    command.Parameters.Add("TELEFONE", SqlDbType.VarChar).Value = salao.Telefone;
                    command.Parameters.Add("ATIVO", SqlDbType.Bit).Value = salao.Ativo;
                    command.Parameters.Add("CRIADO_EM", SqlDbType.DateTime).Value = salao.CriadoEm;
                });

            return result > 0;

            //int result = 0;
            ////var _database = GetDataBase();

            //CreateInputParameters("NOME", DbType.String, salao.Nome);
            //CreateInputParameters("NOME_FANTASIA", DbType.String, salao.NomeFantasia);
            //CreateInputParameters("CNPJ", DbType.String, salao.Cnpj);
            //CreateInputParameters("EMAIL", DbType.String, salao.Email);
            //CreateInputParameters("TELEFONE", DbType.String, salao.Telefone);
            //CreateInputParameters("ATIVO", DbType.Boolean, salao.Ativo);
            //CreateInputParameters("CRIADO_EM", DbType.DateTime, salao.CriadoEm);

            //_database.BeginTran();

            //result = await _database.ExecuteNoQueryAsync(CommandType.StoredProcedure, "PRC_SALVAR_SALAO", Parameters);

            //if(result <= 0)
            //{
            //    //_database.RollbackTran();
            //    return false;
            //}

            //_database.CommitTran();
            //return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            int result = 0;
            var _database = GetDataBase();

            CreateInputParameters("ID", DbType.Int32, id);

            _database.BeginTran();

            result = await _database.ExecuteNoQueryAsync(CommandType.StoredProcedure, "PRC_DELETAR_SALAO", Parameters);

            if(result <= 0)
            {
                _database.RollbackTran(); 
                return false;
            }

            _database.CommitTran();
            return true;
        }

        public async Task<List<Salao>> GetAllAsync()
        {
            var lstSaloes = new List<Salao>();           

            return await _database
                        .ExecuteReaderAsync(CommandType.StoredProcedure,
                            "PRC_BUSCA_SALOES",
                            reader => new Salao
                                      {
                                          Id = reader.GetInt32(reader.GetOrdinal("ID")),
                                          NomeFantasia = reader.GetString(reader.GetOrdinal("NOME_FANTASIA")),
                                          Cnpj = reader.GetString(reader.GetOrdinal("CNPJ")),
                                          Email = reader.GetString(reader.GetOrdinal("EMAIL")),
                                          Ativo = reader.GetBoolean(reader.GetOrdinal("ATIVO"))
                                      });          
        }

        public async Task<Salao?> GetByIdAsync(int id)
        {
            Salao? salao = null;
            var _database = GetDataBase();

            CreateInputParameters("ID", DbType.Int32, id);

            using(var reader = await _database.ExecuteReaderAsync(CommandType.StoredProcedure, "PRC_BUSCA_SALAO_POR_ID", Parameters))
            {
                if (reader == null)
                    return salao;

                if (reader.Read())
                {
                    salao = new Salao
                    {
                        Id = reader.GetValueFromReader<int>("ID"),
                        Nome = reader.GetValueFromReader<string>("NOME"),
                        NomeFantasia = reader.GetValueFromReader<string>("NOME_FANTASIA"),
                        Cnpj = reader.GetValueFromReader<string>("CNPJ"),
                        Email = reader.GetValueFromReader<string>("EMAIL"),
                        Telefone = reader.GetValueFromReader<string>("TELEFONE"),
                        Ativo = reader.GetValueFromReader<bool>("ATIVO"),
                        CriadoEm = reader.GetValueFromReader<DateTime>("CRIADO_EM"),
                        AtualizadoEm = reader.GetValueFromReader<DateTime>("ATUALIZADO_EM")
                    };                    
                }
            }

            return salao;
        }

        public async Task<bool> UpdateAsync(Salao salao)
        {
            int result = 0;
            var _database = GetDataBase();

            CreateInputParameters("ID", DbType.Int32, salao.Id);
            CreateInputParameters("NOME_FANTASIA", DbType.String, salao.NomeFantasia);
            CreateInputParameters("EMAIL", DbType.String, salao.Email);
            CreateInputParameters("TELEFONE", DbType.String, salao.Telefone);
            CreateInputParameters("ATIVO", DbType.Boolean, salao.Ativo);
            CreateInputParameters("ATUALIZADO_EM", DbType.DateTime, salao.AtualizadoEm ?? DateTime.Now);

            _database.BeginTran();

            result = await _database.ExecuteNoQueryAsync(CommandType.StoredProcedure, "PRC_ATUALIZAR_SALAO", Parameters);

            if(result <= 0)
            {
                _database.RollbackTran();
                return false;
            }

            _database.CommitTran();
            return true;
        }
    }
}
