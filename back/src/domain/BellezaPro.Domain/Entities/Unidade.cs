using BellezaPro.Domain.Entities.Base;

namespace BellezaPro.Domain.Entities
{
    public class Unidade : BaseEntity
    {
        public Unidade(){}

        public Unidade(int salaoId, string nome)
        {
            SalaoId = salaoId;
            Nome = nome;
        }

        public int SalaoId { get;  set; }
        public string Nome { get;  set; }
        public int EnderecoId { get; set; }

        public Salao Salao { get; set; } = new Salao();
        public Endereco Endereco { get; set; } = new Endereco();

        public void SetSalaoId(int salaoId)
            => SalaoId = salaoId;

        public void SetNome(string nome)
            => Nome = nome;

        public void SetEndereco(Endereco endereco)
            => Endereco = endereco;
    }
}
