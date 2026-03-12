using BellezaPro.Domain.Entities.Base;

namespace BellezaPro.Domain.Entities
{
    public class TipoContrato : BaseEntity
    {
        public TipoContrato(string nome, string descricao)
        {
            Nome = nome;
            Descricao = descricao;
        }

        public string Nome { get; private set; }
        public string Descricao { get; private set; }

        public void SetNome(string nome)
            => Nome = nome;

        public void SetDescricao(string descricao)
            => Descricao = descricao;
    }
}
