using BellezaPro.Domain.Entities.Base;

namespace BellezaPro.Domain.Entities
{
    public class Profissional : BaseEntity
    {
        public Profissional(string nome, string celular, string email, int salaoId, int unidadeId, int tipoContratoId, 
            decimal percentualComissaoPadrao, int? usuarioId)
        {
            Nome = nome;
            Celular = celular;
            Email = email;
            SalaoId = salaoId;
            UnidadeId = unidadeId;
            TipoContratoId = tipoContratoId;
            PercentualComissaoPadrao = percentualComissaoPadrao;
            UsuarioId = usuarioId;
        }

        public string Nome { get; private set; }
        public string Celular { get; private set; }
        public string Email { get; private set; }
        public int SalaoId { get; private set; }
        public int UnidadeId { get; private set; }
        public int TipoContratoId { get; private set; }
        public decimal PercentualComissaoPadrao { get; private set; }
        public int? UsuarioId { get; private set; }
        
        public Salao Salao { get; private set; }
        public Unidade Unidade { get; private set; }
        public TipoContrato TipoContrato { get; private set; }
        public Usuario Usuario { get; private set; }

        public void SetNome(string nome)
            => Nome = nome;

        public void SetCelular(string celular)
            => Celular = celular;

        public void SetEmail(string email)
            => Email = email;

        public void SetSalaoId(int salaoId)
            => SalaoId = salaoId;

        public void SetUnidadeId(int unidadeId)
            => UnidadeId = unidadeId;

        public void SetTipoContratoId(int tipoContratoId)
            => TipoContratoId = tipoContratoId;

        public void SetPercentualComissaoPadrao(decimal percentualComissaoPadrao)
            => PercentualComissaoPadrao = percentualComissaoPadrao;

        public void SetUsuarioId(int usuarioId)
            => UsuarioId = usuarioId;
    }
}
