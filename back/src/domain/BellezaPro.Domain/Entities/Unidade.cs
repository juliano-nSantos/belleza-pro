using BellezaPro.Domain.Entities.Base;

namespace BellezaPro.Domain.Entities
{
    public class Unidade : BaseEntity
    {
        public Unidade(int salaoId, string nome)
        {
            SalaoId = salaoId;
            Nome = nome;
        }

        public int SalaoId { get; private set; }
        public string Nome { get; private set; }
        public int EnderecoId { get; private set; }

        public Salao Salao { get; private set; }
        public Endereco Endereco { get; private set; }

        public void SetSalaoId(int salaoId)
            => SalaoId = salaoId;

        public void SetNome(string nome)
            => Nome = nome;

        public void SetEndereco(Endereco endereco)
            => Endereco = endereco;
    }
}
