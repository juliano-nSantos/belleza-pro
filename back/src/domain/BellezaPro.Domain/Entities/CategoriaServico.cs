using BellezaPro.Domain.Entities.Base;

namespace BellezaPro.Domain.Entities
{
    public class CategoriaServico : BaseEntity
    {
        public CategoriaServico(string nome, string descricao, int salaoId)
        {
            Nome = nome;
            Descricao = descricao;
            SalaoId = salaoId;
        }

        public string Nome { get; private set; }
        public string Descricao { get; private set; }
        public int SalaoId { get; private set; }

        public Salao Salao { get; private set; }

        public void SetNome(string nome)
            => Nome = nome;

        public void SetDescricao(string descricao)
            => Descricao = descricao;

        public void SetSalaoId(int salaoId)
            => SalaoId = salaoId;
    }
}
