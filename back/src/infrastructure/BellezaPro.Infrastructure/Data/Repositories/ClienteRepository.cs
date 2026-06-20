using System.Data;
using BellezaPro.Application.Interfaces.Repositories;
using BellezaPro.Domain.Entities;
using BellezaPro.Infrastructure.Data.ConfigSqlData;
using BellezaPro.Infrastructure.Data.Extensions;

namespace BellezaPro.Infrastructure.Data.Repositories
{
    public class ClienteRepository : BaseSqlData, IClienteRepository
    {
        private readonly DataBase _database;

        public ClienteRepository(DataBase database)
        {
            _database = database;
        }

        public async Task<bool> AddAsync(Cliente cliente)
        {
            var result = await _database.ExecuteNoQueryAsync(
                CommandType.StoredProcedure,
                "PRC_SALVAR_CLIENTE",
                cmd =>
                {
                    cmd.Parameters.Add("NOME", SqlDbType.VarChar).Value = cliente.Nome;
                    cmd.Parameters.Add("CELULAR", SqlDbType.VarChar).Value = cliente.Celular;
                    cmd.Parameters.Add("EMAIL", SqlDbType.VarChar).Value = cliente.Email;
                    cmd.Parameters.Add("CPF", SqlDbType.VarChar).Value = cliente.Cpf;
                    cmd.Parameters.Add("DATA_NASCIMENTO", SqlDbType.DateTime).Value = cliente.DataNascimento;
                    cmd.Parameters.Add("SALAO_ID", SqlDbType.Int).Value = cliente.SalaoId;
                    cmd.Parameters.Add("USUARIO_ID", SqlDbType.Int).Value = cliente.UsuarioId;
                    cmd.Parameters.Add("OBSERVACAO", SqlDbType.VarChar).Value = cliente.Observacao;
                    cmd.Parameters.Add("ATIVO", SqlDbType.Bit).Value = cliente.Ativo;
                    cmd.Parameters.Add("CRIADO_EM", SqlDbType.DateTime).Value = cliente.CriadoEm;
                });

            return result > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var result = await _database.ExecuteNoQueryAsync(
                CommandType.StoredProcedure,
                "PRC_DELETAR_CLIENTE",
                cmd =>
                {
                    cmd.Parameters.Add("ID", SqlDbType.Int).Value = id;
                });

            return result > 0;
        }

        public async Task<List<Cliente>> GetAllAsync()
        {
            return await _database.ExecuteReaderAsync(
                CommandType.StoredProcedure,
                "PRC_BUSCA_CLIENTES",
                reader => new Cliente
                {
                    Id = reader.GetInt32(reader.GetOrdinal("ID")),
                    Nome = reader.GetString(reader.GetOrdinal("NOME")),
                    Email = reader.GetString(reader.GetOrdinal("EMAIL")),
                    SalaoId = reader.GetInt32(reader.GetOrdinal("SALAO_ID")),
                    Salao = new Salao
                    {
                        NomeFantasia = reader.GetString(reader.GetOrdinal("NOME_FANTASIA"))
                    },
                    Ativo = reader.GetBoolean(reader.GetOrdinal("ATIVO"))
                });
        }

        public async Task<Cliente?> GetByIdAsync(int id)
        {
            return await _database.ExecuteSingleAsync(
                CommandType.StoredProcedure,
                "PRC_BUSCA_CLIENTE_POR_ID",
                reader => new Cliente
                {
                    Id = reader.GetInt32(reader.GetOrdinal("ID")),
                    Nome = reader.GetString(reader.GetOrdinal("NOME")),
                    Celular = reader.GetString(reader.GetOrdinal("CELULAR")),
                    Email = reader.GetString(reader.GetOrdinal("EMAIL")),
                    Cpf = reader.GetString(reader.GetOrdinal("CPF")),
                    DataNascimento = reader.GetDateTime(reader.GetOrdinal("DATA_NASCIMENTO")),
                    SalaoId = reader.GetInt32(reader.GetOrdinal("SALAO_ID")),
                    Salao = new Salao
                    {
                        NomeFantasia = reader.GetString(reader.GetOrdinal("NOME_FANTASIA"))
                    },
                    Observacao = reader.GetString(reader.GetOrdinal("OBSERVACAO")),
                    Ativo = reader.GetValueFromReader<bool>("ATIVO"),
                    CriadoEm = reader.GetValueFromReader<DateTime>("CRIADO_EM"),
                    AtualizadoEm = reader.GetValueFromReader<DateTime>("ATUALIZADO_EM")
                },
                cmd =>
                {
                    cmd.Parameters.Add("ID", SqlDbType.Int).Value = id;
                });
        }

        public async Task<bool> UpdateAsync(Cliente cliente)
        {
            var result = await _database.ExecuteNoQueryAsync(
                CommandType.StoredProcedure,
                "PRC_ATUALIZAR_CLIENTE",
                cmd =>
                {
                    cmd.Parameters.Add("ID", SqlDbType.Int).Value = cliente.Id;
                    cmd.Parameters.Add("NOME", SqlDbType.VarChar).Value = cliente.Nome;
                    cmd.Parameters.Add("CELULAR", SqlDbType.VarChar).Value = cliente.Celular;
                    cmd.Parameters.Add("EMAIL", SqlDbType.VarChar).Value = cliente.Email;
                    cmd.Parameters.Add("SALAO_ID", SqlDbType.Int).Value = cliente.SalaoId;
                    cmd.Parameters.Add("OBSERVACAO", SqlDbType.VarChar).Value = cliente.Observacao;
                    cmd.Parameters.Add("ATIVO", SqlDbType.Bit).Value = cliente.Ativo;
                    cmd.Parameters.Add("ATUALIZADO_EM", SqlDbType.DateTime).Value = cliente.AtualizadoEm ?? DateTime.Now;
                });

            return result > 0;
        }
    }
}
