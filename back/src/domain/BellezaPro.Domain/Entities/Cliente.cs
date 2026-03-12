using BellezaPro.Domain.Entities.Base;

namespace BellezaPro.Domain.Entities
{
    public class Cliente : BaseEntity
    {
        public Cliente(string nome, string celular, string email, string cpf, DateTime dataNascimento, int salaoId, int? usuarioId, string? observacao)
        {
            Nome = nome;
            Celular = celular;
            Email = email;
            Cpf = cpf;
            DataNascimento = dataNascimento;
            SalaoId = salaoId;
            UsuarioId = usuarioId;
            Observacao = observacao;
        }

        public string Nome { get; private set; }
        public string Celular { get; private set; }
        public string Email { get; private set; }
        public string Cpf { get; private set; }
        public DateTime DataNascimento { get; private set; }
        public int SalaoId { get; private set; }
        public int? UsuarioId { get; private set; }
        public string? Observacao { get; private set; }

        public void SetNome(string nome)
            => Nome = nome;

        public void SetCelular(string celular)
            => Celular = celular;

        public void SetEmail(string email)
            => Email = email;

        public void SetCpf(string cpf)
            => Cpf = cpf;

        public void SetDataNascimento(DateTime dataNascimento)
            => DataNascimento = dataNascimento;

        public void SetSalaoId(int salaoId)
            => SalaoId = salaoId;

        public void SetUsuarioId(int? usuarioId)
            => UsuarioId = usuarioId;

        public void SetObservacao(string? observacao)
            => Observacao = observacao;
    }
}
