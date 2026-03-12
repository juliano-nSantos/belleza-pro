using BellezaPro.Domain.Entities.Base;

namespace BellezaPro.Domain.Entities
{
    public class ProfissionalServico : BaseEntity
    {
        public ProfissionalServico(int profissionalId, int servicoId, decimal percentualComissao)
        {
            ProfissionalId = profissionalId;
            ServicoId = servicoId;
            PercentualComissao = percentualComissao;
        }

        public int ProfissionalId { get; private set; }
        public int ServicoId { get; private set; }
        public decimal PercentualComissao { get; private set; }
        
        public Profissional Profissional { get; private set; }
        public Servico Servico { get; private set; }

        public void SetProfissionalId(int profissionalId)
            => ProfissionalId = profissionalId;

        public void SetServicoId(int servicoId)
            => ServicoId = servicoId;

        public void SetPercentualComissao(decimal percentualComissao)
            => PercentualComissao = percentualComissao;
    }
}
