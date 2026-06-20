using System.Data;
using BellezaPro.Application.Interfaces.Repositories;
using BellezaPro.Domain.Entities;
using BellezaPro.Infrastructure.Data.ConfigSqlData;
using BellezaPro.Infrastructure.Data.Extensions;

namespace BellezaPro.Infrastructure.Data.Repositories
{
    public class UnidadeRepository : BaseSqlData, IUnidadeRepository
    {
        private readonly DataBase _database;

        public UnidadeRepository(DataBase database)
        {
            _database = database;
        }

        public async Task<bool> AddAsync(Unidade unidade)
        {
            var result = await _database.ExecuteNoQueryAsync(
                CommandType.StoredProcedure,
                "PRC_SALVAR_UNIDADE",
                command =>
                {
                    command.Parameters.Add("SALAO_ID", SqlDbType.Int).Value = unidade.SalaoId;
                    command.Parameters.Add("NOME", SqlDbType.VarChar).Value = unidade.Nome;
                    command.Parameters.Add("LOGRADOURO", SqlDbType.VarChar).Value = unidade.Endereco.Logradouro;
                    command.Parameters.Add("NUMERO", SqlDbType.VarChar).Value = unidade.Endereco.Numero;
                    command.Parameters.Add("COMPLEMENTO", SqlDbType.VarChar).Value = unidade.Endereco.Complemento;
                    command.Parameters.Add("BAIRRO", SqlDbType.VarChar).Value = unidade.Endereco.Bairro;
                    command.Parameters.Add("CIDADE", SqlDbType.VarChar).Value = unidade.Endereco.Cidade;
                    command.Parameters.Add("UF", SqlDbType.VarChar).Value = unidade.Endereco.UF;
                    command.Parameters.Add("CEP", SqlDbType.VarChar).Value = unidade.Endereco.Cep;
                    command.Parameters.Add("ATIVO", SqlDbType.Bit).Value = unidade.Ativo;
                    command.Parameters.Add("CRIADO_EM", SqlDbType.DateTime).Value = unidade.CriadoEm;
                });

            return result > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            int result = 0;
            var _database = GetDataBase();

            CreateInputParameters("ID", DbType.Int32, id);

            _database.BeginTran();

            result = await _database.ExecuteNoQueryAsync(CommandType.StoredProcedure, "PRC_DELETAR_UNIDADE", Parameters);

            if (result <= 0)
            {
                _database.RollbackTran();
                return false;
            }

            _database.CommitTran();
            return true;
        }

        public async Task<List<Unidade>> GetAllAsync()
        {
            var lstUnidades = new List<Unidade>();

            return await _database
                        .ExecuteReaderAsync(CommandType.StoredProcedure,
                            "PRC_BUSCA_UNIDADES",
                            reader => new Unidade
                            {
                                Id = reader.GetInt32(reader.GetOrdinal("ID")),
                                Nome = reader.GetString(reader.GetOrdinal("NOME")),                                
                                Ativo = reader.GetBoolean(reader.GetOrdinal("ATIVO")),
                                Salao = new Salao { Nome = reader.GetString(reader.GetOrdinal("NOME_FANTASIA"))}
                            });
        }

        public async Task<Unidade?> GetByIdAsync(int id)
        {
            Unidade? unidade = null;
            var _database = GetDataBase();

            CreateInputParameters("ID", DbType.Int32, id);

            using (var reader = await _database.ExecuteReaderAsync(CommandType.StoredProcedure, "PRC_BUSCA_UNIDADE_POR_ID", Parameters))
            {
                if (reader == null)
                    return unidade;

                if (reader.Read())
                {
                    unidade = new Unidade
                    {
                        Id = reader.GetValueFromReader<int>("ID"),
                        Nome = reader.GetValueFromReader<string>("NOME"),
                        SalaoId = reader.GetValueFromReader<int>("SALAO_ID"),
                        EnderecoId = reader.GetValueFromReader<int>("ENDERECO_ID"),
                        Salao = new Salao { Nome= reader.GetValueFromReader<string>("NOME_FANTASIA") },
                        Endereco = new Endereco
                        {
                            Id = reader.GetValueFromReader<int>("ENDERECO_ID"),
                            Logradouro = reader.GetValueFromReader<string>("LOGRADOURO"),
                            Numero = reader.GetValueFromReader<string>("NUMERO"),
                            Complemento = reader.GetValueFromReader<string>("COMPLEMENTO"),
                            Bairro = reader.GetValueFromReader<string>("BAIRRO"),
                            Cidade = reader.GetValueFromReader<string>("CIDADE"),
                            UF = reader.GetValueFromReader<string>("UF"),
                            Cep = reader.GetValueFromReader<string>("CEP")
                        },
                        Ativo = reader.GetValueFromReader<bool>("ATIVO"),
                        CriadoEm = reader.GetValueFromReader<DateTime>("CRIADO_EM"),
                        AtualizadoEm = reader.GetValueFromReader<DateTime>("ATUALIZADO_EM")
                    };
                }
            }

            return unidade;
        }

        public async Task<bool> UpdateAsync(Unidade unidade)
        {
            int result = 0;
            var _database = GetDataBase();

            CreateInputParameters("ID", DbType.Int32, unidade.Id);
            CreateInputParameters("NOME", DbType.String, unidade.Nome);
            CreateInputParameters("SALAO_ID", DbType.Int32, unidade.SalaoId);
            CreateInputParameters("ENDERECO_ID", DbType.Int32, unidade.EnderecoId);
            CreateInputParameters("LOGRADOURO", DbType.String, unidade.Endereco.Logradouro);
            CreateInputParameters("NUMERO", DbType.String, unidade.Endereco.Numero == null ? DBNull.Value : unidade.Endereco.Numero);
            CreateInputParameters("COMPLEMENTO", DbType.String, unidade.Endereco.Complemento == null ? DBNull.Value : unidade.Endereco.Complemento);
            CreateInputParameters("BAIRRO", DbType.String, unidade.Endereco.Bairro);
            CreateInputParameters("CIDADE", DbType.String, unidade.Endereco.Cidade);
            CreateInputParameters("UF", DbType.String, unidade.Endereco.UF);
            CreateInputParameters("CEP", DbType.String, unidade.Endereco.Cep);
            CreateInputParameters("ATIVO", DbType.Boolean, unidade.Ativo);
            CreateInputParameters("ATUALIZADO_EM", DbType.DateTime, unidade.AtualizadoEm ?? DateTime.Now);

            _database.BeginTran();

            result = await _database.ExecuteNoQueryAsync(CommandType.StoredProcedure, "PRC_ATUALIZAR_UNIDADE", Parameters);

            if (result <= 0)
            {
                _database.RollbackTran();
                return false;
            }

            _database.CommitTran();
            return true;
        }
    }
}
