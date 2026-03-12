using BellezaPro.Domain.Entities.Base;

namespace BellezaPro.Domain.Entities
{
    public class Servico : BaseEntity
    {
        public Servico(string nome, int categoriaServicoId, int salaoId, int duracaoMinutos, decimal valor, decimal custoInterno, decimal percentualComissaoPadrao)
        {
            Nome = nome;
            CategoriaServicoId = categoriaServicoId;
            SalaoId = salaoId;
            DuracaoMinutos = duracaoMinutos;
            Valor = valor;
            CustoInterno = custoInterno;
            PercentualComissaoPadrao = percentualComissaoPadrao;
        }

        public string Nome { get; private set; }
        public int CategoriaServicoId { get; private set; }
        public int SalaoId { get; private set; }
        public int DuracaoMinutos { get; private set; }
        public decimal Valor { get; private set; }
        public decimal CustoInterno { get; private set; }
        public decimal PercentualComissaoPadrao { get; private set; }

        public CategoriaServico CategoriaServico { get; private set; }
        public Salao Salao { get; private set; }

        public void SetNome(string nome)
            => Nome = nome;

        public void SetCategoriaServicoId(int categoriaServicoId)
            => CategoriaServicoId = categoriaServicoId;

        public void SetSalaoId(int salaoId)
            => SalaoId = salaoId;

        public void SetDuracaoMinutos(int duracaoMinutos)
            => DuracaoMinutos = duracaoMinutos;

        public void SetValor(decimal valor)
            => Valor = valor;

        public void SetCustoInterno(decimal custoInterno)
            => CustoInterno = custoInterno;

        public void SetPercentualComissaoPadrao(decimal percentualComissaoPadrao)
            => PercentualComissaoPadrao = percentualComissaoPadrao;
    }
}
